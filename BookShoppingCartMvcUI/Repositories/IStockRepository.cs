
namespace BookShoppingCartMvcUI.Repositories
{
    public interface IStockRepository
    {
        Task<Stock?> GetStockByBookId(int bookId);
        Task<IEnumerable<StockDisplayModel>> GetStocks(string searchTerm = "");
        Task ManageStock(StockDTO stockToManage);
    }
}