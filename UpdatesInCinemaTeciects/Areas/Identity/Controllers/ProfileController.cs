using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Threading.Tasks;

namespace UpdatesInCinemaTeciects.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Authorize]
    public class ProfileController : Controller
    {
        public UserManager<ApplicationUser> _UserManager { get; }
        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _UserManager = userManager;
        }


        public async Task<IActionResult> Index()
        {
            var users = await _UserManager.GetUserAsync(User);
            if (users is null)
                return NotFound();

            var UserVM = users.Adapt<ApllicationUserVM>();

            return View(UserVM);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(ApllicationUserVM UserVM)
        {
            var user = await _UserManager.GetUserAsync(User);
            if (user is null)
                return NotFound();
            user.Email = UserVM.Email;
            user.Name = UserVM.Name;
            user.Address = UserVM.Address;
            user.PhoneNumber = UserVM.PhoneNumber;

            await _UserManager.UpdateAsync(user);
            TempData["Success"] = "Update Profile Success";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdatePassword(ApllicationUserVM UserVM)
        {
            var user = await _UserManager.GetUserAsync(User);
            if (user is null)
                return NotFound();
            if (UserVM.CurrentPassword is null || UserVM.NewPassword is null)
                return NotFound();

            var result = await _UserManager.ChangePasswordAsync(user, UserVM.CurrentPassword,
                UserVM.NewPassword);
            if (!result.Succeeded)
                TempData["Error"] =string.Join(", "
                    ,result.Errors.Select(s=>s.Description));      
            else
                TempData["Success"] = "Update Profile Success";
            return RedirectToAction("Index");
        }
    }
}
