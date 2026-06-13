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
using DatabaseAdmin;
using System.Data;
using System.Globalization;
using System.IO;

namespace CashierSoft
{
    /// <summary>
    /// Interaction logic for PrintPriceTag.xaml
    /// </summary>
    public partial class PrintPriceTag : Window
    {
        List<GoodsList> goodList = new List<GoodsList>();
        List<GoodsList> searchList;

        public PrintPriceTag()
        {
            InitializeComponent();
            StoreDataDataContext db = new StoreDataDataContext();
            goodList = (from s in db.GoodsLists select s).ToList();
            GoodList_DataGrid.ItemsSource = goodList;
        }

        private void KeyWord_TextChange(object sender, TextChangedEventArgs e)
        {
            String keyWord = KeyWord_TextBox.Text.Trim();
            if (keyWord != "")
            {
                searchList = Admin.Search(keyWord);
                if (searchList.Count != 0)
                {
                    GoodList_DataGrid.ItemsSource = searchList;
                    GoodList_DataGrid.Items.Refresh();
                }
                else
                {
                    GoodList_DataGrid.ItemsSource = null;
                    GoodList_DataGrid.Items.Refresh();
                }
            }
            else
            {
                GoodList_DataGrid.ItemsSource = goodList;
                GoodList_DataGrid.Items.Refresh();
            }
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            if (GoodList_DataGrid.Items.Count != 0)
            {
                var v = GoodList_DataGrid.Items.GetItemAt(0);
                GoodsList mGood = (GoodsList)v;
                String percent = "";

                if (mGood.Block1Price != null)
                {
                    PrintPriceTagType5Info(mGood.GoodName, (double)mGood.OnePrice, (double)(mGood.Block1Price / mGood.Block1Number), 1, (int)mGood.Block1Number);
                }
                else if (mGood.PackPrice != null)
                {
                    percent = (((double)mGood.PackPrice - (double)mGood.OnePrice) * 100 / (double)mGood.PackPrice).ToString("N2") + "%";
                    PrintPriceTagType4Info(mGood.GoodName, (double)mGood.OnePrice, (double)mGood.PackPrice, percent);
                }
                else
                {
                    PrintPriceTagType2Info(mGood.GoodName, (double)mGood.OnePrice);
                }
            }            
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            KeyWord_TextBox.Text = "";
            FocusManager.SetFocusedElement(GridMain, KeyWord_TextBox);
        }

        private void Grid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            { 
                case Key.Enter:
                    if (GoodList_DataGrid.Items.Count != 0)
                    {
                        var v = GoodList_DataGrid.Items.GetItemAt(0);
                        GoodsList mGood = (GoodsList)v;
                        String percent = "";

                        if (mGood.Block1Price != null)
                        {
                            PrintPriceTagType5Info(mGood.GoodName, (double)mGood.OnePrice, (double)(mGood.Block1Price / mGood.Block1Number), 1, (int)mGood.Block1Number);
                        }
                        else if (mGood.PackPrice != null)
                        {
                            percent = (((double)mGood.PackPrice - (double)mGood.OnePrice) * 100 / (double)mGood.PackPrice).ToString("N2") + "%";
                            PrintPriceTagType4Info(mGood.GoodName, (double)mGood.OnePrice, (double)mGood.PackPrice, percent);
                        }
                        else
                        {
                            PrintPriceTagType2Info(mGood.GoodName, (double)mGood.OnePrice);
                        }
                    }   
                    FocusManager.SetFocusedElement(GridMain, KeyWord_TextBox);
                    KeyWord_TextBox.Text = "";
                    break;
                case Key.Decimal:                    
                    FocusManager.SetFocusedElement(GridMain, KeyWord_TextBox);
                    KeyWord_TextBox.Text = "";
                    break;
            }
        }

