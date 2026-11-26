namespace lab14_c_.Models.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}
