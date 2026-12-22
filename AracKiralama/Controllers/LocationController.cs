using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LocationController : Controller
    {
        private readonly LocationRepository _locationRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly EmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public LocationController(LocationRepository locationRepository, RentalRepository rentalRepository, EmployeeRepository employeeRepository, IMapper mapper, INotyfService notyf)
        {
            _locationRepository = locationRepository;
            _rentalRepository = rentalRepository;
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var locations = await _locationRepository.GetAllAsync();
            return View(_mapper.Map<List<LocationModel>>(locations));
        }

        public IActionResult Add()
        {
            return View(new LocationModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(LocationModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var location = new Location();
            location.Name = model.Name;
            location.City = model.City;
            location.Address = model.Address;
            location.Phone = model.Phone;
            location.IsActive = model.IsActive;
            location.Created = DateTime.Now;
            location.Updated = DateTime.Now;
            await _locationRepository.AddAsync(location);

            _notyf.Success("Şube Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var location = await _locationRepository.GetByIdAsync(id);
            if (location == null) return NotFound();

            return View(_mapper.Map<LocationModel>(location));
        }

        [HttpPost]
        public async Task<IActionResult> Update(LocationModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var location = await _locationRepository.GetByIdAsync(model.Id);
            if (location == null) return NotFound();

            location.Name = model.Name;
            location.City = model.City;
            location.Address = model.Address;
            location.Phone = model.Phone;
            location.IsActive = model.IsActive;
            location.Updated = DateTime.Now;
            await _locationRepository.UpdateAsync(location);

            _notyf.Success("Şube Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var location = await _locationRepository.GetByIdAsync(id);
            if (location == null) return NotFound();

            return View(_mapper.Map<LocationModel>(location));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(LocationModel model)
        {
            if (_rentalRepository.Where(r => r.PickupLocationId == model.Id || r.ReturnLocationId == model.Id).Any())
            {
                _notyf.Error("Bu şube kiralamalarda kullanılmış, silinemez. Pasif yapabilirsiniz.");
                return RedirectToAction("Index");
            }

            if (_employeeRepository.Where(e => e.LocationId == model.Id).Any())
            {
                _notyf.Error("Bu şubede çalışanlar var. Önce çalışanların şubesini değiştirin!");
                return RedirectToAction("Index");
            }

            await _locationRepository.DeleteAsync(model.Id);
            _notyf.Success("Şube Silindi");
            return RedirectToAction("Index");
        }
    }
}