        void PrintPriceTagType2Info(String name, double oPrice)
        {

            double leftPadding;
            String price = oPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")); ;

            // Split name
            String name1 = "";
            String name2 = "";
            String name3 = "";
            List<String> splitList = new List<String>();
            splitList = Split(name);
            name1 = splitList[0];
            name2 = splitList[1];
            name3 = splitList[2];
            //KeyWord_TextBox.Text = name1;

            
            //image.Source = BitImg;

            
            // Label nameGood
            Label nameGood1 = new Label();
            nameGood1.Content = name1;
            Style lbelStyle1 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle1.BasedOn = this.TryFindResource("goodNameSty") as Style;
            nameGood1.Style = lbelStyle1;
            Label nameGood2 = new Label();
            nameGood2.Content = name2;
            nameGood2.Style = lbelStyle1;          
            Label nameGood3 = new Label();
            nameGood3.Content = name3;
            nameGood3.Style = lbelStyle1;
            
            // Label priceGood
            Label priceGood = new Label();
            Style lbelStyle2 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle2.BasedOn = this.TryFindResource("goodPriceSty") as Style;
            priceGood.Content = price;
            priceGood.Style = lbelStyle2;

            // canvas
            Canvas canvas = new Canvas();
            // 1 inch = 25,4 mm = 96 pixel
            // 80 mm = 80/25,4*96 pixel = 302 pixel
            canvas.Width = 302;
            //canvas.Children.Add(image); // canvas add image background
            FileStream stream = new FileStream("bground1.xaml", FileMode.Open);
            UIElement backGround;
            backGround = (UIElement)System.Windows.Markup.XamlReader.Load(stream);
            canvas.Children.Add(backGround);
            backGround.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect0 = new Rect(nameGood1.DesiredSize);
            leftPadding = 40 - measureRect0.Width / 2;
            Canvas.SetLeft(backGround, 0);
            Canvas.SetTop(backGround, 0);

            canvas.Children.Add(nameGood1); // canvas add nameGood1, and control position
            nameGood1.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect1 = new Rect(nameGood1.DesiredSize);
            leftPadding = 173.5 - measureRect1.Width / 2;
            Canvas.SetLeft(nameGood1, leftPadding);
            Canvas.SetTop(nameGood1, 0);

            canvas.Children.Add(nameGood2); // canvas add nameGood2, and control position
            nameGood2.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect2 = new Rect(nameGood2.DesiredSize);
            leftPadding = 173.5 - measureRect2.Width / 2;
            Canvas.SetLeft(nameGood2, leftPadding);
            Canvas.SetTop(nameGood2, 25);

            canvas.Children.Add(nameGood3); // canvas add nameGood3, and control position
            nameGood3.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect3 = new Rect(nameGood3.DesiredSize);
            leftPadding = 173.5 - measureRect3.Width / 2;
            Canvas.SetLeft(nameGood3, leftPadding);
            Canvas.SetTop(nameGood3, 50);

            // Control position of good's name, follows content of nameGood1, nameGood2, nameGood3.
            if (name1 != "" && name2 != "" && name3 == "")
            {
                Canvas.SetTop(nameGood1,13);
                Canvas.SetTop(nameGood2, 38);
            }
            else if (name1 != "" && name2 == "")
            {
                Canvas.SetTop(nameGood1, 25);
            }

            canvas.Children.Add(priceGood); // canvas add priceInfo
            priceGood.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect4 = new Rect(priceGood.DesiredSize);
            leftPadding = 142 - measureRect4.Width / 2;
            Canvas.SetLeft(priceGood, leftPadding);
            Canvas.SetTop(priceGood, 86);

            // printing
            PrintDialog printer = new PrintDialog();
            printer.PrintQueue = System.Printing.LocalPrintServer.GetDefaultPrintQueue();
            printer.PrintVisual(canvas, "A Page Title");
        }

