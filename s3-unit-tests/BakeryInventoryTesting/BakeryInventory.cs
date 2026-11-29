using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BakeryInventoryTesting
{
    internal class BakeryInventory : BakeryItem
    {
        public static List<BakeryItem> items = new List<BakeryItem>();

        public BakeryInventory()
        {
            items = new List<BakeryItem>
            {
                new BakeryItem { Name = "Cake" , Price = 5 , Quantity = 10 , ExpirationDate = DateTime.Now.AddDays(7) },
                new BakeryItem { Name = "Pie" , Price = 5 , Quantity = 10 , ExpirationDate = DateTime.Now.AddDays(6) }
            };
        }

        public bool AddItem(BakeryItem BI)
        {
            if (!IsExpired(BI))
            {
                if (items.Any(x => x.Name == BI.Name))
                {
                    TestContext.WriteLine("Name is already use.");
                    return false;
                }
                items.Add(BI);
                return true;
            }
            TestContext.Write("BakeryItem is Expired.");
            return false;
        }

        public bool RemoveItems(string str)
        {
            var check = items.Any(x => x.Name == str);
            if (check)
            {
                items.RemoveAll(x => x.Name == str);
                return true;
            }
            return false;
        }

        public decimal GetTotalValue()
        {
            TestContext.WriteLine(items.Sum(x => x.Quantity * x.Price));
            return items.Sum(x => x.Quantity * x.Price);
        }
    }
}
