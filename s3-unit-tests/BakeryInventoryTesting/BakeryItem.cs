using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BakeryInventoryTesting
{
    internal class BakeryItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }

        public bool IsExpired(BakeryItem BI)
        {
            return BI.ExpirationDate <= DateTime.Now ? true : false;
        }
    }
}
