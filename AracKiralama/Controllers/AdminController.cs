using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin,Calisan")]
    public class AdminController : Controller
    {
        private readonly CarRepository _carRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly IMapper _mapper;

        public AdminController(CarRepository carRepository, RentalRepository rentalRepository, IMapper mapper)
        {
            _carRepository = carRepository;
            _rentalRepository = rentalRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var cars = await _carRepository.GetAllAsync();
            var rentals = await _rentalRepository.GetAllWithDetailsAsync();

            var rentedCarIds = rentals
                .Where(r => r.Status == RentalStatus.Kirada)
                .Select(r => r.CarId)
                .Distinct()
                .ToList();

            var model = new DashboardModel();
            model.TotalCars = cars.Count(c => c.IsActive);
            model.AvailableCars = cars.Count(c => c.IsActive && !rentedCarIds.Contains(c.Id));
            model.PendingRentals = rentals.Count(r => r.Status == RentalStatus.Beklemede);
            model.MonthlyIncome = rentals
                .Where(r => r.Status != RentalStatus.Iptal && r.StartDate.Year == today.Year && r.StartDate.Month == today.Month)
                .Sum(r => r.TotalPrice + r.ExtraCharges);
            model.RentedCars = rentedCarIds.Count;
            model.LateReturns = rentals.Count(r => r.Status == RentalStatus.Kirada && r.EndDate.Date < today);

            var todayPickups = rentals.Where(r => r.Status == RentalStatus.Onaylandi && r.StartDate.Date <= today).OrderBy(r => r.StartDate).ToList();

            var todayReturns = rentals.Where(r => r.Status == RentalStatus.Kirada && r.EndDate.Date <= today).OrderBy(r => r.EndDate).ToList();
            model.TodayPickups = ToModels(todayPickups);
            model.TodayReturns = ToModels(todayReturns);

            return View(model);
        }

        public async Task<IActionResult> ChartData()
        {
            var rentals = await _rentalRepository.GetAllAsync();
            var months = new List<string>();
            var totals = new List<decimal>();

            for (int i = 5; i >= 0; i--)
            {
                var month = DateTime.Today.AddMonths(-i);
                months.Add(month.ToString("MMMM yyyy"));
                totals.Add(rentals
                    .Where(r => r.Status != RentalStatus.Iptal && r.StartDate.Year == month.Year && r.StartDate.Month == month.Month)
                    .Sum(r => r.TotalPrice + r.ExtraCharges));
            }

            return Json(new { months = months, totals = totals });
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
    }
}
