using AracKiralama.Helpers;
using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly LocationRepository _locationRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public HomeController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, CarRepository carRepository,
                              BrandRepository brandRepository, CategoryRepository categoryRepository, LocationRepository locationRepository,
                              RentalRepository rentalRepository, IMapper mapper, INotyfService notyf, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _locationRepository = locationRepository;
            _rentalRepository = rentalRepository;
            _mapper = mapper;
            _notyf = notyf;
            _env = env;
        }

        public async Task<IActionResult> Index(ShowcaseModel filter)
        {
            var cars = await _carRepository.GetAllWithDetailsAsync();
            var query = cars.Where(c => c.IsActive);

            if (filter.DateSearch)
            {
                if (filter.StartDate!.Value.Date < DateTime.Today || filter.EndDate!.Value.Date <= filter.StartDate.Value.Date)
                {
                    _notyf.Warning("Alış tarihi bugünden önce olamaz, iade tarihi alıştan sonra olmalıdır.");
                    filter.StartDate = null;
                    filter.EndDate = null;
                }
                else
                {
                    query = query.Where(c => _rentalRepository.IsCarAvailable(c.Id, filter.StartDate.Value.Date, filter.EndDate.Value.Date));
                }
            }

            if (filter.BrandId != null)
                query = query.Where(c => c.BrandId == filter.BrandId);
            if (filter.CategoryId != null)
                query = query.Where(c => c.CategoryId == filter.CategoryId);
            if (!string.IsNullOrEmpty(filter.FuelType))
                query = query.Where(c => c.FuelType == filter.FuelType);
            if (!string.IsNullOrEmpty(filter.Transmission))
                query = query.Where(c => c.Transmission == filter.Transmission);

            if (filter.Sort == "artan")
                query = query.OrderBy(c => c.DailyPrice);
            else if (filter.Sort == "azalan")
                query = query.OrderByDescending(c => c.DailyPrice);

            filter.Cars = _mapper.Map<List<CarModel>>(query.ToList());

            var brands = await _brandRepository.GetAllAsync();
            filter.Brands = brands.Where(b => b.IsActive)
                .Select(b => new SelectListItem { Text = b.Name, Value = b.Id.ToString() }).ToList();

            var categories = await _categoryRepository.GetAllAsync();
            filter.Categories = categories.Where(k => k.IsActive)
                .Select(k => new SelectListItem { Text = k.Name, Value = k.Id.ToString() }).ToList();

            var locations = (await _locationRepository.GetAllAsync()).Where(l => l.IsActive).ToList();
            filter.Locations = _mapper.Map<List<LocationModel>>(locations);
            filter.LocationItems = locations.Select(l => new SelectListItem { Text = l.Name, Value = l.Id.ToString() }).ToList();

            if (User.IsInRole("Uye"))
            {
                var userId = int.Parse(_userManager.GetUserId(User) ?? "0");
                var rentals = await _rentalRepository.GetAllWithDetailsAsync();
                var myRentals = rentals.Where(r => r.UserId == userId).ToList();

                filter.MyRentals = _mapper.Map<List<RentalModel>>(myRentals);
                for (int i = 0; i < myRentals.Count; i++)
                {
                    filter.MyRentals[i].CarName = myRentals[i].Car?.Brand?.Name + " " + myRentals[i].Car?.Model;
                    filter.MyRentals[i].Plate = myRentals[i].Car?.Plate;
                }
            }

            return View(filter);
        }

        public async Task<IActionResult> CarDetail(int id)
        {
            var car = await _carRepository.GetWithDetailsAsync(id);
            if (car == null || !car.IsActive) return NotFound();

            var cars = await _carRepository.GetAllWithDetailsAsync();
            var similar = cars.Where(c => c.IsActive && c.CategoryId == car.CategoryId && c.Id != car.Id).Take(3).ToList();
            ViewBag.Similar = _mapper.Map<List<CarModel>>(similar);

            ViewBag.Reviews = (car.Reviews ?? new List<Review>()).Where(v => v.IsActive).OrderByDescending(v => v.Created).ToList();

            return View(_mapper.Map<CarModel>(car));
        }

        public IActionResult Conditions()
        {
            return View();
        }

        public IActionResult Reservation()
        {
            return View(new ReservationQueryModel());
        }

        [HttpPost]
        public async Task<IActionResult> Reservation(ReservationQueryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Searched = true;
            var rental = await _rentalRepository.GetByCodeAsync(model.Code.Trim().ToUpper());

            if (rental != null && rental.User != null &&
                string.Equals(rental.User.Email, model.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                var result = _mapper.Map<RentalModel>(rental);
                result.CarName = rental.Car?.Brand?.Name + " " + rental.Car?.Model;
                result.Plate = rental.Car?.Plate;
                model.Result = result;
            }
            else
            {
                _notyf.Error("Bu bilgilere ait bir rezervasyon bulunamadı.");
            }

            return View(model);
        }

        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName)
                       ?? await _userManager.FindByEmailAsync(model.UserName);
            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            var beklenenRol = model.LoginType == "Yonetici" ? "Admin" : model.LoginType == "Calisan" ? "Calisan" : "Uye";
            if (!await _userManager.IsInRoleAsync(user, beklenenRol))
            {
                _notyf.Error("Bu hesap seçtiğiniz giriş türüne ait değil. Doğru giriş türünü seçiniz.");
                return View(model);
            }

            if (!user.IsActive)
            {
                _notyf.Warning("Hesabınız pasif durumdadır. Yönetici ile iletişime geçiniz.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                _notyf.Error("Çok fazla hatalı deneme yapıldı. Hesap 5 dakika kilitlendi.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            _notyf.Success("Hoş geldiniz " + user.FullName);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            if (beklenenRol == "Admin" || beklenenRol == "Calisan")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_userManager.Users.Any(u => u.TcNo == model.TcNo))
            {
                _notyf.Error("Girilen TC Kimlik No ile kayıtlı bir üye var!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                photoUrl = FileHelper.SavePhoto(model.PhotoFile, _env.WebRootPath, "userPhotos");
            }

            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.Phone,
                TcNo = model.TcNo,
                LicenseNo = model.LicenseNo,
                PhotoUrl = photoUrl,
                IsActive = true,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", IdentityErrorTr(error));
                }
                _notyf.Error("Kayıt yapılamadı. Hataları kontrol ediniz.");
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Uye");

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

        public static string IdentityErrorTr(IdentityError error)
        {
            return error.Code switch
            {
                "DuplicateUserName" => "Bu kullanıcı adı zaten kayıtlı!",
                "DuplicateEmail" => "Bu e-posta adresi zaten kayıtlı!",
                "InvalidUserName" => "Kullanıcı adında sadece İngilizce harf, rakam ve - . _ @ + kullanılabilir!",
                "InvalidEmail" => "Geçersiz e-posta adresi!",
                "PasswordTooShort" => "Parola en az 6 karakter olmalıdır!",
                "PasswordMismatch" => "Mevcut parola yanlış!",
                "DuplicateRoleName" => "Bu isimde bir rol zaten var!",
                _ => error.Description
            };
        }
    }
}
