using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly RentalRepository _rentalRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
                              RentalRepository rentalRepository, IMapper mapper, INotyfService notyf)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _rentalRepository = rentalRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index(string? role)
        {
            var users = string.IsNullOrEmpty(role)
                ? _userManager.Users.ToList()
                : (await _userManager.GetUsersInRoleAsync(role)).ToList();

            ViewBag.Role = role;
            var models = _mapper.Map<List<UserModel>>(users.OrderBy(u => u.FullName).ToList());

            foreach (var item in models)
            {
                var user = users.First(u => u.Id == item.Id);
                item.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                item.RentalCount = _rentalRepository.Where(r => r.UserId == item.Id).Count();
            }

            return View(models);
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            var model = _mapper.Map<UserModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                return View(model);
            }

            if (!model.IsActive && await IsLastAdmin(user))
            {
                _notyf.Error("Sistemde en az bir aktif yönetici olması gerekir!");
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.Phone;
            user.TcNo = model.TcNo ?? "";
            user.LicenseNo = model.LicenseNo ?? "";
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _notyf.Error(HomeController.IdentityErrorTr(result.Errors.First()));
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                return View(model);
            }

            _notyf.Success("Kullanıcı Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Roles(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            var model = new UserRolesModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Roles = _roleManager.Roles.OrderBy(r => r.Name).ToList().Select(r => new RoleCheckModel
                {
                    Name = r.Name ?? "",
                    Description = r.Description,
                    Selected = userRoles.Contains(r.Name ?? "")
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Roles(UserRolesModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null) return NotFound();

            var selected = model.Roles.Where(r => r.Selected).Select(r => r.Name).ToList();
            var current = await _userManager.GetRolesAsync(user);

            if (selected.Count == 0)
            {
                _notyf.Error("Kullanıcının en az bir rolü olmalıdır!");
                return RedirectToAction("Roles", new { id = model.UserId });
            }

            if (current.Contains("Admin") && !selected.Contains("Admin") && await IsLastAdmin(user))
            {
                _notyf.Error("Sistemde en az bir yönetici olması gerekir!");
                return RedirectToAction("Roles", new { id = model.UserId });
            }

            await _userManager.RemoveFromRolesAsync(user, current.Except(selected));
            await _userManager.AddToRolesAsync(user, selected.Except(current));

            await _userManager.UpdateSecurityStampAsync(user);

            _notyf.Success(user.FullName + " için roller güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return NotFound();

            if (await IsLastAdmin(user))
            {
                _notyf.Error("Sistemde en az bir yönetici olması gerekir!");
                return RedirectToAction("Index");
            }

            if (_rentalRepository.Where(r => r.UserId == user.Id).Any())
            {
                _notyf.Error("Kiralama kaydı olan kullanıcı silinemez. Pasif yapabilirsiniz.");
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }

        private async Task<bool> IsLastAdmin(AppUser user)
        {
            if (!await _userManager.IsInRoleAsync(user, "Admin")) return false;
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return admins.Count(a => a.IsActive) < 2;
        }
    }
}
