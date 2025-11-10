

namespace UpdatesInCinemaTeciects.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        
        IRepository<Movie> MovieReposatory { get; }
        IRepository<Category> CategoryReposatory { get; }
        IRepository<Cinema> CinemaReposatory { get; }
        IActorImgRapositoy ActorImgRapositoy { get; }
        IMovieImgRapositoy SupImgRapositoy { get; }
        public IRepository<ApplicationUserOTP> ApplicationUserOTPrepository { get; }
        public IRepository<Cart> Cartrepository { get; }

        public IRepository<Promotion> Promotionrepository { get; }
        Task<int> CommitAsync();
    }
}