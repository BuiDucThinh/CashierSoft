using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseAdmin;
using System.Collections.ObjectModel;

namespace CashierSoft
{
    class SoldList_Model
    {
        public List<SoldVector> SoldList;
        public decimal TotalPrice;
        public int count;

        public SoldList_Model()
        {
            SoldList = new List<SoldVector>();
            TotalPrice = 0;
            count = 0;
        }

        public void ScanEventEffect(GoodsList good)
        {
            bool flag;
            decimal temp;
            decimal acquisitionCost;
            if(good.AcquisitionCost == null)
            {
                acquisitionCost = (decimal)good.OnePrice*(100-good.ProfitMargin)/100;
            }
            else
                acquisitionCost = (decimal)good.AcquisitionCost;
            
            // neu danh sach cac mon hang chua co gi
            if (SoldList.Count == 0)
            {
                SoldList.Add(new SoldVector((SoldList.Count + 1), good.GoodID, good.GoodName, 1, good.OnePrice,(decimal)(good.OnePrice - acquisitionCost)));
                TotalPrice = TotalPrice + good.OnePrice;
                count = 1;
            }
            else // danh sach da co mon hang
            {                
                // travel SoldList, set flag = true and reset TotalPrice = 0.
                flag = true; // co duyet duoc phan tu co
                TotalPrice = 0; // tong gia bang 0
                foreach (SoldVector m in SoldList)// doi voi moi phan tu trong danh sach
                {
                    if (m.goodID == good.GoodID)// neu co cung ma id voi id vua scan duoc
                    {
                        //update quantumn, PricePerUnit and SoldPrice.
                        m.quantumn = m.quantumn + 1;// tang so luong len 1

                        // ======================================================================= 5
                        if (good.Block5Price != null && m.quantumn > good.Block5Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block5Price / good.Block5Number);
                            m.SoldPrice = (decimal)(m.PricePerUnit * m.quantumn);
                            temp = m.SoldPrice % 1000;
                            if (temp > 0 && temp <= 500)
                                m.SoldPrice = m.SoldPrice + 500 - temp;
                            else if (temp > 500 && temp < 1000)
                                m.SoldPrice = m.SoldPrice + 1000 - temp;
                        }
                        else if (good.Block5Price != null && m.quantumn == good.Block5Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block5Price / good.Block5Number);
                            m.SoldPrice = (decimal)good.Block5Price;
                        }

                        // ======================================================================= 4
                        else if (good.Block4Price != null && m.quantumn > good.Block4Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block4Price / good.Block4Number);
                            m.SoldPrice = (decimal)(m.PricePerUnit * m.quantumn);
                            temp = m.SoldPrice % 1000;
                            if (temp > 0 && temp <= 500)
                                m.SoldPrice = m.SoldPrice + 500 - temp;
                            else if (temp > 500 && temp < 1000)
                                m.SoldPrice = m.SoldPrice + 1000 - temp;
                        }
                        else if (good.Block4Price != null && m.quantumn == good.Block4Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block4Price / good.Block4Number);
                            m.SoldPrice = (decimal)good.Block4Price;
                        }

