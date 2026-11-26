namespace lab14_c_.Models.Entities
{
    public class Invoice : BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public DateTime Date { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal Total { get; set; }

        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}
