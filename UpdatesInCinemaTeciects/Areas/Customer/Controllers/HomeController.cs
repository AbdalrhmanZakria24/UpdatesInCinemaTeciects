using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UpdatesInCinemaTeciects.Utility;

namespace UpdatesInCinemaTeciects.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll},{Sd.EmployeeRoll},{Sd.CustomerRoll}")]
    public class HomeController : Controller
    { 
        public IUnitOfWork _UnitOfWork { get; }
        public HomeController(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            var movies =await _UnitOfWork.MovieReposatory.GetAsync();
            var SupImg =await _UnitOfWork.SupImgRapositoy.GetAsync();
            var ActorsImg =await _UnitOfWork.ActorImgRapositoy.GetAsync();

            return View(new CustomerVM()
            {
                movies = movies,
                Actors = ActorsImg,
                supImgs = SupImg
            });
           
        }

        public async Task<IActionResult> Item(int id,CancellationToken cancellationToken)
        {
            var movie =await _UnitOfWork.MovieReposatory.GetOneAsync(m => m.Id == id, include: new Expression<Func<Movie, object>>[]
        {
            m => m.SupImgs,
            m => m.Actors,
            m => m.Category,
            m => m.Cinema
        },cancellationToken:cancellationToken);
            if (movie == null)
            
                return NotFound();
            

            return View(movie);
        }
    }
}
