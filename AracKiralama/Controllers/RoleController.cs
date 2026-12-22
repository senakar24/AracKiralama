using AracKiralama.Models;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var roles = _roleManager.Roles.OrderBy(r => r.Id).ToList();
            var models = _mapper.Map<List<RoleModel>>(roles);

            foreach (var item in models)
            {
                item.UserCount = (await _userManager.GetUsersInRoleAsync(item.Name)).Count;
            }
            return View(models);
        }

        public IActionResult Add()
        {
            return View(new RoleModel());
        }

        [HttpPost]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _roleManager.CreateAsync(new AppRole { Name = model.Name, Description = model.Description });
            if (!result.Succeeded)
            {
                _notyf.Error(HomeController.IdentityErrorTr(result.Errors.First()));
                return View(model);
            }

            _notyf.Success(model.Name + " rolü eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return NotFound();

            return View(_mapper.Map<RoleModel>(role));
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var systemRole = role.Name == "Admin" || role.Name == "Calisan" || role.Name == "Uye";
            if (!systemRole)
            {
                role.Name = model.Name;
            }
            role.Description = model.Description;

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                _notyf.Error(HomeController.IdentityErrorTr(result.Errors.First()));
                return View(model);
            }

            _notyf.Success("Rol güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null) return NotFound();

            var model = _mapper.Map<RoleModel>(role);
            model.UserCount = (await _userManager.GetUsersInRoleAsync(model.Name)).Count;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null) return NotFound();

            if (role.Name == "Admin" || role.Name == "Calisan" || role.Name == "Uye")
            {
                _notyf.Error("Sistem rolleri silinemez!");
                return RedirectToAction("Index");
            }

            if ((await _userManager.GetUsersInRoleAsync(role.Name ?? "")).Count > 0)
            {
                _notyf.Error("Bu role atanmış kullanıcılar var. Önce kullanıcılardan rolü kaldırınız.");
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            _notyf.Success("Rol silindi.");
            return RedirectToAction("Index");
        }
    }
}
