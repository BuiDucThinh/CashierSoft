using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseAdmin
{
    public static class Admin
    {
        #region
        // GoodList Table
        public static GoodsList GetGood(string goodId)
        {
            GoodsList retu_Good;
            using (StoreDataDataContext con = new StoreDataDataContext())
            {
               /* retu_Good = (from s in con.GoodsLists 
                            where s.GoodID == GoodID 
                            select s).SingleOrDefault();
               */

                retu_Good = con.GoodsLists.FirstOrDefault(x => x.GoodID == goodId);
            }
            return retu_Good;
        }

        public static void AddGood(GoodsList _good)
        {
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                db.GoodsLists.InsertOnSubmit(_good);
                db.SubmitChanges();
            }
        }

        public static List<GoodsList> Search(String keyword)
        {
            //GoodsList retu_Good;
            List<GoodsList> retu_GL = new List<GoodsList>();
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                //retu_Good = db.GoodsLists.(x => x.GoodID == keyword || x.GoodName.Contains(keyword));   
                retu_GL = (from x in db.GoodsLists where (x.GoodID == keyword || x.GoodName.Contains(keyword)) select x).ToList();
            }
            //retu_GL.Add(retu_Good);
            return retu_GL;
        }

        public static List<SoldList> SearchSoldList(String keyword)
        {
            List<SoldList> retu_SL = new List<SoldList>();
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                retu_SL = (from x in db.SoldLists where (x.GoodID == keyword) select x).ToList();
            }
            return retu_SL;
        }

        public static List<SoldList> SearchSoldListByDate(DateTime date) 
        {
            List<SoldList> retu_SL = new List<SoldList>();
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                retu_SL = (from x in db.SoldLists where (DateTime.Compare(x.DateTime.Date, date.Date) == 0) select x).ToList();
            }
            return retu_SL;
        }

        public static void Update(UpdateInfo updateInfo)
        {
            GoodsList updateGood;
            decimal dec_newValue;
            int int_newValue;

            using (StoreDataDataContext con = new StoreDataDataContext())
            {               
                updateGood = con.GoodsLists.FirstOrDefault(x => x.GoodID == updateInfo.iD);
                switch (updateInfo.type)
                {
                    case "Tên Hàng":
                        updateGood.GoodName = updateInfo.newValue;
                        break;
                    case "Giá Bán":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        updateGood.OnePrice = dec_newValue;
                        break;
                    case "Giá Nhập":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.AcquisitionCost = null;
                        else
                            updateGood.AcquisitionCost = dec_newValue;
                        break;
                    case "TSLN %":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        updateGood.ProfitMargin = dec_newValue;
                        break;
                    case "Giá Bao Bì":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.PackPrice = null;
                        else
                            updateGood.PackPrice = dec_newValue;
                        break;
                    case "SL N 1":
                        Int32.TryParse(updateInfo.newValue, out int_newValue);
                        if (int_newValue == 0)
                            updateGood.Block1Number = null;
                        else
                            updateGood.Block1Number = int_newValue;
                        break;
                    case "Giá 1":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.Block1Price = null;
                        else
                            updateGood.Block1Price = dec_newValue;
                        break;
                    case "SL N 2":
                        Int32.TryParse(updateInfo.newValue, out int_newValue);
                        if (int_newValue == 0)
                            updateGood.Block2Number = null;
                        else
                            updateGood.Block2Number = int_newValue;
                        break;
                    case "Giá 2":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.Block2Price = null;
                        else
                            updateGood.Block2Price = dec_newValue;
                        break;
                    case "SL N 3":
                        Int32.TryParse(updateInfo.newValue, out int_newValue);
                        if (int_newValue == 0)
                            updateGood.Block3Number = null;
                        else
                            updateGood.Block3Number = int_newValue;
                        break;
                    case "Giá 3":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.Block3Price = null;
                        else
                            updateGood.Block3Price = dec_newValue;
                        break;
                    case "SL N 4":
                        Int32.TryParse(updateInfo.newValue, out int_newValue);
                        if (int_newValue == 0)
                            updateGood.Block4Number = null;
                        else
                            updateGood.Block4Number = int_newValue;
                        break;
                    case "Giá 4":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.Block4Price = null;
                        else
                            updateGood.Block4Price = dec_newValue;
                        break;
                    case "SL N 5":
                        Int32.TryParse(updateInfo.newValue, out int_newValue);
                        if (int_newValue == 0)
                            updateGood.Block5Number = null;
                        else
                            updateGood.Block5Number = int_newValue;
                        break;
                    case "Giá 5":
                        Decimal.TryParse(updateInfo.newValue, out dec_newValue);
                        if (dec_newValue == 0)
                            updateGood.Block5Price = null;
                        else
                            updateGood.Block5Price = dec_newValue;
                        break;
                }
                con.SubmitChanges();
            }                        
        }

        // SoldList Table
        public static void AddSold(SoldList _sold)
        {
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                db.SoldLists.InsertOnSubmit(_sold);
                db.SubmitChanges();
            }
        }

        // get Profit value
        public static decimal GetProfit(DateTime today)
        { 
            List<SoldList> list = new List<SoldList>();
            decimal i = 0;
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                list = (from x in db.SoldLists where (DateTime.Compare(x.DateTime.Date, today.Date) == 0) select x).ToList();
            }
            if (list != null)
            {
                foreach (SoldList m in list)
                {
                    i = (decimal) i + m.Profit;
                }
            }
            return i;
        }

        // get Revenue value
        public static decimal GetRevenue(DateTime today)
        {
            List<SoldList> list = new List<SoldList>();
            decimal i = 0;
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                list = (from x in db.SoldLists where (DateTime.Compare(x.DateTime.Date, today.Date) == 0) select x).ToList();
            }
            if (list != null)
            {
                foreach (SoldList m in list)
                {
                    i = (decimal)i + m.Price;
                }
            }
            return i;
        }

        // get Revenue before time
        public static decimal GetRevenueBeforeTime(DateTime time)
        {
            List<SoldList> list = new List<SoldList>();
            decimal i = 0;
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                list = (from x in db.SoldLists where (DateTime.Compare(x.DateTime, time) < 0 && DateTime.Compare(x.DateTime.Date,time.Date) == 0) select x).ToList();
            }
            if (list != null)
            {
                foreach (SoldList m in list)
                {
                    i = (decimal)i + m.Price;
                }
            }
            return i;
        }

        // get Revenue inside time interval
        public static decimal GetRevenueIntervalTime(DateTime time1, DateTime time2)
        {
            List<SoldList> list = new List<SoldList>();
            decimal i = 0;
            using (StoreDataDataContext db = new StoreDataDataContext())
            {
                list = (from x in db.SoldLists where ((DateTime.Compare(x.DateTime, time1) >= 0) && (DateTime.Compare(x.DateTime, time2) < 0)) select x).ToList();
            }
            if (list != null)
            {
                foreach (SoldList m in list)
                {
                    i = (decimal)i + m.Price;
                }
            }
            return i;
        }
        #endregion
    }
}