        void PrintPriceTagType5Info(String name, double priceOne, double priceTwo, int countOne, int countTwo)
        {
            double leftPadding;

            // image background
            FileStream stream = new FileStream("bground3.xaml", FileMode.Open);
            UIElement backGround;
            backGround = (UIElement)System.Windows.Markup.XamlReader.Load(stream);

            // Split name
            String name1 = "";
            String name2 = "";
            String name3 = "";
            List<String> splitList = new List<String>();
            splitList = Split(name);
            name1 = splitList[0];
            name2 = splitList[1];
            name3 = splitList[2];
            // Label nameGood
            Label nameGood1 = new Label();
            nameGood1.Content = name1;
            Style lbelStyle1 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle1.BasedOn = this.TryFindResource("goodNameSty") as Style;
            nameGood1.Style = lbelStyle1;
            Label nameGood2 = new Label();
            nameGood2.Content = name2;
            nameGood2.Style = lbelStyle1;
            Label nameGood3 = new Label();
            nameGood3.Content = name3;
            nameGood3.Style = lbelStyle1;

            // convert price , count to String
            String price1 = priceOne.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
            String price2 = priceTwo.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
            String con1 = "Khi mua " + countOne.ToString() + " bịch";
            String con2 = "Khi mua " + countTwo.ToString() + " bịch trở lên";
                        
            // Label priceGood1
            Label priceGood1 = new Label();
            Style lbelStyle2 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle2.BasedOn = this.TryFindResource("goodPriceSty") as Style;
            priceGood1.Content = price1;
            priceGood1.Style = lbelStyle2;

            // Label priceGood2
            Label priceGood2 = new Label();
            priceGood2.Content = price2;
            priceGood2.Style = lbelStyle2;

            // Label condition1
            Label condition1 = new Label();
            Style lbelStyle3 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle3.BasedOn = this.TryFindResource("conditionSty") as Style;
            condition1.Content = con1;
            condition1.Style = lbelStyle3;

            // Label condition2
            Label condition2 = new Label();
            condition2.Content = con2;
            condition2.Style = lbelStyle3;

            // canvas
            Canvas canvas = new Canvas();
            canvas.Children.Add(backGround); // canvas add image background

            canvas.Children.Add(nameGood1); // canvas add nameGood1, and control position
            nameGood1.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect1 = new Rect(nameGood1.DesiredSize);
            leftPadding = 173.5 - measureRect1.Width / 2;
            Canvas.SetLeft(nameGood1, leftPadding);
            Canvas.SetTop(nameGood1, 0);

            canvas.Children.Add(nameGood2); // canvas add nameGood2, and control position
            nameGood2.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect2 = new Rect(nameGood2.DesiredSize);
            leftPadding = 173.5 - measureRect2.Width / 2;
            Canvas.SetLeft(nameGood2, leftPadding);
            Canvas.SetTop(nameGood2, 25);

            canvas.Children.Add(nameGood3); // canvas add nameGood3, and control position
            nameGood3.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect3 = new Rect(nameGood3.DesiredSize);
            leftPadding = 173.5 - measureRect3.Width / 2;
            Canvas.SetLeft(nameGood3, leftPadding);
            Canvas.SetTop(nameGood3, 50);

            // Control position of good's name, follows content of nameGood1, nameGood2, nameGood3.
            if (name1 != "" && name2 != "" && name3 == "")
            {
                Canvas.SetTop(nameGood1, 15);
                Canvas.SetTop(nameGood2, 40);
            }
            else if (name1 != "" && name2 == "")
            {
                Canvas.SetTop(nameGood1, 25);
            }

            canvas.Children.Add(priceGood1); // canvas add priceOne1 Info
            priceGood1.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect4 = new Rect(priceGood1.DesiredSize);
            leftPadding = 70.5 - measureRect4.Width / 2;
            Canvas.SetLeft(priceGood1, leftPadding);
            Canvas.SetTop(priceGood1, 93.5);

            canvas.Children.Add(priceGood2); // canvas add priceOne2 Info
            priceGood2.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect5 = new Rect(priceGood2.DesiredSize);
            leftPadding = 209.5 - measureRect5.Width / 2;
            Canvas.SetLeft(priceGood2, leftPadding);
            Canvas.SetTop(priceGood2, 93.5);

            canvas.Children.Add(condition1); // canvas add condition1 Info
            condition1.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect6 = new Rect(condition1.DesiredSize);
            leftPadding = 70.5 - measureRect6.Width / 2;
            Canvas.SetLeft(condition1, leftPadding);
            Canvas.SetTop(condition1, 81);

            canvas.Children.Add(condition2); // canvas add condition2 Info
            condition2.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect7 = new Rect(condition2.DesiredSize);
            leftPadding = 209.5 - measureRect7.Width / 2;
            Canvas.SetLeft(condition2, leftPadding);
            Canvas.SetTop(condition2, 81);

            // printing
            PrintDialog printer = new PrintDialog();
            printer.PrintQueue = System.Printing.LocalPrintServer.GetDefaultPrintQueue();
            printer.PrintVisual(canvas, "A Page Title");
        }

