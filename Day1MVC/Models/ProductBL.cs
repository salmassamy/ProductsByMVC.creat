namespace Day1MVC.Models
{
    public class ProductBL
    {
        private List<Product> products = new List<Product>()
        {
            new Product(){ Id=1, Name="Laptop", Price=15000, Description="Dell Laptop", Image="laptop.jpg"},
            new Product(){ Id=2, Name="Mobile", Price=8000, Description="Apple Mobile", Image="mobile.jpg"},
            new Product(){ Id=3, Name="Headphones", Price=500, Description="g9 Headphones", Image="headphone.jpg"}
        };

        public List<Product> GetAll()
        {
            return products;
        }

        public Product GetByID(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }
    }
}

