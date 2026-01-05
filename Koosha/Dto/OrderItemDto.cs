namespace Koosha.Dto
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public int Total { get; set; }
        public int OrderId { get; set; }
        public string OrdersCode { get; set; }
        public int ProductId { get; set; }
        public string ProductsName { get; set; }
        public int ProductsPrice { get; set; }
     

        public List<OrderDto> Orders { get; set; }
        public List<ProductDto> Products { get; set; }

        public OrderItemDto()
            {
            Orders = new List<OrderDto>();

            Products = new List<ProductDto>();
            }
         
      




    }
}
