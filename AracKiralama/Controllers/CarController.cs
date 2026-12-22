using AracKiralama.Helpers;
using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin,Calisan")]
    public class CarController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly BrandRepository _brandRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public CarController(CarRepository carRepository, BrandRepository brandRepository, CategoryRepository categoryRepository,
                             RentalRepository rentalRepository, IMapper mapper, INotyfService notyf, IWebHostEnvironment env)
        {
            _carRepository = carRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _rentalRepository = rentalRepository;
            _mapper = mapper;
            _notyf = notyf;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _carRepository.GetAllWithDetailsAsync();
            var carModels = _mapper.Map<List<CarModel>>(cars);

            foreach (var item in carModels)
            {
                item.IsRentedNow = _rentalRepository.Where(r => r.CarId == item.Id && r.Status == RentalStatus.Kirada).Any();
            }

            return View(carModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var car = await _carRepository.GetWithDetailsAsync(id);
            if (car == null) return NotFound();

            var rentals = await _rentalRepository.GetAllWithDetailsAsync();
            var carRentals = rentals.Where(r => r.CarId == id).ToList();

            var rentalModels = _mapper.Map<List<RentalModel>>(carRentals);
            ViewBag.Rentals = rentalModels;
            ViewBag.Reviews = (car.Reviews ?? new List<Review>()).OrderByDescending(v => v.Created).ToList();
            ViewBag.TotalIncome = carRentals.Where(r => r.Status != RentalStatus.Iptal).Sum(r => r.TotalPrice + r.ExtraCharges);
            ViewBag.TotalDays = carRentals.Where(r => r.Status != RentalStatus.Iptal)
                                          .Sum(r => RentalRepository.CalculateDays(r.StartDate, r.EndDate));

            return View(_mapper.Map<CarModel>(car));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add()
        {
            await LoadDropDowns();
            return View(new CarModel { IsActive = true });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(CarModel carForm)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDowns();
                return View(carForm);
            }

            if (_carRepository.Where(c => c.Plate == carForm.Plate).Any())
            {
                _notyf.Error(carForm.Plate + " plakalı araç kayıtlıdır!");
                await LoadDropDowns();
                return View(carForm);
            }

            var car = new Car();
            car.BrandId = carForm.BrandId;
            car.CategoryId = carForm.CategoryId;
            car.Model = carForm.Model;
            car.Plate = carForm.Plate.ToUpper();
            car.Year = carForm.Year;
            car.FuelType = carForm.FuelType;
            car.Transmission = carForm.Transmission;
            car.Seats = carForm.Seats;
            car.DailyPrice = carForm.DailyPrice;
            car.Deposit = carForm.Deposit;
            car.KmLimit = carForm.KmLimit;
            car.MinAge = carForm.MinAge;
            car.MinLicenseYears = carForm.MinLicenseYears;
            car.ExtraKmPrice = carForm.ExtraKmPrice;
            car.CurrentKm = carForm.CurrentKm;
            car.Description = carForm.Description;
            car.IsActive = carForm.IsActive;
            car.PhotoUrl = "no-car.png";
            if (carForm.PhotoFile != null)
            {
                car.PhotoUrl = FileHelper.SavePhoto(carForm.PhotoFile, _env.WebRootPath, "carPhotos");
            }
            car.Created = DateTime.Now;
            car.Updated = DateTime.Now;
            await _carRepository.AddAsync(car);

            _notyf.Success("Araç Eklendi");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null) return NotFound();

            await LoadDropDowns();
            return View(_mapper.Map<CarModel>(car));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(CarModel carForm)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDowns();
                return View(carForm);
            }

            if (_carRepository.Where(c => c.Plate == carForm.Plate && c.Id != carForm.Id).Any())
            {
                _notyf.Error(carForm.Plate + " plakalı başka bir araç kayıtlıdır!");
                await LoadDropDowns();
                return View(carForm);
            }

            var car = await _carRepository.GetByIdAsync(carForm.Id);
            if (car == null) return NotFound();

            car.BrandId = carForm.BrandId;
            car.CategoryId = carForm.CategoryId;
            car.Model = carForm.Model;
            car.Plate = carForm.Plate.ToUpper();
            car.Year = carForm.Year;
            car.FuelType = carForm.FuelType;
            car.Transmission = carForm.Transmission;
            car.Seats = carForm.Seats;
            car.DailyPrice = carForm.DailyPrice;
            car.Deposit = carForm.Deposit;
            car.KmLimit = carForm.KmLimit;
            car.MinAge = carForm.MinAge;
            car.MinLicenseYears = carForm.MinLicenseYears;
            car.ExtraKmPrice = carForm.ExtraKmPrice;
            car.CurrentKm = carForm.CurrentKm;
            car.Description = carForm.Description;
            car.IsActive = carForm.IsActive;
            if (carForm.PhotoFile != null)
            {
                car.PhotoUrl = FileHelper.SavePhoto(carForm.PhotoFile, _env.WebRootPath, "carPhotos");
            }
            car.Updated = DateTime.Now;
            await _carRepository.UpdateAsync(car);

            _notyf.Success("Araç Güncellendi");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _carRepository.GetWithDetailsAsync(id);
            if (car == null) return NotFound();

            return View(_mapper.Map<CarModel>(car));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(CarModel carForm)
        {
            if (_rentalRepository.Where(r => r.CarId == carForm.Id).Any())
            {
                _notyf.Error("Bu aracın kiralama kayıtları var, silinemez. Pasif yapabilirsiniz.");
                return RedirectToAction("Index");
            }

            await _carRepository.DeleteAsync(carForm.Id);
            _notyf.Success("Araç Silindi");
            return RedirectToAction("Index");
        }

        private async Task LoadDropDowns()
        {
            var brands = await _brandRepository.GetAllAsync();
            ViewBag.Brands = brands.Where(b => b.IsActive).Select(b => new SelectListItem
            {
                Text = b.Name,
                Value = b.Id.ToString()
            }).ToList();

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories.Where(k => k.IsActive).Select(k => new SelectListItem
            {
                Text = k.Name,
                Value = k.Id.ToString()
            }).ToList();

            ViewBag.FuelTypes = new SelectList(new[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            ViewBag.Transmissions = new SelectList(new[] { "Manuel", "Otomatik" });
        }
    }
}
