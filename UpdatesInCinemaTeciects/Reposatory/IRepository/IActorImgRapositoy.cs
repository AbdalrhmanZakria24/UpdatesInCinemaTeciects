using UpdatesInCinemaTeciects.Models;

namespace UpdatesInCinemaTeciects.Reposatory.IRepository
{
    public interface IActorImgRapositoy :IRepository<Actor>
    {
        public void RemoveRange(IEnumerable<Actor> actors);
    }
}
