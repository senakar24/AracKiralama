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
    public class BrandController : Controller
    {
        private readonly BrandRepository _brandRepository;
        private readonly CarRepository _carRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public BrandController(BrandRepository brandRepository, CarRepository carRepository, IMapper mapper, INotyfService notyf)
        {
            _brandRepository = brandRepository;
            _carRepository = carRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var brands = await _brandRepository.GetAllAsync();
            var brandModels = _mapper.Map<List<BrandModel>>(brands);

            foreach (var item in brandModels)
            {
                item.CarCount = _carRepository.Where(c => c.BrandId == item.Id).Count();
            }

            return View(brandModels);
        }

        public IActionResult Add()
        {
            return View(new BrandModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(BrandModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_brandRepository.Where(s => s.Name == model.Name).Any())
            {
                _notyf.Error(model.Name + " adlı marka kayıtlıdır!");
                return View(model);
            }

            var brand = new Brand();
            brand.Name = model.Name;
            brand.IsActive = model.IsActive;
            brand.Created = DateTime.Now;
            brand.Updated = DateTime.Now;
            await _brandRepository.AddAsync(brand);

            _notyf.Success("Marka Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null) return NotFound();

            var brandModel = _mapper.Map<BrandModel>(brand);
            return View(brandModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(BrandModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var brand = await _brandRepository.GetByIdAsync(model.Id);
            if (brand == null) return NotFound();

            brand.Name = model.Name;
            brand.IsActive = model.IsActive;
            brand.Updated = DateTime.Now;
            await _brandRepository.UpdateAsync(brand);

            _notyf.Success("Marka Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null) return NotFound();

            var brandModel = _mapper.Map<BrandModel>(brand);
            return View(brandModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(BrandModel model)
        {
            if (_carRepository.Where(c => c.BrandId == model.Id).Any())
            {
                _notyf.Error("Bu markaya ait araçlar var. Önce araçları silmelisiniz!");
                return RedirectToAction("Index");
            }

            await _brandRepository.DeleteAsync(model.Id);
            _notyf.Success("Marka Silindi");
            return RedirectToAction("Index");
        }
    }
}
