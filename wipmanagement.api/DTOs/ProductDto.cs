namespace wipmanagement.api.DTOs
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string QRCode { get; set; } = string.Empty;
        // Category and quantity exposed to frontend
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }

        // Provide a simple 'id' string property (frontend expects product.id)
        public string id => ProductCode ?? string.Empty;
    }
}