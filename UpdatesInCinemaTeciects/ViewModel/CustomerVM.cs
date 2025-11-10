namespace UpdatesInCinemaTeciects.ViewModel
{
    public class CustomerVM
    {
        public IEnumerable<Movie>? movies { get; set; }
        public IEnumerable<MoviesSupImg>? supImgs { get; set; }
        public IEnumerable<Actor>? Actors { get; set; }
    }
}
