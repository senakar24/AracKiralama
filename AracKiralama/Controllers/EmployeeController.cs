using AracKiralama.Models;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly LocationRepository _locationRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly UserManager<AppUser> _userManager;

        public EmployeeController(EmployeeRepository employeeRepository, LocationRepository locationRepository, IMapper mapper,
                                  INotyfService notyf, UserManager<AppUser> userManager)
        {
            _userManager = userManager;
            _employeeRepository = employeeRepository;
            _locationRepository = locationRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeRepository.GetAllWithLocationAsync();
            return View(_mapper.Map<List<EmployeeModel>>(employees));
        }

        public async Task<IActionResult> Add()
        {
            await LoadDropDowns();
            return View(new EmployeeModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(EmployeeModel form)
        {
            if (string.IsNullOrEmpty(form.Password))
            {
                ModelState.AddModelError("Password", "Çalışanın giriş yapabilmesi için parola belirleyiniz!");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropDowns();
                return View(form);
            }

            if (_employeeRepository.Where(e => e.Email == form.Email).Any())
            {
                _notyf.Error("Bu e-posta adresiyle kayıtlı bir çalışan var!");
                await LoadDropDowns();
                return View(form);
            }

            var account = new AppUser
            {
                UserName = form.Email,
                Email = form.Email,
                EmailConfirmed = true,
                FullName = form.FullName,
                PhoneNumber = form.Phone,
                IsActive = form.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            var result = await _userManager.CreateAsync(account, form.Password!);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", HomeController.IdentityErrorTr(error));
                }
                await LoadDropDowns();
                return View(form);
            }
            await _userManager.AddToRoleAsync(account, "Calisan");

            var employee = new Employee();
            employee.FullName = form.FullName;
            employee.Position = form.Position;
            employee.Phone = form.Phone;
            employee.Email = form.Email;
            employee.AppUserId = account.Id;
            employee.HireDate = form.HireDate;
            employee.Salary = form.Salary;
            employee.LocationId = form.LocationId;
            employee.IsActive = form.IsActive;
            employee.Created = DateTime.Now;
            employee.Updated = DateTime.Now;
            await _employeeRepository.AddAsync(employee);

            _notyf.Success("Çalışan Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null) return NotFound();

            await LoadDropDowns();
            var model = _mapper.Map<EmployeeModel>(employee);
            model.Password = null;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(EmployeeModel form)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDowns();
                return View(form);
            }

            var employee = await _employeeRepository.GetByIdAsync(form.Id);
            if (employee == null) return NotFound();

            employee.FullName = form.FullName;
            employee.Position = form.Position;
            employee.Phone = form.Phone;
            employee.Email = form.Email;
            employee.HireDate = form.HireDate;
            employee.Salary = form.Salary;
            employee.LocationId = form.LocationId;
            employee.IsActive = form.IsActive;
            employee.Updated = DateTime.Now;
            await _employeeRepository.UpdateAsync(employee);

            var account = await GetAccount(employee);
            if (account != null)
            {
                account.FullName = form.FullName;
                account.Email = form.Email;
                account.UserName = form.Email;
                account.PhoneNumber = form.Phone;
                account.IsActive = form.IsActive;
                account.Updated = DateTime.Now;
                var result = await _userManager.UpdateAsync(account);
                if (!result.Succeeded)
                {
                    _notyf.Warning("Giriş hesabı güncellenemedi: " + HomeController.IdentityErrorTr(result.Errors.First()));
                }
            }

            _notyf.Success("Çalışan Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Password(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null) return NotFound();

            var model = new EmployeePasswordModel { Id = employee.Id, FullName = employee.FullName, Email = employee.Email };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Password(EmployeePasswordModel form)
        {
            var employee = await _employeeRepository.GetByIdAsync(form.Id);
            if (employee == null) return NotFound();

            if (!ModelState.IsValid)
            {
                form.FullName = employee.FullName;
                form.Email = employee.Email;
                return View(form);
            }

            var account = await GetAccount(employee);
            if (account == null)
            {
                account = new AppUser
                {
                    UserName = employee.Email, Email = employee.Email, EmailConfirmed = true, FullName = employee.FullName,
                    PhoneNumber = employee.Phone, IsActive = employee.IsActive, Created = DateTime.Now, Updated = DateTime.Now
                };
                var create = await _userManager.CreateAsync(account, form.Password);
                if (!create.Succeeded)
                {
                    _notyf.Error(HomeController.IdentityErrorTr(create.Errors.First()));
                    return RedirectToAction("Index");
                }
                await _userManager.AddToRoleAsync(account, "Calisan");
                employee.AppUserId = account.Id;
                employee.Updated = DateTime.Now;
                await _employeeRepository.UpdateAsync(employee);
            }
            else
            {
                await _userManager.RemovePasswordAsync(account);
                var add = await _userManager.AddPasswordAsync(account, form.Password);
                if (!add.Succeeded)
                {
                    _notyf.Error(HomeController.IdentityErrorTr(add.Errors.First()));
                    return RedirectToAction("Index");
                }
            }

            _notyf.Success(employee.FullName + " için yeni parola kaydedildi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employees = await _employeeRepository.GetAllWithLocationAsync();
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) return NotFound();

            return View(_mapper.Map<EmployeeModel>(employee));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(EmployeeModel form)
        {
            var employee = await _employeeRepository.GetByIdAsync(form.Id);
            if (employee == null) return NotFound();

            var account = await GetAccount(employee);
            await _employeeRepository.DeleteAsync(form.Id);
            if (account != null)
            {
                await _userManager.DeleteAsync(account);
            }
            _notyf.Success("Çalışan Silindi");
            return RedirectToAction("Index");
        }

        private async Task<AppUser?> GetAccount(Employee employee)
        {
            if (employee.AppUserId == null) return null;
            return await _userManager.FindByIdAsync(employee.AppUserId.Value.ToString());
        }

        private async Task LoadDropDowns()
        {
            var locations = await _locationRepository.GetAllAsync();
            ViewBag.Locations = locations.Where(l => l.IsActive).Select(l => new SelectListItem
            {
                Text = l.Name,
                Value = l.Id.ToString()
            }).ToList();

            ViewBag.Positions = new SelectList(new[] { "Şube Müdürü", "Satış Danışmanı", "Teslim Görevlisi", "Teknisyen", "Muhasebe" });
        }
    }
}
