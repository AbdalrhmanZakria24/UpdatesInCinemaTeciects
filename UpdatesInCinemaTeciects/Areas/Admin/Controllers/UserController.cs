using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using UpdatesInCinemaTeciects.Utility;

namespace UpdatesInCinemaTeciects.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll},{Sd.EmployeeRoll}")]
    public class UserController : Controller
    {
        public UserManager<ApplicationUser> _UserManager { get; }

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _UserManager = userManager;
        }



        public IActionResult Index()
        {
            var users = _UserManager.Users.AsNoTracking().AsQueryable();
            return View(users.AsEnumerable());
        }
        public async Task<IActionResult> LockUnLock(string id)
        {
            var user = await _UserManager.FindByIdAsync(id);
            if (user is null) return NotFound();
            user.LockoutEnabled = !user.LockoutEnabled;
            if (await _UserManager.IsInRoleAsync(user, Sd.SuperAdminRoll))
            {
                TempData["Error"] = "Can not Lock Super Admin";
            }
            else
            {
                if (user.LockoutEnd is not null && user.LockoutEnd > DateTime.UtcNow)
                {

                    user.LockoutEnd = DateTime.UtcNow;
                }
                else
                {

                    user.LockoutEnd = DateTime.UtcNow.AddMonths(1);
                }
                await _UserManager.UpdateAsync(user);
                TempData["Success"] = "Done";
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = new List<SelectListItem>()
            {
              new SelectListItem{ Value = Sd.SuperAdminRoll, Text = "Super Admin"},
              new SelectListItem{ Value = Sd.AdminRoll, Text = "Admin"},
              new SelectListItem{ Value = Sd.EmployeeRoll, Text = "Employee"},
              new SelectListItem{ Value = Sd.CustomerRoll, Text = "Customer"}
            };

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ApllicationUserVM apllicationUserVM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new List<SelectListItem>()
                {
                  new SelectListItem{ Value = Sd.SuperAdminRoll, Text = "Super Admin"},
                  new SelectListItem{ Value = Sd.AdminRoll, Text = "Admin"},
                  new SelectListItem{ Value = Sd.EmployeeRoll, Text = "Employee"},
                   new SelectListItem{ Value = Sd.CustomerRoll, Text = "Customer"}
                };
                return View(apllicationUserVM);
            }
            var user = new ApplicationUser
            {
                UserName = apllicationUserVM.Email,
                Email = apllicationUserVM.Email,
                Name = apllicationUserVM.Name,
                PhoneNumber = apllicationUserVM.PhoneNumber,
                Address = apllicationUserVM.Address
            };
            var result= await _UserManager.CreateAsync(user,apllicationUserVM.NewPassword!);
            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("Email", error.Description);

                ViewBag.Roles = new List<SelectListItem>()
                {
                 new SelectListItem{ Value = Sd.SuperAdminRoll, Text = "Super Admin"},
                 new SelectListItem{ Value = Sd.AdminRoll, Text = "Admin"},
                 new SelectListItem{ Value = Sd.EmployeeRoll, Text = "Employee"}
                };

                return View(apllicationUserVM);
            }
            if (!string.IsNullOrEmpty(apllicationUserVM.Role))
                await _UserManager.AddToRoleAsync(user, apllicationUserVM.Role);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _UserManager.FindByIdAsync(id);
            if (user is null) return NotFound();

            
            ViewBag.Roles = new List<SelectListItem>()
    {
        new SelectListItem{ Value = Sd.SuperAdminRoll, Text = "Super Admin"},
        new SelectListItem{ Value = Sd.AdminRoll, Text = "Admin"},
        new SelectListItem{ Value = Sd.EmployeeRoll, Text = "Employee"},
        new SelectListItem{ Value = Sd.CustomerRoll, Text = "Customer"}
    };

            var userRoles = await _UserManager.GetRolesAsync(user);

            var vm = new ApllicationUserVM
            {
                Name = user.Name,
                Email = user.Email!,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                Role = userRoles.FirstOrDefault()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, ApllicationUserVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new List<SelectListItem>()
        {
            new SelectListItem{ Value = Sd.SuperAdminRoll, Text = "Super Admin"},
            new SelectListItem{ Value = Sd.AdminRoll, Text = "Admin"},
            new SelectListItem{ Value = Sd.EmployeeRoll, Text = "Employee"}
        };
                return View(model);
            }

            var user = await _UserManager.FindByIdAsync(id);
            if (user is null) return NotFound();

          
            if (await _UserManager.IsInRoleAsync(user, Sd.SuperAdminRoll) &&
                !User.IsInRole(Sd.SuperAdminRoll))
            {
                TempData["Error"] = "You cannot edit a Super Admin!";
                return RedirectToAction("Index");
            }

            user.Name = model.Name;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;

            await _UserManager.UpdateAsync(user);

            
            var oldRoles = await _UserManager.GetRolesAsync(user);
            await _UserManager.RemoveFromRolesAsync(user, oldRoles);

            if (!string.IsNullOrEmpty(model.Role))
                await _UserManager.AddToRoleAsync(user, model.Role);

            TempData["Success"] = "User updated successfully ";
            return RedirectToAction("Index");
        }

    }
}
