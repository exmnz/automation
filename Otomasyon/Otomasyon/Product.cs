using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Otomasyon
{
    public class Product
    {
        public int ID { get; set; }
        public int ProductCode { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public int Plu { get; set; }
        public int UnitTypeID { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalesPrice { get; set; }
    }
}
