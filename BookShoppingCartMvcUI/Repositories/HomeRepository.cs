using Microsoft.EntityFrameworkCore;
using NuGet.Common;

namespace BookShoppingCartMvcUI.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly ApplicationDbContext _db;
        public HomeRepository(ApplicationDbContext db)
        {
           _db = db;
        }

        public async Task<IEnumerable<Genre>> GetGenres()
        {
            IEnumerable<Genre> genres = await _db.Genres.ToListAsync();
            return genres;
        }

        public async Task<IEnumerable<Book>> GetBooks(string searchTerm="", int genreId = 0)
        {
            searchTerm = searchTerm.ToLower();
            IEnumerable<Book> books = await (from book in _db.Books
                         join genre in _db.Genres
                         on book.GenreId equals genre.Id
                         join stock in _db.Stocks
                         on book.Id equals stock.BookId
                         into book_stocks
                         from bookWithStock in book_stocks.DefaultIfEmpty()
                         // TODO: Check how search term should work. With .StartsWith() or .Contains()?
                         where string.IsNullOrWhiteSpace(searchTerm) || (book != null && book.Title.ToLower().Contains(searchTerm))
                         select new Book
                         {
                             Id = book.Id,
                             Title = book.Title,
                             Image = book.Image,
                             Author = book.Author,
                             GenreId = book.GenreId,
                             Price = book.Price,
                             GenreName = genre.GenreName,
                             Quantity = bookWithStock==null?0:bookWithStock.Quantity
                         }
                         ).ToListAsync();
            if (genreId > 0)
            {
                books=books.Where(a=>a.GenreId== genreId).ToList();

                // Remark: It is not a good practive. First the records are retrieved from the db, then filtered by genreId
                // So, filtering is done at the client side BUT it should be done at the db side

                // TODO: Filter in the LINQ query
            }
            return books;
        }
    }
}
