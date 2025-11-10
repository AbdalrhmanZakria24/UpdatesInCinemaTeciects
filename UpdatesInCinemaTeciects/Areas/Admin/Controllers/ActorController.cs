
namespace UpdatesInCinemaTeciects.Areas.Admin.Controllers
{
    public class ActorController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {
           return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //[HttpPost]
        //public IActionResult Create()
        //{
        //    return View();
        //}
        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }
        //[HttpPost]
        //public IActionResult Edit()
        //{
        //    return View();
        //}
        [HttpGet]
        public IActionResult Delete()
        {
            return View();
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed()
        {
            return View();
        }
    }
}
