using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierSoft
{
    class SoldVector
    {

        public int number { get; set; }
        public String goodID {get;set;}
        public String goodName { get; set; }
        public int quantumn { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal SoldPrice { get; set; }
        public decimal profit { get; set; }

        public SoldVector(int num, String ID, String Name, int quan, decimal soldPrice, decimal _profit) 
        {
            number = num;
            goodID = ID;
            goodName = Name;
            quantumn = quan;
            SoldPrice = soldPrice;
            PricePerUnit = soldPrice / quan;
            profit = _profit;
        }

    }
}