        void PrintPriceTagType4Info(String name, double oPrice, double pPrice, String percent)
        {
            double leftPadding;
            String price = oPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));;
            String packPrice = pPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")); ;

            // Split name
            String name1 = "";
            String name2 = "";
            String name3 = "";
            List<String> splitList = new List<String>();
            splitList = Split(name);
            name1 = splitList[0];
            name2 = splitList[1];
            name3 = splitList[2];
            //KeyWord_TextBox.Text = name1;

            // image background
            FileStream stream = new FileStream("bground2ver2.xaml", FileMode.Open);
            UIElement backGround;
            backGround = (UIElement)System.Windows.Markup.XamlReader.Load(stream);
            


            // Label nameGood
            Label nameGood1 = new Label();
            nameGood1.Content = name1;
            Style lbelStyle1 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle1.BasedOn = this.TryFindResource("goodNameSty") as Style;
            nameGood1.Style = lbelStyle1;
            Label nameGood2 = new Label();
            nameGood2.Content = name2;
            nameGood2.Style = lbelStyle1;
            Label nameGood3 = new Label();
            nameGood3.Content = name3;
            nameGood3.Style = lbelStyle1;

            // Label priceGood
            Label priceGood = new Label();
            Style lbelStyle2 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle2.BasedOn = this.TryFindResource("goodPriceSty") as Style;
            priceGood.Content = price;
            priceGood.Style = lbelStyle2;

            // Label packPrice
            Label packPrcLabel = new Label();
            packPrcLabel.Content = packPrice;
            packPrcLabel.Style = lbelStyle2;

            // Label pcrLabel
            Label pcrLabel = new Label();
            Style lbelStyle3 = new Style(typeof(System.Windows.Controls.Label));
            lbelStyle3.BasedOn = this.TryFindResource("percentSty") as Style;
            pcrLabel.Content = percent;
            pcrLabel.Style = lbelStyle3;

            // canvas
            Canvas canvas = new Canvas();
            canvas.Children.Add(backGround); // canvas add image background
            Canvas.SetTop(backGround, 2);

            canvas.Children.Add(nameGood1); // canvas add nameGood1, and control position
            nameGood1.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect1 = new Rect(nameGood1.DesiredSize);
            leftPadding = 173.5 - measureRect1.Width / 2;
            Canvas.SetLeft(nameGood1, leftPadding);
            Canvas.SetTop(nameGood1, 0);

            canvas.Children.Add(nameGood2); // canvas add nameGood2, and control position
            nameGood2.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect2 = new Rect(nameGood2.DesiredSize);
            leftPadding = 173.5 - measureRect2.Width / 2;
            Canvas.SetLeft(nameGood2, leftPadding);
            Canvas.SetTop(nameGood2, 25);

            canvas.Children.Add(nameGood3); // canvas add nameGood3, and control position
            nameGood3.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect3 = new Rect(nameGood3.DesiredSize);
            leftPadding = 173.5 - measureRect3.Width / 2;
            Canvas.SetLeft(nameGood3, leftPadding);
            Canvas.SetTop(nameGood3, 50);

            // Control position of good's name, follows content of nameGood1, nameGood2, nameGood3.
            if (name1 != "" && name2 != "" && name3 == "")
            {
                Canvas.SetTop(nameGood1, 15);
                Canvas.SetTop(nameGood2, 40);
            }
            else if (name1 != "" && name2 == "")
            {
                Canvas.SetTop(nameGood1, 25);
            }

            canvas.Children.Add(priceGood); // canvas add priceInfo
            priceGood.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect4 = new Rect(priceGood.DesiredSize);
            leftPadding = 220 - measureRect4.Width / 2;
            Canvas.SetLeft(priceGood, leftPadding);
            Canvas.SetTop(priceGood, 88);

            canvas.Children.Add(packPrcLabel); // canvas add packPrcLabel
            packPrcLabel.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect5 = new Rect(packPrcLabel.DesiredSize);
            leftPadding = 55 - measureRect5.Width / 2;
            Canvas.SetLeft(packPrcLabel, leftPadding);
            Canvas.SetTop(packPrcLabel, 88);

            canvas.Children.Add(pcrLabel); // canvas add pcrLabel
            pcrLabel.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect6 = new Rect(pcrLabel.DesiredSize);
            leftPadding = 138 - measureRect6.Width / 2;
            Canvas.SetLeft(pcrLabel, leftPadding);
            Canvas.SetTop(pcrLabel, 105);

            // printing
            PrintDialog printer = new PrintDialog();
            printer.PrintQueue = System.Printing.LocalPrintServer.GetDefaultPrintQueue();
            printer.PrintVisual(canvas, "A Page Title");
        }

        String SplitBaseFunc(String orgStr)
        {
            if (orgStr == "")
            {
                return "";
            }
            String result = "";
            String tempUpped = orgStr.ToUpper();
            int pos = tempUpped.IndexOf(" ");
            if (pos < 0 && tempUpped.Length <= 15)
            {
                return tempUpped;
            }
            else if (pos < 0)
            {
                return "";
            }
            int count = pos;
            int assumLength;
            if (count > 15)
            {
                return result;
            }
            else if ( count > 0 )
            {
                result = tempUpped.Substring(0, count);
                tempUpped = tempUpped.Substring(count + 1);
                if(count == 15)
                    return result;
            }
            assumLength = count;
            while (assumLength < 15 && tempUpped.Length != 0)
            {
                pos = tempUpped.IndexOf(" ");
                if (pos != -1) // found: meaning.. still have as least 2 word.
                {
                    count = pos;
                    assumLength = result.Length + 1 + count;
                    if (assumLength <= 15)
                    {
                        result = result + " " + tempUpped.Substring(0, count);
                        tempUpped = tempUpped.Substring(pos + 1);
                    }
                }
                else // not found: meaning.. just have one word.
                {
                    assumLength = result.Length + 1 + tempUpped.Length;
                    if (assumLength <= 15)
                    {
                        result = result + " " + tempUpped;
                        break;
                    }
                }
            }
            return result;
        }

        List<String> Split(String orgStr)
        {
            List<String> result = new List<String>();
            String str1 = "";
            String str2 = "";
            String str3 = "";
            orgStr = orgStr.ToUpper();
            if (orgStr.Length == 0)
            {
                result.Add(str1);
                result.Add(str2);
                result.Add(str3);
            }
            else
            {
                str1 = SplitBaseFunc(orgStr);
                if (str1 == "")
                {
                    str1 = orgStr.Substring(0, 15);
                    orgStr = "-" + orgStr.Substring(15);
                }
                else
                { 
                    if (str1.Length < orgStr.Length)
                    {
                        orgStr = orgStr.Substring(str1.Length + 1);
                    }
                    else if (orgStr.Length == str1.Length)
                    {
                        orgStr = "";
                    }
                    //else
                   // {
                    //    orgStr = orgStr.Substring(str1.Length - 1);
                    //}                   
                }
                if (orgStr != "")
                {
                    str2 = SplitBaseFunc(orgStr);
                    if (str2 == "")
                    {
                        str2 = orgStr.Substring(0, 15);
                        orgStr = "-" + orgStr.Substring(15);
                    }
                    else
                    {
                        if (orgStr.Length == str2.Length)
                        {
                            orgStr = "";
                        }
                        else if (orgStr.Length > str2.Length)
                        {
                            if (orgStr.Length < 15)
                            {
                                orgStr = "";
                            }
                            else
                            {
                                orgStr = orgStr.Substring(str2.Length + 1);
                            }

                        }
                    }
                    if (orgStr != "")
                    {
                        str3 = SplitBaseFunc(orgStr);
                    }                    
                }
                
                result.Add(str1);
                result.Add(str2);
                result.Add(str3);
            }
            return result;
        }

        List<String> Split2(String orgStr)
        {
            List<String> result = new List<String>();
            String str1 = "";
            String str2 = "";
            String str3 = "";
            orgStr = orgStr.ToUpper();
            str1 = SplitBaseFunc(orgStr);
            result.Add(str1);
            result.Add(str2);
            result.Add(str3);
            return result;
        }

        private void AMTB_KD(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Multiply)
            {
                e.Handled = true;
            }
        }

        private void AMTB_PKD(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Decimal)
            {
                if (KeyWord_TextBox.Text == "")
                    e.Handled = true;
            }
            
            
        }
    }


}
