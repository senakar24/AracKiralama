using AracKiralama.Helpers;
using AracKiralama.Hubs;
using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly RentalRepository _rentalRepository;
        private readonly CarRepository _carRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly LocationRepository _locationRepository;
        private readonly GenericRepository<RentalLog> _logRepository;
        private readonly GenericRepository<Review> _reviewRepository;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public RentalController(RentalRepository rentalRepository, CarRepository carRepository, UserManager<AppUser> userManager,
                                LocationRepository locationRepository, GenericRepository<RentalLog> logRepository,
                                GenericRepository<Review> reviewRepository, IHubContext<NotificationHub> hub, IMapper mapper, INotyfService notyf)
        {
            _rentalRepository = rentalRepository;
            _carRepository = carRepository;
            _userManager = userManager;
            _locationRepository = locationRepository;
            _logRepository = logRepository;
            _reviewRepository = reviewRepository;
            _hub = hub;
            _mapper = mapper;
            _notyf = notyf;
        }

        [Authorize(Roles = "Admin,Calisan")]
        public async Task<IActionResult> Index(string? status)
        {
            var rentals = await _rentalRepository.GetAllWithDetailsAsync();

            if (status == "Gecikmede")
            {
                rentals = rentals.Where(r => r.Status == RentalStatus.Kirada && r.EndDate.Date < DateTime.Today).ToList();
            }
            else if (!string.IsNullOrEmpty(status))
            {
                rentals = rentals.Where(r => r.Status == status).ToList();
            }

            ViewBag.Status = status;
            return View(ToModels(rentals));
        }

        public IActionResult MyRentals()
        {
            return RedirectToAction("Index", "Home", null, "kiralamalarim");
        }

        public async Task<IActionResult> Add(int? carId, DateTime? start, DateTime? end, int? pickup)
        {
            await LoadDropDowns();
            var model = new RentalModel();
            if (carId != null) model.CarId = carId.Value;
            if (start != null && start.Value.Date >= DateTime.Today) model.StartDate = start.Value.Date;
            if (end != null && end.Value.Date > model.StartDate) model.EndDate = end.Value.Date;
            if (pickup != null)
            {
                model.PickupLocationId = pickup.Value;
                model.ReturnLocationId = pickup.Value;
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(RentalModel model)
        {
            if (!IsStaff())
            {
                model.UserId = GetCurrentUserId();
            }

            var car = await _carRepository.GetByIdAsync(model.CarId);
            var check = CheckRules(car, model.StartDate, model.EndDate, model.HasInsurance, model.HasExtraDriver, model.HasChildSeat, model.HasNavigation,
                                   model.PickupLocationId, model.ReturnLocationId);

            if (!ModelState.IsValid || model.UserId == 0 || !check.Status)
            {
                if (model.UserId == 0) _notyf.Error("Müşteri Seçiniz!");
                else if (!check.Status) _notyf.Error(check.Message);
                else _notyf.Error("Lütfen alış ve iade yerini seçiniz!");
                await LoadDropDowns();
                return View(model);
            }

            var rental = new Rental();
            rental.ReservationCode = _rentalRepository.NewReservationCode();
            rental.CarId = model.CarId;
            rental.UserId = model.UserId;
            rental.PickupLocationId = model.PickupLocationId;
            rental.ReturnLocationId = model.ReturnLocationId;
            rental.StartDate = model.StartDate.Date;
            rental.EndDate = model.EndDate.Date;
            rental.HasInsurance = model.HasInsurance;
            rental.HasExtraDriver = model.HasExtraDriver;
            rental.HasChildSeat = model.HasChildSeat;
            rental.HasNavigation = model.HasNavigation;
            rental.ExtrasPrice = check.ExtrasPrice;
            rental.DiscountAmount = check.Discount;
            rental.OneWayFee = check.OneWayFee;
            rental.TotalPrice = check.TotalPrice;
            rental.Note = model.Note;
            rental.Status = IsStaff() ? RentalStatus.Onaylandi : RentalStatus.Beklemede;
            rental.IsActive = true;
            rental.Created = DateTime.Now;
            rental.Updated = DateTime.Now;
            if (IsStaff())
            {
                rental.ApprovedAt = DateTime.Now;
                rental.ApprovedByName = await CurrentUserName();
            }
            await _rentalRepository.AddAsync(rental);

            await AddLog(rental.Id, RentalActions.Olusturuldu,
                         car!.Model + ", " + rental.StartDate.ToString("dd.MM.yyyy") + " - " + rental.EndDate.ToString("dd.MM.yyyy") +
                         ", tutar " + rental.TotalPrice.ToString("N0") + " ₺");
            if (IsStaff())
            {
                await AddLog(rental.Id, RentalActions.Onaylandi, "Personel tarafından oluşturulduğu için otomatik onaylandı.");
            }

            if (IsStaff())
            {
                await SendPendingCount();
                _notyf.Success("Kiralama kaydedildi ve onaylandı. Rezervasyon No: " + rental.ReservationCode);
                return RedirectToAction("Index");
            }

            var customer = await _userManager.GetUserAsync(User);
            await _hub.Clients.Group(NotificationHub.StaffGroup).SendAsync("YeniKiralama", new
            {
                code = rental.ReservationCode,
                customer = customer?.FullName,
                car = car!.Model,
                start = rental.StartDate.ToString("dd.MM.yyyy"),
                end = rental.EndDate.ToString("dd.MM.yyyy"),
                total = rental.TotalPrice.ToString("N0"),
                pending = PendingCount()
            });

            _notyf.Success("Kiralama talebiniz alındı. Rezervasyon No: " + rental.ReservationCode + ". Onaydan sonra kesinleşecektir.");
            return RedirectToAction("Index", "Home", null, "kiralamalarim");
        }

        public async Task<IActionResult> CheckAvailability(int carId, DateTime startDate, DateTime endDate,
                                                           bool insurance, bool extraDriver, bool childSeat, bool navigation,
                                                           int pickupId = 0, int returnId = 0)
        {
            var car = await _carRepository.GetByIdAsync(carId);
            var result = CheckRules(car, startDate, endDate, insurance, extraDriver, childSeat, navigation, pickupId, returnId);
            return Json(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Calisan")]
        public async Task<IActionResult> ChangeStatus(int id, string status, string? reason)
        {
            var rental = await _rentalRepository.GetByIdAsync(id);
            if (rental == null) return NotFound();

            if (status == RentalStatus.Onaylandi)
            {
                if (rental.Status != RentalStatus.Beklemede)
                {
                    _notyf.Error("Sadece bekleyen talepler onaylanabilir!");
                    return RedirectToAction("Index");
                }

                if (!_rentalRepository.IsCarAvailable(rental.CarId, rental.StartDate, rental.EndDate, rental.Id))
                {
                    _notyf.Error("Bu tarihlerde araç başka bir kiralamada. Onaylanamaz!");
                    return RedirectToAction("Index");
                }
                rental.ApprovedAt = DateTime.Now;
                rental.ApprovedByName = await CurrentUserName();
            }
            else if (status == RentalStatus.Iptal)
            {
                if (rental.Status != RentalStatus.Beklemede && rental.Status != RentalStatus.Onaylandi)
                {
                    _notyf.Error("Teslim edilmiş ya da tamamlanmış kiralama iptal edilemez!");
                    return RedirectToAction("Index");
                }
                rental.CancelledAt = DateTime.Now;
                rental.CancelledByName = await CurrentUserName();
                rental.CancelReason = string.IsNullOrWhiteSpace(reason) ? "Personel tarafından iptal edildi" : reason.Trim();
            }
            else
            {
                _notyf.Error("Geçersiz durum!");
                return RedirectToAction("Index");
            }

            rental.Status = status;
            rental.Updated = DateTime.Now;
            await _rentalRepository.UpdateAsync(rental);
            await AddLog(rental.Id, status == RentalStatus.Onaylandi ? RentalActions.Onaylandi : RentalActions.IptalEdildi,
                         status == RentalStatus.Iptal ? "Sebep: " + rental.CancelReason : null);

            await NotifyCustomer(rental);
            _notyf.Success(rental.ReservationCode + " kiralama durumu: " + status);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var rental = await _rentalRepository.GetDetailAsync(id);
            if (rental == null) return NotFound();
            if (!IsStaff() && rental.UserId != GetCurrentUserId()) return RedirectToAction("AccessDenied", "Home");

            ViewBag.IsStaff = IsStaff();
            return View(rental);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Calisan")]
        public async Task<IActionResult> Deliver(DeliverModel model)
        {
            var rental = await _rentalRepository.GetDetailAsync(model.Id);
            if (rental == null) return NotFound();

            if (rental.Status != RentalStatus.Onaylandi)
            {
                _notyf.Error("Sadece onaylanmış kiralamanın aracı teslim edilebilir!");
                return RedirectToAction("Details", new { id = model.Id });
            }
            var busy = _rentalRepository.GetActiveRentalOfCar(rental.CarId, rental.Id);
            if (busy != null)
            {
                _notyf.Error("Araç hâlâ başka bir müşteride (" + busy.ReservationCode + "). Önce o kiralamanın iadesini alın!");
                return RedirectToAction("Details", new { id = model.Id });
            }
            if (model.Km < rental.Car!.CurrentKm)
            {
                _notyf.Error("Teslim km'si aracın güncel km'sinden (" + rental.Car.CurrentKm.ToString("N0") + ") küçük olamaz!");
                return RedirectToAction("Details", new { id = model.Id });
            }
            if (model.Fuel < 0 || model.Fuel > 8)
            {
                _notyf.Error("Yakıt seviyesi 0 ile 8 arasında olmalıdır!");
                return RedirectToAction("Details", new { id = model.Id });
            }

            var eksik = RentalFees.Checklist.Except(model.Checklist ?? new List<string>()).ToList();

            rental.Status = RentalStatus.Kirada;
            rental.DeliveredAt = DateTime.Now;
            rental.DeliveredByName = await CurrentUserName();
            rental.DeliveryKm = model.Km;
            rental.DeliveryFuel = model.Fuel;
            rental.DeliveryChecklist = string.Join(", ", model.Checklist ?? new List<string>());
            rental.DeliveryNote = model.Note;
            rental.Updated = DateTime.Now;
            await _rentalRepository.UpdateAsync(rental);

            var car = await _carRepository.GetByIdAsync(rental.CarId);
            car!.CurrentKm = model.Km;
            await _carRepository.UpdateAsync(car);

            await AddLog(rental.Id, RentalActions.TeslimEdildi,
                "Km: " + model.Km.ToString("N0") + ", yakıt: " + RentalFees.FuelText(model.Fuel) +
                (eksik.Count > 0 ? ", eksik ekipman: " + string.Join(", ", eksik) : ", ekipmanlar tam") +
                (string.IsNullOrWhiteSpace(model.Note) ? "" : ", not: " + model.Note));

            await NotifyCustomer(rental);
            _notyf.Success("Araç teslim edildi. Kiralama artık 'Kirada' durumunda.");
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Authorize(Roles = "Admin,Calisan")]
        public async Task<IActionResult> ReturnPreview(int id, int km, int fuel, decimal damage, bool cleaning)
        {
            var rental = await _rentalRepository.GetDetailAsync(id);
            if (rental == null) return NotFound();
            var result = ReturnCalculator.Calculate(rental, rental.Car!, DateTime.Now, km, fuel, damage, cleaning);
            return Json(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Calisan")]
        public async Task<IActionResult> ReturnCar(ReturnModel model)
        {
            var rental = await _rentalRepository.GetDetailAsync(model.Id);
            if (rental == null) return NotFound();

            if (rental.Status != RentalStatus.Kirada)
            {
                _notyf.Error("Sadece kiradaki (teslim edilmiş) araç iade alınabilir!");
                return RedirectToAction("Details", new { id = model.Id });
            }
            if (model.Km < (rental.DeliveryKm ?? 0))
            {
                _notyf.Error("İade km'si teslim km'sinden (" + (rental.DeliveryKm ?? 0).ToString("N0") + ") küçük olamaz!");
                return RedirectToAction("Details", new { id = model.Id });
            }
            if (model.Fuel < 0 || model.Fuel > 8)
            {
                _notyf.Error("Yakıt seviyesi 0 ile 8 arasında olmalıdır!");
                return RedirectToAction("Details", new { id = model.Id });
            }

            var now = DateTime.Now;
            var fee = ReturnCalculator.Calculate(rental, rental.Car!, now, model.Km, model.Fuel, model.DamageFee, model.Cleaning);

            rental.Status = RentalStatus.Tamamlandi;
            rental.ReturnedAt = now;
            rental.ReturnedByName = await CurrentUserName();
            rental.ReturnKm = model.Km;
            rental.ReturnFuel = model.Fuel;
            rental.ReturnNote = model.Note;
            rental.ExtraKmFee = fee.ExtraKmFee;
            rental.FuelFee = fee.FuelFee;
            rental.LateFee = fee.LateFee;
            rental.DamageFee = fee.DamageFee;
            rental.CleaningFee = fee.CleaningFee;
            rental.Updated = now;
            await _rentalRepository.UpdateAsync(rental);

            var car = await _carRepository.GetByIdAsync(rental.CarId);
            car!.CurrentKm = model.Km;
            await _carRepository.UpdateAsync(car);

            await AddLog(rental.Id, RentalActions.IadeAlindi,
                "Km: " + model.Km.ToString("N0") + " (" + fee.DrivenKm.ToString("N0") + " km yol), yakıt: " + RentalFees.FuelText(model.Fuel) +
                ", ek ücret: " + fee.Total.ToString("N0") + " ₺, depozito iadesi: " + fee.DepositRefund.ToString("N0") + " ₺" +
                (fee.CollectFromCustomer > 0 ? ", müşteriden alınacak: " + fee.CollectFromCustomer.ToString("N0") + " ₺" : "") +
                (string.IsNullOrWhiteSpace(model.Note) ? "" : ", not: " + model.Note));

            await NotifyCustomer(rental);
            _notyf.Success("Araç iade alındı. Ek ücret: " + fee.Total.ToString("N0") + " ₺");
            return RedirectToAction("Details", new { id = model.Id });
        }

        [HttpPost]
        [Authorize(Roles = "Uye")]
        public async Task<IActionResult> Cancel(int id, string? reason)
        {
            var rental = await _rentalRepository.GetByIdAsync(id);

            if (rental == null || rental.UserId != GetCurrentUserId() || !CanCustomerCancel(rental))
            {
                _notyf.Error("Bu kiralama iptal edilemez! Onaylı rezervasyonlar alış gününden önce iptal edilebilir.");
                return RedirectToAction("Index", "Home", null, "kiralamalarim");
            }

            rental.Status = RentalStatus.Iptal;
            rental.CancelledAt = DateTime.Now;
            rental.CancelledByName = await CurrentUserName();
            rental.CancelReason = string.IsNullOrWhiteSpace(reason) ? "Müşteri tarafından iptal edildi" : reason.Trim();
            rental.Updated = DateTime.Now;
            await _rentalRepository.UpdateAsync(rental);
            await AddLog(rental.Id, RentalActions.IptalEdildi, "Sebep: " + rental.CancelReason);

            await _hub.Clients.Group(NotificationHub.StaffGroup).SendAsync("TalepIptal", new
            {
                code = rental.ReservationCode,
                pending = PendingCount()
            });

            _notyf.Success("Rezervasyonunuz iptal edildi.");
            return RedirectToAction("Index", "Home", null, "kiralamalarim");
        }

        public static bool CanCustomerCancel(Rental rental)
        {
            if (rental.Status == RentalStatus.Beklemede) return true;
            return rental.Status == RentalStatus.Onaylandi && rental.StartDate.Date > DateTime.Today;
        }

        public async Task<IActionResult> Contract(int id)
        {
            var rental = await _rentalRepository.GetDetailAsync(id);
            if (rental == null) return NotFound();
            if (!IsStaff() && rental.UserId != GetCurrentUserId()) return RedirectToAction("AccessDenied", "Home");
            return View(rental);
        }

        [Authorize(Roles = "Uye")]
        public async Task<IActionResult> Review(int id)
        {
            var rental = await _rentalRepository.GetDetailAsync(id);
            if (rental == null || rental.UserId != GetCurrentUserId()) return RedirectToAction("AccessDenied", "Home");
            if (rental.Status != RentalStatus.Tamamlandi || rental.Review != null)
            {
                _notyf.Warning("Bu kiralama için değerlendirme yapılamaz.");
                return RedirectToAction("Index", "Home", null, "kiralamalarim");
            }
            ViewBag.Rental = rental;
            return View(new ReviewModel { RentalId = id, Rating = 5 });
        }

        [HttpPost]
        [Authorize(Roles = "Uye")]
        public async Task<IActionResult> Review(ReviewModel model)
        {
            var rental = await _rentalRepository.GetDetailAsync(model.RentalId);
            if (rental == null || rental.UserId != GetCurrentUserId() || rental.Status != RentalStatus.Tamamlandi || rental.Review != null)
            {
                _notyf.Error("Bu kiralama için değerlendirme yapılamaz.");
                return RedirectToAction("Index", "Home", null, "kiralamalarim");
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Rental = rental;
                return View(model);
            }

            await _reviewRepository.AddAsync(new Models.Review
            {
                RentalId = rental.Id,
                CarId = rental.CarId,
                UserId = rental.UserId,
                Rating = model.Rating,
                Comment = model.Comment,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });
            await AddLog(rental.Id, RentalActions.Degerlendirildi, model.Rating + " yıldız");

            _notyf.Success("Değerlendirmeniz için teşekkürler!");
            return RedirectToAction("Index", "Home", null, "kiralamalarim");
        }

        private async Task NotifyCustomer(Rental rental)
        {
            await _hub.Clients.User(rental.UserId.ToString()).SendAsync("DurumDegisti", new
            {
                code = rental.ReservationCode,
                status = rental.Status
            });
            await SendPendingCount();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var rentals = await _rentalRepository.GetAllWithDetailsAsync();
            var rental = rentals.FirstOrDefault(r => r.Id == id);
            if (rental == null) return NotFound();

            return View(ToModels(new List<Rental> { rental }).First());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(RentalModel model)
        {
            await _rentalRepository.DeleteAsync(model.Id);
            await SendPendingCount();
            _notyf.Success("Kiralama Silindi");
            return RedirectToAction("Index");
        }

        private ResultModel CheckRules(Car? car, DateTime startDate, DateTime endDate,
                                       bool insurance = false, bool extraDriver = false, bool childSeat = false, bool navigation = false,
                                       int pickupId = 0, int returnId = 0)
        {
            var result = new ResultModel();

            if (car == null || !car.IsActive)
            {
                result.Message = "Lütfen kiralanabilir bir araç seçiniz.";
                return result;
            }
            if (startDate.Date < DateTime.Today)
            {
                result.Message = "Alış tarihi bugünden önce olamaz.";
                return result;
            }
            if (endDate.Date <= startDate.Date)
            {
                result.Message = "İade tarihi alış tarihinden sonra olmalıdır.";
                return result;
            }
            if (!_rentalRepository.IsCarAvailable(car.Id, startDate.Date, endDate.Date))
            {
                result.Message = "Bu araç seçilen tarihlerde dolu! Başka tarih veya araç seçiniz.";
                return result;
            }

            var days = RentalRepository.CalculateDays(startDate, endDate);
            bool oneWay = pickupId > 0 && returnId > 0 && pickupId != returnId;
            var price = PriceCalculator.Calculate(car.DailyPrice, days, insurance, extraDriver, childSeat, navigation, oneWay);

            result.Days = days;
            result.DailyPrice = car.DailyPrice;
            result.BasePrice = price.BasePrice;
            result.ExtrasPrice = price.ExtrasPrice;
            result.Discount = price.Discount;
            result.OneWayFee = price.OneWayFee;
            result.KmAllowance = car.KmLimit * days;
            result.TotalPrice = price.TotalPrice;
            result.Deposit = car.Deposit;
            result.Status = true;
            result.Message = "Araç müsait! " + days + " gün x " + car.DailyPrice.ToString("N0") + " ₺";
            return result;
        }

        private bool IsStaff()
        {
            return User.IsInRole("Admin") || User.IsInRole("Calisan");
        }

        private int GetCurrentUserId()
        {
            var id = _userManager.GetUserId(User);
            return int.Parse(id ?? "0");
        }

        private async Task<string> CurrentUserName()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.FullName ?? User.Identity?.Name ?? "-";
        }

        private string CurrentRoleName()
        {
            if (User.IsInRole("Admin")) return "Yönetici";
            if (User.IsInRole("Calisan")) return "Çalışan";
            return "Müşteri";
        }

        private async Task AddLog(int rentalId, string action, string? description = null)
        {
            await _logRepository.AddAsync(new RentalLog
            {
                RentalId = rentalId,
                Action = action,
                Description = description,
                UserName = await CurrentUserName(),
                UserRole = CurrentRoleName(),
                Created = DateTime.Now
            });
        }

        private int PendingCount()
        {
            return _rentalRepository.Where(r => r.Status == RentalStatus.Beklemede).Count();
        }

        private async Task SendPendingCount()
        {
            await _hub.Clients.Group(NotificationHub.StaffGroup).SendAsync("BekleyenSayisi", PendingCount());
        }

        private List<RentalModel> ToModels(List<Rental> rentals)
        {
            var models = _mapper.Map<List<RentalModel>>(rentals);
            for (int i = 0; i < rentals.Count; i++)
            {
                models[i].CarName = rentals[i].Car?.Brand?.Name + " " + rentals[i].Car?.Model;
                models[i].Plate = rentals[i].Car?.Plate;
            }
            return models;
        }

        private async Task LoadDropDowns()
        {
            var locations = await _locationRepository.GetAllAsync();
            ViewBag.Locations = locations.Where(l => l.IsActive).Select(l => new SelectListItem
            {
                Text = l.Name + " (" + l.City + ")",
                Value = l.Id.ToString()
            }).ToList();

            var cars = await _carRepository.GetAllWithDetailsAsync();
            ViewBag.Cars = cars.Where(c => c.IsActive).Select(c => new SelectListItem
            {
                Text = c.Brand!.Name + " " + c.Model + " (" + c.Plate + ") - " + c.DailyPrice.ToString("N0") + " ₺/gün",
                Value = c.Id.ToString()
            }).ToList();

            if (IsStaff())
            {
                var users = await _userManager.GetUsersInRoleAsync("Uye");
                ViewBag.Users = users.Where(u => u.IsActive).OrderBy(u => u.FullName).Select(u => new SelectListItem
                {
                    Text = u.FullName + " (" + u.UserName + ")",
                    Value = u.Id.ToString()
                }).ToList();
            }
        }
    }
}
