using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UpdatesInCinemaTeciects.Utility;

namespace UpdatesInCinemaTeciects.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll},{Sd.EmployeeRoll},{Sd.CustomerRoll}")]
    public class PromotionController : Controller
    {
        public IUnitOfWork _UnitOfWork { get; }
        public UserManager<ApplicationUser> _UserMang { get; }

        public PromotionController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userMang)
        {
            _UnitOfWork = unitOfWork;
            _UserMang = userMang;
        }
        public async Task<IActionResult> Index()
        {
           var prom= await _UnitOfWork.Promotionrepository.GetAsync();
            if (prom is null) return NotFound();

            return View(prom);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Promotion());
        }
        [HttpPost]
       
        public async Task<IActionResult> Create(Promotion promotion, CancellationToken cancellationToken)
        {

            await _UnitOfWork.Promotionrepository.CreateAsync(promotion, cancellationToken);
            await _UnitOfWork.CommitAsync();
            TempData["Success-Notification"] = "Promotion Created Succssefull";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {

            var promotion = await _UnitOfWork.Promotionrepository.GetOneAsync(c => c.Id == id, null, cancellationToken);

            if (promotion == null)
                return NotFound();

            return View(promotion);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Promotion promotion)
        {

            _UnitOfWork.Promotionrepository.Update(promotion);
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {

            var Promotion = await _UnitOfWork.Promotionrepository.GetOneAsync(c => c.Id == id, null, cancellationToken);

            if (Promotion == null)
                return NotFound();

            return View(Promotion);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {

            var Promotion = await _UnitOfWork.Promotionrepository.GetOneAsync(c => c.Id == id, null, cancellationToken);
            if (Promotion == null)
                return NotFound();


            _UnitOfWork.Promotionrepository.Remove(Promotion);
            await _UnitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
