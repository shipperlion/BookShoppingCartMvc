namespace BookShoppingCartMvcUI
{
    public interface IHomeRepository
    {
        public Task<IEnumerable<Book>> GetBooks(string searchTerm = "", int genreId = 0);
        public Task<IEnumerable<Genre>> GetGenres();
    }
}