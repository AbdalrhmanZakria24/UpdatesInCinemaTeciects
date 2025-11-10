using UpdatesInCinemaTeciects.Data;
using UpdatesInCinemaTeciects.Models;
using UpdatesInCinemaTeciects.Reposatory.IRepository;
using UpdatesInCinemaTeciects.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace UpdatesInCinemaTeciects.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        
        public UnitOfWork(IRepository<Movie> movieReposatory,
            IRepository<Category> categoryReposatory,
            IRepository<Cinema> cinemaReposatory,
            IRepository<ApplicationUserOTP> ApplicationUserOTPrepository,
            IActorImgRapositoy actorImgRapositoy,
            IMovieImgRapositoy supImgRapositoy,
            IRepository<Cart> Cartrepository,
            IRepository<Promotion> Promotionrepository,
            ApplicationDbContext context
           
            )

        {
            MovieReposatory = movieReposatory;
            CategoryReposatory = categoryReposatory;
            CinemaReposatory = cinemaReposatory;
            this.ApplicationUserOTPrepository = ApplicationUserOTPrepository;
            ActorImgRapositoy = actorImgRapositoy;
            SupImgRapositoy = supImgRapositoy;
            this.Cartrepository = Cartrepository;
            this.Promotionrepository = Promotionrepository;
            _context = context;
           
        }

        public IRepository<Movie> MovieReposatory {  get; set; }

        public IRepository<Category> CategoryReposatory { get; set; }

        public IRepository<Cinema> CinemaReposatory {  get; set; }
        public IRepository<ApplicationUserOTP> ApplicationUserOTPrepository { get; }
        public IActorImgRapositoy ActorImgRapositoy {  get; set; }

        public IMovieImgRapositoy SupImgRapositoy {  get; set; }
        public IRepository<Cart> Cartrepository { get; }
        public IRepository<Promotion> Promotionrepository { get; }

        public void Dispose()
        {
            _context.Dispose();
        }
        public async Task<int> CommitAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error : {ex.Message}");
                return 0;
            }

        }
    }
}
