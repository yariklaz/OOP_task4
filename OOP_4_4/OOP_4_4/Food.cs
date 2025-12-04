using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_4
{
    public class Food : Product
    {
        public DateTime ExpirationDate { get; set; } 
        public double Quantity { get; set; }         
        public string Unit { get; set; }          

        public Food(string name, decimal price, string country, DateTime packingDate, string description,
                    DateTime expirationDate, double quantity, string unit)
            : base(name, price, country, packingDate, description)
        {
            ExpirationDate = expirationDate;
            Quantity = quantity;
            Unit = unit;
        }
    }
}
