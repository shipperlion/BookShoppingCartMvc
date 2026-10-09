using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookShoppingCartMvcUI.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _db;

        public ReportRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<TopNSoldBooksModel>> GetTopNSellingBooksByDate(DateTime startDate, DateTime endDate)
        {
            var startDateParam = new SqlParameter("@startDate", startDate);
            var endDateParam = new SqlParameter("@endDate", endDate);
            var topFiveSoldBooks =
                await _db.Database.SqlQueryRaw<TopNSoldBooksModel>
                ("exec Usp_GetTopNSellingBooksByDate @startDate,@endDate",
                startDateParam, endDateParam)
                .ToListAsync();
            return topFiveSoldBooks;
        }
    }
}
