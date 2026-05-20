namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Cart
{
    public class CartResponse
    {
        public int Id { get; set; }
        public List<CartItemResponse> Items { get; set; } = new List<CartItemResponse>();

        public decimal TotalAmount => Items.Sum(i => i.Subtotal);
    }
}