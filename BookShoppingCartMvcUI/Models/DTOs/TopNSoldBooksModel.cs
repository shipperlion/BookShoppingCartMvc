namespace BookShoppingCartMvcUI.Models.DTOs;

public record TopNSoldBooksModel(string Title, string Author, int TotalUnitSold);

public record TopNSoldBooksVm(DateTime StartDate, DateTime EndDate, IEnumerable<TopNSoldBooksModel> TopNSoldBooks);