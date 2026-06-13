using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Globalization;
using DatabaseAdmin;

namespace CashierSoft
{
    /// <summary>
    /// Interaction logic for AnalyzeStatistically.xaml
    /// </summary>
    public partial class AnalyzeStatistically : Window
    {
        public AnalyzeStatistically()
        {
            InitializeComponent();
            DrawPieChart(Admin.GetProfit(DateTime.Today), Admin.GetRevenue(DateTime.Today));
            DrawColumnChart();
        }

        void DrawPieChart(decimal profit, decimal revenue)
        {
            if (revenue != 0 && profit != 0)
            {
                double thetaOnDeg = (double)(360 / revenue * profit);

                double theta = (thetaOnDeg / 360) * Math.PI;
                double sint2 = Math.Sin(theta);
                double cost2 = Math.Cos(theta);
                double newCentreX = ProfitPiece.CentreX + 20 * sint2;
                double newCentreY = ProfitPiece.CentreY - 20 * cost2;

                ProfitPiece.CentreX = newCentreX;
                ProfitPiece.CentreY = newCentreY;
                ProfitPiece.WedgeAngle = thetaOnDeg;
                double betaOnDeg = 360 - thetaOnDeg;
                FundsPiece.RotationAngle = thetaOnDeg;
                FundsPiece.WedgeAngle = betaOnDeg;

                //Before7HourLabel.Content = "daf";
                //Thickness margin = Before7HourLabel.Margin;
                //margin.Bottom = margin.Bottom  + 20;
                //margin.Top = margin.Top - 20;
                //Before7HourLabel.Margin = margin;
                //Before7HourValue.Text = "200.000vnd";
                //Thickness margin = Before7HourValue.Margin;
                //margin.Bottom = 200;
                //Before7HourValue.Margin = margin;

                RevenueLabel.Content = revenue.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                ProfitLabel.Content = profit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));

