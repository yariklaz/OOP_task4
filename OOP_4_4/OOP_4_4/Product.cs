using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_4
{
    public class Product
    {
        public string Name { get; set; }        
        public decimal Price { get; set; }      
        public string Country { get; set; }     
        public DateTime PackingDate { get; set; }
        public string Description { get; set; } 

        public Product(string name, decimal price, string country, DateTime packingDate, string description)
        {
            Name = name;
            Price = price;
            Country = country;
            PackingDate = packingDate;
            Description = description;
        }

        public Product() { } 
    }
}