                        // ======================================================================= 3
                        else if (good.Block3Price != null && m.quantumn > good.Block3Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block3Price / good.Block3Number);
                            m.SoldPrice = (decimal)(m.PricePerUnit * m.quantumn);
                            temp = m.SoldPrice % 1000;
                            if (temp > 0 && temp <= 500)
                                m.SoldPrice = m.SoldPrice + 500 - temp;
                            else if (temp > 500 && temp < 1000)
                                m.SoldPrice = m.SoldPrice + 1000 - temp;
                        }
                        else if (good.Block3Price != null && m.quantumn == good.Block3Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block3Price / good.Block3Number);
                            m.SoldPrice = (decimal)good.Block3Price;
                        }

                        // ======================================================================= 2
                        else if (good.Block2Price != null && m.quantumn > good.Block2Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block2Price / good.Block2Number);
                            m.SoldPrice = (decimal)(m.PricePerUnit * m.quantumn);
                            temp = m.SoldPrice % 1000;
                            if (temp > 0 && temp <= 500)
                                m.SoldPrice = m.SoldPrice + 500 - temp;
                            else if (temp > 500 && temp < 1000)
                                m.SoldPrice = m.SoldPrice + 1000 - temp;
                        }
                        else if (good.Block2Price != null && m.quantumn == good.Block2Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block2Price / good.Block2Number);
                            m.SoldPrice = (decimal)good.Block2Price;
                        }

                        // ======================================================================= 1
                        else if (good.Block1Price != null && m.quantumn > good.Block1Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block1Price / good.Block1Number);
                            m.SoldPrice = (decimal)(m.PricePerUnit * m.quantumn);
                            temp = m.SoldPrice % 1000;
                            if (temp > 0 && temp <= 500)
                                m.SoldPrice = m.SoldPrice + 500 - temp;
                            else if (temp > 500 && temp < 1000)
                                m.SoldPrice = m.SoldPrice + 1000 - temp;
                        }
                        else if (good.Block1Price != null && m.quantumn == good.Block1Number)
                        {
                            m.PricePerUnit = (decimal)(good.Block1Price / good.Block1Number);
                            m.SoldPrice = (decimal)good.Block1Price;
                        }

                        // ======================================================================= 0
                        else
                        {
                            m.PricePerUnit = good.OnePrice;
                            m.SoldPrice = (decimal)(m.PricePerUnit * m.quantumn);
                        }
                        flag = false;
                        TotalPrice = TotalPrice + m.SoldPrice;
                        m.profit = m.SoldPrice - m.quantumn * acquisitionCost;
                    }
                    else
                    {
                        TotalPrice = TotalPrice + m.SoldPrice;
                    }
                }

                if (flag)
                {
                    SoldList.Add(new SoldVector((SoldList.Count + 1), good.GoodID, good.GoodName, 1, good.OnePrice, (decimal)(good.OnePrice - acquisitionCost)));
                    TotalPrice = TotalPrice + good.OnePrice;
                    count = count + 1;
                }
            }           
        }

        public void UpdateQuantum(int selectedIndex, int newQuantum, GoodsList good)
        {
            decimal temp;
            TotalPrice = TotalPrice - SoldList[selectedIndex].SoldPrice;
            if (newQuantum != 0)
            {
                SoldList[selectedIndex].quantumn = newQuantum;

                // good != null
                if (good != null)
                {
                    // 
                    decimal acquisitionCost;
                    if (good.AcquisitionCost == null)
                    {
                        acquisitionCost = (decimal)good.OnePrice * (100 - good.ProfitMargin) / 100;
                    }
                    else
                        acquisitionCost = (decimal)good.AcquisitionCost;
                    // ======================================================================= 5
                    if (good.Block5Price != null && SoldList[selectedIndex].quantumn > good.Block5Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block5Price / good.Block5Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                        temp = SoldList[selectedIndex].SoldPrice % 1000;
                        if (temp > 0 && temp <= 500)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 500 - temp;
                        else if (temp > 500 && temp < 1000)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 1000 - temp;

                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    else if (good.Block5Price != null && SoldList[selectedIndex].quantumn == good.Block5Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block5Price / good.Block5Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)good.Block5Price;
                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    // ======================================================================= 4
                    else if (good.Block4Price != null && SoldList[selectedIndex].quantumn > good.Block4Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block4Price / good.Block4Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                        temp = SoldList[selectedIndex].SoldPrice % 1000;
                        if (temp > 0 && temp <= 500)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 500 - temp;
                        else if (temp > 500 && temp < 1000)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 1000 - temp;

                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    else if (good.Block4Price != null && SoldList[selectedIndex].quantumn == good.Block4Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block4Price / good.Block4Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)good.Block4Price;
                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    // ======================================================================= 3
                    else if (good.Block3Price != null && SoldList[selectedIndex].quantumn > good.Block3Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block3Price / good.Block3Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                        temp = SoldList[selectedIndex].SoldPrice % 1000;
                        if (temp > 0 && temp <= 500)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 500 - temp;
                        else if (temp > 500 && temp < 1000)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 1000 - temp;

                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    else if (good.Block3Price != null && SoldList[selectedIndex].quantumn == good.Block3Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block3Price / good.Block3Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)good.Block3Price;
                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    // ======================================================================= 2
                    else if (good.Block2Price != null && SoldList[selectedIndex].quantumn > good.Block2Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block2Price / good.Block2Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                        temp = SoldList[selectedIndex].SoldPrice % 1000;
                        if (temp > 0 && temp <= 500)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 500 - temp;
                        else if (temp > 500 && temp < 1000)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 1000 - temp;

                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    else if (good.Block2Price != null && SoldList[selectedIndex].quantumn == good.Block2Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block2Price / good.Block2Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)good.Block2Price;
                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    // ======================================================================= 1
                    else if (good.Block1Price != null && SoldList[selectedIndex].quantumn > good.Block1Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block1Price / good.Block1Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                        temp = SoldList[selectedIndex].SoldPrice % 1000;
                        if (temp > 0 && temp <= 500)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 500 - temp;
                        else if (temp > 500 && temp < 1000)
                            SoldList[selectedIndex].SoldPrice = SoldList[selectedIndex].SoldPrice + 1000 - temp;

                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    else if (good.Block1Price != null && SoldList[selectedIndex].quantumn == good.Block1Number)
                    {
                        SoldList[selectedIndex].PricePerUnit = (decimal)(good.Block1Price / good.Block1Number);
                        SoldList[selectedIndex].SoldPrice = (decimal)good.Block1Price;
                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                    // ======================================================================= 0
                    else
                    {
                        SoldList[selectedIndex].PricePerUnit = good.OnePrice;
                        SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                        SoldList[selectedIndex].profit = SoldList[selectedIndex].SoldPrice - SoldList[selectedIndex].quantumn * acquisitionCost;
                    }
                }
                // else
                else
                {
                    SoldList[selectedIndex].SoldPrice = (decimal)(SoldList[selectedIndex].PricePerUnit * SoldList[selectedIndex].quantumn);
                    SoldList[selectedIndex].profit =(decimal) SoldList[selectedIndex].SoldPrice/10;
                }

                TotalPrice = TotalPrice + SoldList[selectedIndex].SoldPrice;
            }
            else
            {
                SoldList.RemoveAt(selectedIndex);
                int position = selectedIndex;
                while (position <= SoldList.Count - 1)
                { 
                    SoldList[position].number --;
                    position ++;
                }
            }
        }

        void AddDatabase()
        {
    
        }

        public void AddMoney(decimal value)
        {
            SoldList.Add(new SoldVector((SoldList.Count + 1), "ADDMONEYID", "------" , 1, value,(decimal)value*10/100));
            TotalPrice = TotalPrice + value;
            count = count + 1;
        }

        public void AddMoneyHaveName(decimal value, String name)
        {
            bool dontFound ;
            if (SoldList.Count == 0)
            {
                SoldList.Add(new SoldVector((SoldList.Count + 1), name.Substring(4), name, 1, value,(decimal) value*10/100));
                TotalPrice = TotalPrice + value;
                count = count + 1;
            }
            else
            {
                // travel SoldList, set flag = true and reset TotalPrice = 0.
                dontFound = true;
                TotalPrice = 0;
                foreach (SoldVector m in SoldList)
                {
                    if (m.goodName == name)
                    {
                        dontFound = false;
                        m.quantumn = m.quantumn + 1;
                        m.SoldPrice = m.SoldPrice + value;
                        m.PricePerUnit = (decimal)(m.SoldPrice / m.quantumn);
                        TotalPrice = TotalPrice + m.SoldPrice;
                    }
                    else
                    {
                        TotalPrice = TotalPrice + m.SoldPrice;
                    }
                }

                if (dontFound)
                {
                    SoldList.Add(new SoldVector((SoldList.Count + 1), name.Substring(4), name, 1, value, (decimal)value * 10 / 100));
                    TotalPrice = TotalPrice + value;
                    count = count + 1;
                }
            }  

            
        }
    }
}
