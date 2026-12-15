using Practice_1.Models;

namespace Practice_1.Data
{
    public class Seeddata
    {
        //Simulate database with some data
        public static List<Category> Categories = new List<Category>(){
            new Category() { ID = 1, Name = "Iphone ku ki", Description = "Description 1", Products = new List<Product>() },
            new Category() { ID = 2, Name = "Android ba bi", Description = "Description 2", Products = new List<Product>() },
            new Category() { ID = 3, Name = "Mac mo bi", Description = "Description 3", Products = new List<Product>() },
            new Category() { ID = 4, Name = "Laptop", Description = "Description 4", Products = new List<Product>() },
            new Category() { ID = 5, Name = "Tablet", Description = "Description 5", Products = new List<Product>() },
            new Category() { ID = 6, Name = "Smartwatch", Description = "Description 6", Products = new List<Product>() },
        };
        public static List<Product> Products = new List<Product>()
        {
            new Product() { ID = 1, Name = "Iphone 14", Price = 1000, Description = "Description 1", CategoryID = 1 },
            new Product() { ID = 2, Name = "Samsung Galaxy S23", Price = 900, Description = "Description 2", CategoryID = 2 },
            new Product() { ID = 3, Name = "MacBook Pro", Price = 2000, Description = "Description 3", CategoryID = 3 },
            new Product() { ID = 4, Name = "Iphone 15", Price = 1200, Description = "Description 4", CategoryID = 1 },
            new Product() { ID = 5, Name = "Google Pixel 8", Price = 800, Description = "Description 5", CategoryID = 2 },
            new Product() { ID = 6, Name = "MacBook Air", Price = 1500, Description = "Description 6", CategoryID = 3 },
            new Product() { ID = 7, Name = "Dell XPS 15", Price = 1800, Description = "Description 7", CategoryID = 4 },
            new Product() { ID = 8, Name = "iPad Air", Price = 700, Description = "Description 8", CategoryID = 5 },
            new Product() { ID = 9, Name = "Apple Watch Series 9", Price = 500, Description = "Description 9", CategoryID = 6 },
            new Product() { ID = 10, Name = "Galaxy Tab S9", Price = 850, Description = "Description 10", CategoryID = 5 },
        };

        static Seeddata()
        {
            foreach (var category in Categories)
            {
                category.Products = Products
                    .Where(product => product.CategoryID == category.ID)
                    .ToList();
            }
        }
    }
}
