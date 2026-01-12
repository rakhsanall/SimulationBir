namespace Simulyasiya1MPA101.Models
{
    public class Product:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Rate { get; set; }
        public int ReviewCount { get; set; }

    }
}
