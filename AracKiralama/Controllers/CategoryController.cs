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
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly CarRepository _carRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public CategoryController(CategoryRepository categoryRepository, CarRepository carRepository, IMapper mapper, INotyfService notyf)
        {
            _categoryRepository = categoryRepository;
            _carRepository = carRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var models = _mapper.Map<List<CategoryModel>>(categories);

            foreach (var item in models)
            {
                item.CarCount = _carRepository.Where(c => c.CategoryId == item.Id).Count();
            }

            return View(models);
        }

        public IActionResult Add()
        {
            return View(new CategoryModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_categoryRepository.Where(s => s.Name == model.Name).Any())
            {
                _notyf.Error(model.Name + " adlı kategori kayıtlıdır!");
                return View(model);
            }

            var category = new Category();
            category.Name = model.Name;
            category.Description = model.Description;
            category.IsActive = model.IsActive;
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);

            _notyf.Success("Kategori Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();

            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null) return NotFound();

            category.Name = model.Name;
            category.Description = model.Description;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            _notyf.Success("Kategori Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();

            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            if (_carRepository.Where(c => c.CategoryId == model.Id).Any())
            {
                _notyf.Error("Bu kategoride araçlar var. Önce araçların kategorisini değiştirin!");
                return RedirectToAction("Index");
            }

            await _categoryRepository.DeleteAsync(model.Id);
            _notyf.Success("Kategori Silindi");
            return RedirectToAction("Index");
        }
    }
}
