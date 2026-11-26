namespace lab14_c_.Models.Entities
{
    public class Detail : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; } = null!;

        /// <summary>Cantidad.</summary>
        public int Amount { get; set; }

        /// <summary>Precio unitario al momento de la venta.</summary>
        public decimal Price { get; set; }

        public decimal SubTotal { get; set; }
    }
}
