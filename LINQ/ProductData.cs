using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public class ProductData
    {
        public static readonly List<Product> Products = new List<Product>
        {
            new Product()
            {
                Id = 1,
                Name = "Samsung Phone",
                Category = "Electronics",
                Price = 250,
                Amount = 20
            },            
            new Product()
            {
                Id = 2,
                Name = "Water",
                Category = "Drinks",
                Price = 1,
                Amount = 50
            },            
            new Product()
            {
                Id = 3,
                Name = "Carrot",
                Category = "Vegetables",
                Price = 2,
                Amount = 23
            },            
            new Product()
            {
                Id = 4,
                Name = "Hammer",
                Category = "Tools",
                Price = 15,
                Amount = 41
            },            
            new Product()
            {
                Id = 5,
                Name = "Apple",
                Category = "Fruit",
                Price = 2,
                Amount = 30
            },            
            new Product()
            {
                Id = 6,
                Name = "Fish",
                Category = "Meat",
                Price = 13,
                Amount = 23
            },            
            new Product()
            {
                Id = 7,
                Name = "Shoes",
                Category = "Clothes",
                Price = 35,
                Amount = 15
            },            
            new Product()
            {
                Id = 8,
                Name = "Lego Star Wars",
                Category = "Toys",
                Price = 300,
                Amount = 5
            },            
            new Product()
            {
                Id = 9,
                Name = "Basketball",
                Category = "Sport",
                Price = 10,
                Amount = 20
            },            
            new Product()
            {
                Id = 10,
                Name = "Bike",
                Category = "Vehicle",
                Price = 150,
                Amount = 3
            },
        };
    }
}
