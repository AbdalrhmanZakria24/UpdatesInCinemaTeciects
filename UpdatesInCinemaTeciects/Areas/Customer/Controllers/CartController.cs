using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;
using System.CodeDom;
using System.Threading;
using System.Threading.Tasks;
using UpdatesInCinemaTeciects.Utility;

namespace UpdatesInCinemaTeciects.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll},{Sd.EmployeeRoll},{Sd.CustomerRoll}")]
    public class CartController : Controller
    {
        public IUnitOfWork _UnitOfWork { get; }
        public UserManager<ApplicationUser> _UserMang { get; }

        public CartController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userMang)
        {
            _UnitOfWork = unitOfWork;
            _UserMang = userMang;
        }
        public async Task<IActionResult> Index(string? promoCode = null)
        {
            var user = await _UserMang.GetUserAsync(User);
            if (user is null) return NotFound();
            var filmincart = await _UnitOfWork.Cartrepository.GetAsync(s => s.ApplicationUserId == user.Id
            , include: new Expression<Func<Cart, object>>[]
        {
            c => c.Movie,
            c => c.Movie.SupImgs,
            c => c.Movie.Actors,
            c => c.Movie.Category,
            c => c.Movie.Cinema
        });
            if (promoCode is not null)
            {
                var Promotion = await _UnitOfWork.Promotionrepository.GetOneAsync(p => p.Code == promoCode);

                if (Promotion is not null)
                {
                    var Movieincart = filmincart.FirstOrDefault(c => c.MovieId == Promotion.MovieId);

                    if (Movieincart is not null)
                    {
                        if (Promotion.Isvalid &&Promotion.ValidTo < DateTime.UtcNow && Promotion.MaxUsing > 0)
                        {
                            Movieincart.price = Movieincart.price - (Movieincart.price * Promotion.Descount / 100);
                            Promotion.MaxUsing -= 1;
                            await _UnitOfWork.CommitAsync();
                            TempData["PromoSuccess"] = "Promo applied successfully!";
                        }
                        else
                        {
                            TempData["PromoError"] = "Invalid promo code!";
                        }

                    }

                }
                else
                {
                    TempData["PromoError"] = " Invalid promo code!";
                }
            }

            return View(filmincart);
        }
        [HttpPost]
        public async Task<IActionResult> AddToCard(int id, CancellationToken cancellationToken, int count)
        {

            var user = await _UserMang.GetUserAsync(User);
            var movieDb = await _UnitOfWork.MovieReposatory.GetOneAsync(m => m.Id == id);
            if (movieDb is null) return NotFound();
            if (user is null) return NotFound();

            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );

            if (cart is not null)
            {
                cart.Count += count;
            }
            else
            {
                await _UnitOfWork.Cartrepository.CreateAsync(new()
                {
                    ApplicationUserId = user.Id,
                    MovieId = id,
                    price = movieDb.Price,
                    Count = count
                }, cancellationToken);
            }


            await _UnitOfWork.CommitAsync();

            TempData["success"] = " Ticket added to cart successfully!";
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> IncrementCount(int id, CancellationToken cancellationToken)
        {
            var user = await _UserMang.GetUserAsync(User);
            if (user is null) return NotFound();
            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );
            if (cart is null) return NotFound();
            cart.Count += 1;
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DecrementCount(int id, CancellationToken cancellationToken)
        {
            var user = await _UserMang.GetUserAsync(User);
            if (user is null) return NotFound();
            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );
            if (cart is null) return NotFound();
            if (cart.Count > 1)
                cart.Count -= 1;
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var user = await _UserMang.GetUserAsync(User);
            if (user is null) return NotFound();
            var cart = await _UnitOfWork.Cartrepository.GetOneAsync(
       m => m.MovieId == id && m.ApplicationUserId == user.Id,
                 cancellationToken: cancellationToken
              );
            if (cart is null) return NotFound();
            _UnitOfWork.Cartrepository.Remove(cart);
            await _UnitOfWork.CommitAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Pay()
        {
            var user = await _UserMang.GetUserAsync(User);

            if (user is null) return NotFound();

            var cart = await _UnitOfWork.Cartrepository.GetAsync(e => e.ApplicationUserId == user.Id,
                include: new Expression<Func<Cart, object>>[]
                {
                    e => e.Movie
                });

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/Customer/Cart/PaymentSuccess",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/Customer/Cart/PaymentFailed",

            };

            foreach (var item in cart)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Movie.Name,
                            
                        },
                        UnitAmount = (long)item.price * 100,

                    },
                    Quantity = item.Count,
                });
            }

            var service = new SessionService();
            var session = service.Create(options);
            return Redirect(session.Url);
        }
        public async Task<IActionResult> Checkout()
        {
            var user = await _UserMang.GetUserAsync(User);
            if (user is null) return NotFound();

            var cart = await _UnitOfWork.Cartrepository.GetAsync(c => c.ApplicationUserId == user.Id);

            ViewBag.Total = cart.Sum(c => c.Count * c.price);

            return View();
        }
        public IActionResult PaymentSuccess()
        {
            return View();
        }

        public IActionResult PaymentFailed()
        {
            return View();
        }


    }
}
