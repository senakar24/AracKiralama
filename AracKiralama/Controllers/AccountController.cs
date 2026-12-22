using AracKiralama.Helpers;
using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RentalRepository _rentalRepository;
        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _env;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                                 RentalRepository rentalRepository, INotyfService notyf, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _rentalRepository = rentalRepository;
            _notyf = notyf;
            _env = env;
        }

        private bool IsStaff() => User.IsInRole("Admin") || User.IsInRole("Calisan");

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            return View(await ToProfileModel(user));
        }

        [HttpPost]
        public async Task<IActionResult> Profile(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            if (!ModelState.IsValid)
            {
                var info = await ToProfileModel(user);
                model.UserName = info.UserName;
                model.PhotoUrl = info.PhotoUrl;
                model.RentalCount = info.RentalCount;
                model.TotalSpent = info.TotalSpent;
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.Phone;
            user.LicenseNo = model.LicenseNo ?? "";
            if (model.PhotoFile != null)
            {
                user.PhotoUrl = FileHelper.SavePhoto(model.PhotoFile, _env.WebRootPath, "userPhotos");
            }
            user.Updated = DateTime.Now;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _notyf.Error(HomeController.IdentityErrorTr(result.Errors.First()));
                return RedirectToAction("Profile");
            }

            await _signInManager.RefreshSignInAsync(user);

            _notyf.Success("Bilgileriniz güncellendi.");
            return RedirectToAction("Profile");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", HomeController.IdentityErrorTr(error));
                }
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            _notyf.Success("Parolanız değiştirildi.");
            return RedirectToAction("Profile");
        }

        private async Task<ProfileModel> ToProfileModel(AppUser user)
        {
            var rentals = await _rentalRepository.GetAllAsync();
            var mine = rentals.Where(r => r.UserId == user.Id).ToList();

            return new ProfileModel
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email ?? "",
                Phone = user.PhoneNumber,
                LicenseNo = user.LicenseNo,
                PhotoUrl = user.PhotoUrl,
                RentalCount = mine.Count,
                TotalSpent = mine.Where(r => r.Status != RentalStatus.Iptal).Sum(r => r.TotalPrice + r.ExtraCharges)
            };
        }
    }
}
