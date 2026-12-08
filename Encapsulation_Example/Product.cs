using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation_Example
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }


        private static void Validate(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }
            if (name.Trim().Length > 150)
                throw new ArgumentException("Product name cannot exceed 150 characters.");
            if (price <= 0)
            {
                throw new ArgumentException("Product price must be greater than zero.");
            }
        }

        public void Update(string name, string description, decimal price)
        {
            Validate(name, price);
            Name = name;
            Description = description;
            Price = price;
           
        }

        public Product(string name, string description, decimal price)
        {
            Validate(name, price);
            Name = name;
            Description = description;
            Price = price;          

        }
    }
}