                double percent = (double)(profit * 100 / revenue);
                PercentLabel.Content = percent.ToString("F") + "%";
            }
            else
            {
                ProfitPiece.Visibility = Visibility.Hidden;
                FundsPiece.Visibility = Visibility.Hidden;
                RevenueLabel.Content = "0 đ";
                ProfitLabel.Content = "0 đ";
                PercentLabel.Content = "0 %";
            }
            
        }

        void DrawColumnChart()
        {
            decimal max;
            decimal before7HourReveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0), 
                                                                      new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 7, 0, 0));
            max = before7HourReveneu;
            decimal from7To8Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 7, 0, 0), 
                                                                   new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 8, 0, 0));
            if (from7To8Reveneu > max)
                max = from7To8Reveneu;
            decimal from8To9Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 8, 0, 0),
                                                                   new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 9, 0, 0));
            if (from8To9Reveneu > max)
                max = from8To9Reveneu;
            decimal from9To10Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 9, 0, 0),
                                                                    new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 10, 0, 0));
            if (from9To10Reveneu > max)
                max = from9To10Reveneu;
            decimal from10To11Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 10, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 11, 0, 0));
            if (from10To11Reveneu > max)
                max = from10To11Reveneu;
            decimal from11To12Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 11, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 12, 0, 0));
            if (from11To12Reveneu > max)
                max = from11To12Reveneu;
            decimal from12To13Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 12, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 13, 0, 0));
            if (from12To13Reveneu > max)
                max = from12To13Reveneu;
            decimal from13To14Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 13, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 14, 0, 0));
            if (from13To14Reveneu > max)
                max = from13To14Reveneu;
            decimal from14To15Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 14, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 15, 0, 0));
            if (from14To15Reveneu > max)
                max = from14To15Reveneu;
            decimal from15To16Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 15, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 16, 0, 0));
            if (from15To16Reveneu > max)
                max = from15To16Reveneu;
            decimal from16To17Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 16, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 17, 0, 0));
            if (from16To17Reveneu > max)
                max = from16To17Reveneu;
            decimal from17To18Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 17, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 18, 0, 0));
            if (from17To18Reveneu > max)
                max = from17To18Reveneu;
            decimal from18To19Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 18, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 19, 0, 0));
            if (from18To19Reveneu > max)
                max = from18To19Reveneu;
            decimal from19To20Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 19, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 20, 0, 0));
            if (from19To20Reveneu > max)
                max = from19To20Reveneu;
            decimal from20To21Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 20, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 21, 0, 0));
            if (from20To21Reveneu > max)
                max = from20To21Reveneu;
            decimal from21To22Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 21, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 22, 0, 0));
            if (from21To22Reveneu > max)
                max = from21To22Reveneu;
            decimal from22To24Reveneu = Admin.GetRevenueIntervalTime(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 22, 0, 0),
                                                                     new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59,59));
            if (from22To24Reveneu > max)
                max = from22To24Reveneu;

            if(max != 0)
            {
                double hight = (double)(230 * (before7HourReveneu / max));
                Before7Hour._Height = hight;
                Before7HourValue.Content = before7HourReveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 7
                hight = (double)(230 * (from7To8Reveneu / max));
                _7Hour._Height = hight;
                _7HourValue.Content = from7To8Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 8
                hight = (double)(230 * (from8To9Reveneu / max));
                _8Hour._Height = hight;
                _8HourValue.Content = from8To9Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 9
                hight = (double)(230 * (from9To10Reveneu / max));
                _9Hour._Height = hight;
                _9HourValue.Content = from9To10Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 10
                hight = (double)(230 * (from10To11Reveneu / max));
                _10Hour._Height = hight;
                _10HourValue.Content = from10To11Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 11
                hight = (double)(230 * (from11To12Reveneu / max));
                _11Hour._Height = hight;
                _11HourValue.Content = from11To12Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 12
                hight = (double)(230 * (from12To13Reveneu / max));
                _12Hour._Height = hight;
                _12HourValue.Content = from12To13Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 13 
                hight = (double)(230 * (from13To14Reveneu / max));
                _13Hour._Height = hight;
                _13HourValue.Content = from13To14Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 14
                hight = (double)(230 * (from14To15Reveneu / max));
                _14Hour._Height = hight;
                _14HourValue.Content = from14To15Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 15
                hight = (double)(230 * (from15To16Reveneu / max));
                _15Hour._Height = hight;
                _15HourValue.Content = from15To16Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 16
                hight = (double)(230 * (from16To17Reveneu / max));
                _16Hour._Height = hight;
                _16HourValue.Content = from16To17Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 17
                hight = (double)(230 * (from17To18Reveneu / max));
                _17Hour._Height = hight;
                _17HourValue.Content = from17To18Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 18
                hight = (double)(230 * (from18To19Reveneu / max));
                _18Hour._Height = hight;
                _18HourValue.Content = from18To19Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 19
                hight = (double)(230 * (from19To20Reveneu / max));
                _19Hour._Height = hight;
                _19HourValue.Content = from19To20Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 20
                hight = (double)(230 * (from20To21Reveneu / max));
                _20Hour._Height = hight;
                _20HourValue.Content = from20To21Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 21
                hight = (double)(230 * (from21To22Reveneu / max));
                _21Hour._Height = hight;
                _21HourValue.Content = from21To22Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 22
                hight = (double)(230 * (from22To24Reveneu / max));
                _22Hour._Height = hight;
                _22HourValue.Content = from22To24Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
            }
            else
            {
                Before7Hour._Height = 0;
                Before7HourValue.Content = before7HourReveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 7
                _7Hour._Height = 0;
                _7HourValue.Content = from7To8Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 8
                _8Hour._Height = 0;
                _8HourValue.Content = from8To9Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 9
                _9Hour._Height = 0;
                _9HourValue.Content = from9To10Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 10
                _10Hour._Height = 0;
                _10HourValue.Content = from10To11Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 11
                _11Hour._Height = 0;
                _11HourValue.Content = from11To12Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 12
                _12Hour._Height = 0;
                _12HourValue.Content = from12To13Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 13
                _13Hour._Height = 0;
                _13HourValue.Content = from13To14Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 140
                _14Hour._Height = 0;
                _14HourValue.Content = from14To15Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 150
                _15Hour._Height = 0;
                _15HourValue.Content = from15To16Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 160
                _16Hour._Height = 0;
                _16HourValue.Content = from16To17Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 170
                _17Hour._Height = 0;
                _17HourValue.Content = from17To18Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 180
                _18Hour._Height = 0;
                _18HourValue.Content = from18To19Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 190
                _19Hour._Height = 0;
                _19HourValue.Content = from19To20Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 200
                _20Hour._Height = 0;
                _20HourValue.Content = from20To21Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 210
                _21Hour._Height = 0;
                _21HourValue.Content = from21To22Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                // 220
                _22Hour._Height = 0;
                _22HourValue.Content = from22To24Reveneu.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
            }
            
        }
    }
}
