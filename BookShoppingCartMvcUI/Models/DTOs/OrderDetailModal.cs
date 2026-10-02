namespace BookShoppingCartMvcUI.Models.DTOs;

public class OrderDetailModal
{
    public string DivId { get; set; }
    public IEnumerable<OrderDetail> OrderDetails { get; set; }
}
