
namespace BookShoppingCartMvcUI.Repositories
{
    public interface IReportRepository
    {
        Task<IEnumerable<TopNSoldBooksModel>> GetTopNSellingBooksByDate(DateTime startDate, DateTime endDate);
    }
}