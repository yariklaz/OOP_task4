using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_4
{
    public class Book : Product
    {
        public int PageCount { get; set; }      
        public string Publisher { get; set; }   
        public string Authors { get; set; }     

        public Book(string name, decimal price, string country, System.DateTime packingDate, string description,
                    int pageCount, string publisher, string authors)
            : base(name, price, country, packingDate, description)
        {
            PageCount = pageCount;
            Publisher = publisher;
            Authors = authors;
        }
    }
}
