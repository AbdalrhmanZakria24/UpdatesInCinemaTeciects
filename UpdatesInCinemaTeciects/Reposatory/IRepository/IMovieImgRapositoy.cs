using UpdatesInCinemaTeciects.Models;

namespace UpdatesInCinemaTeciects.Reposatory.IRepository
{
    public interface IMovieImgRapositoy : IRepository<MoviesSupImg>
    {
        public void RemoveRange(IEnumerable<MoviesSupImg> moviesImgs);
    }
}
