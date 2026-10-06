using Microsoft.EntityFrameworkCore;

namespace BookShoppingCartMvcUI.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _db;

        public StockRepository(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<Stock?> GetStockByBookId(int bookId)
            => await _db.Stocks.FirstOrDefaultAsync(s => s.BookId == bookId);

        public async Task<IEnumerable<StockDisplayModel>> GetStocks(string searchTerm = "")
        {
            var stocks = await (from book in _db.Books
                                join stock in _db.Stocks
                                on book.Id equals stock.BookId
                                into book_stock
                                from bookStock in book_stock.DefaultIfEmpty()
                                where string.IsNullOrWhiteSpace(searchTerm) ||
                                book.Title.ToLower().Contains(searchTerm.ToLower())
                                select new StockDisplayModel
                                {
                                    BookId = book.Id,
                                    Title = book.Title,
                                    Quantity = bookStock == null ? 0 : bookStock.Quantity
                                }).ToListAsync();
            return stocks;
        }

        public async Task ManageStock(StockDTO stockToManage)
        {
            var existingStock = await GetStockByBookId(stockToManage.BookId);
            if (existingStock is null)
            {
                var stock = new Stock
                {
                    BookId = stockToManage.BookId,
                    Quantity = stockToManage.Quantity
                };
                _db.Stocks.Add(stock);
            }
            else
                existingStock.Quantity = stockToManage.Quantity;
            await _db.SaveChangesAsync();
        }
    }
}
