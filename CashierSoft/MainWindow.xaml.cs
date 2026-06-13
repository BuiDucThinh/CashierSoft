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
using System.Windows.Navigation;
using System.Windows.Shapes;
using DatabaseAdmin;
using System.Globalization;
using System.Printing;
using System.Windows.Threading;
using System.Media;
using System.Configuration;
using System.Xml;
using System.IO;

namespace CashierSoft
{
    public partial class MainWindow : Window
    {
        SoldList_Model sL_Model = new SoldList_Model();
        decimal addMoney = 0;
        String ModeOperation;
        bool Processing = false;
        System.Windows.Threading.DispatcherTimer dpcTimer = new System.Windows.Threading.DispatcherTimer();
        String addMoneyName = "------";
        private MediaPlayer mediaPlayer = new MediaPlayer();
        int billNumber;

        public MainWindow()
        {
            InitializeComponent();
            ModeOperation = "ScanMachine";
            dpcTimer.Tick += new EventHandler(dpcTimerTimer_Tick);
            dpcTimer.Interval = new TimeSpan(0, 0, 0,0,350);

            // get and set app's variable config - set billNumber value
            String toDay = DateTime.Today.Date.ToString("ddMMyy");
            String dayInConfigFile = ConfigurationManager.AppSettings.Get("date");
            Configuration oConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (toDay != dayInConfigFile)
            {
                SaveConfigFileRelease("date", toDay);
                SaveConfigFileRelease("billNumber", "1");

                billNumber = 1;
            }
            else 
            {
                billNumber = Int32.Parse(ConfigurationManager.AppSettings.Get("billNumber"));
                //LastPrice.Text = "giong";
            }

        }

        private void dpcTimerTimer_Tick(object sender, EventArgs e)
        {
            dpcTimer.Stop();
            Processing = true;
            String barcodeText = BarCode.Text;
            LastPrice.Foreground = new SolidColorBrush(Colors.Red);
            if (barcodeText == "")
                return;
            GoodsList good = Admin.GetGood(barcodeText);
            if (good == null)
            {
                Uri u = new Uri("hclmvlnt.mp3", UriKind.Relative);
                mediaPlayer.Open(u);
                mediaPlayer.Play();

                addMoneyName = "Mã " + barcodeText;
                BarCode.SelectAll();
                if (MessageBox.Show("Hàng chưa lưu mã. Vui lòng nhập tay.", "Thống báo", MessageBoxButton.OK) == MessageBoxResult.OK)
                {
                    SoldList_DataGrid.UnselectAll();
                    FocusManager.SetFocusedElement(GridMain, AddMoney_TextBox);
                    F1Mode_Label.Content = "Quét Máy";
                    ModeOperation = "HandPress";

                    var uri1 = new Uri("pack://application:,,,/Images/handandkey.png");
                    var bitmap1 = new BitmapImage(uri1);
                    ModeOperation_Image.Source = bitmap1;
                }
            }
            else
            {
                BarCode.SelectAll();
                sL_Model.ScanEventEffect(good);
                LastPrice.Text = sL_Model.TotalPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                SoldList_DataGrid.ItemsSource = sL_Model.SoldList;
                SoldList_DataGrid.Items.Refresh();

                // Scroll to the end
                if (SoldList_DataGrid.Items.Count > 0)
                {
                    var border = VisualTreeHelper.GetChild(SoldList_DataGrid, 0) as Decorator;
                    if (border != null)
                    {
                        var scroll = border.Child as ScrollViewer;
                        if (scroll != null) scroll.ScrollToEnd();
                    }
                }
                //
            }
            Processing = false;
        }

        private void BarCode_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            if (dpcTimer.IsEnabled == false)
                dpcTimer.Start();
        }

        private void Grid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            { 
                case Key.Down:
                    e.Handled = true;
                    if (sL_Model.count != 0)
                    {
                        if (FocusManager.GetFocusedElement(GridMain) != SoldList_DataGrid)
                        {
                            FocusManager.SetFocusedElement(GridMain, SoldList_DataGrid);
                            SoldList_DataGrid.SelectionMode = DataGridSelectionMode.Single;
                            SoldList_DataGrid.SelectedIndex = sL_Model.count + 1;
                        }
                        else if (SoldList_DataGrid.SelectedIndex != sL_Model.count - 1)
                        { 
                            SoldList_DataGrid.SelectedIndex = SoldList_DataGrid.SelectedIndex +1;
                        }
                    }
                    break;
                case Key.Up:
                    e.Handled = true;
                    if (sL_Model.count != 0)
                    {
                        if (FocusManager.GetFocusedElement(GridMain) != SoldList_DataGrid)
                        {
                            FocusManager.SetFocusedElement(GridMain, SoldList_DataGrid);
                            SoldList_DataGrid.SelectionMode = DataGridSelectionMode.Single;
                            SoldList_DataGrid.SelectedIndex = sL_Model.count - 1;
                        }
                        else if (SoldList_DataGrid.SelectedIndex > 0)
                        {
                            SoldList_DataGrid.SelectedIndex = SoldList_DataGrid.SelectedIndex - 1;
                        }
                    }                   
                    break;
                case Key.F12:
                    if (SoldList_DataGrid.SelectedIndex >= 0)
                    {
                        GoodsList good = Admin.GetGood(sL_Model.SoldList[SoldList_DataGrid.SelectedIndex].goodID);
                        UpdateQuantum updateQua = new UpdateQuantum(good, sL_Model.SoldList[SoldList_DataGrid.SelectedIndex].quantumn);
                        if (updateQua.ShowDialog() == true)
                        {
                            String quantum = updateQua.Quantumn_TextBox.Text;
                            int new_quan;
                            bool parsed = Int32.TryParse(quantum, out new_quan);
                            sL_Model.UpdateQuantum(SoldList_DataGrid.SelectedIndex, new_quan, good);
                            SoldList_DataGrid.Items.Refresh();
                            LastPrice.Text = sL_Model.TotalPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                            SoldList_DataGrid.UnselectAll();
                            if (ModeOperation == "ScanMachine")
                                FocusManager.SetFocusedElement(GridMain, BarCode);
                            else
                                FocusManager.SetFocusedElement(GridMain, AddMoney_TextBox);
                            sL_Model.count = sL_Model.SoldList.Count;
                        }
                        else
                        {
                            SoldList_DataGrid.UnselectAll();
                            if (ModeOperation == "ScanMachine")
                                FocusManager.SetFocusedElement(this, BarCode);
                            else
                                FocusManager.SetFocusedElement(this, AddMoney_TextBox);
                        }
                    }
                    break;
                case Key.F1:
                    if (ModeOperation == "ScanMachine")
                    {
                        SoldList_DataGrid.UnselectAll();
                        FocusManager.SetFocusedElement(GridMain, AddMoney_TextBox);
                        F1Mode_Label.Content = "Quét Máy";
                        ModeOperation = "HandPress";

                        var uri1 = new Uri("pack://application:,,,/Images/handandkey.png");
                        var bitmap1 = new BitmapImage(uri1);
                        ModeOperation_Image.Source = bitmap1;
                    }
                    else if (ModeOperation == "HandPress")
                    {
                        SoldList_DataGrid.UnselectAll();
                        FocusManager.SetFocusedElement(GridMain, BarCode);
                        F1Mode_Label.Content = "Nhập Tay";
                        ModeOperation = "ScanMachine";

                        var uri = new Uri("pack://application:,,,/Images/ScanMachine.png");
                        var bitmap = new BitmapImage(uri);
                        ModeOperation_Image.Source = bitmap;
                    }
                    
                    break;

                    // Huy phieu
                case Key.F4:

                    if (MessageBox.Show("Bạn có chắc chắn muốn huỷ phiếu tính tiền này ?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        sL_Model.count = 0;
                        sL_Model.SoldList.Clear();
                        sL_Model.TotalPrice = 0;
                        addMoney = 0;
                        SoldList_DataGrid.ItemsSource = sL_Model.SoldList;
                        SoldList_DataGrid.Items.Refresh();
                        LastPrice.Text = "";
                        addMoneyName = "------";
                        FocusManager.SetFocusedElement(GridMain, BarCode);
                        BarCode.SelectAll();
                    }
                    break;

                    //Thanh toan
                case Key.F8:
                    PayConfirm pC = new PayConfirm();
                    if (pC.ShowDialog() == true)
                    {
                        if (sL_Model.count != 0)
                        {
                            PrintBill();
                            AddSoldToDatabase();
                            billNumber = billNumber + 1;
                            SaveConfigFileRelease("billNumber", billNumber.ToString());
                            sL_Model.count = 0;
                            sL_Model.SoldList.Clear();
                            sL_Model.TotalPrice = 0;
                            addMoney = 0;
                            SoldList_DataGrid.ItemsSource = sL_Model.SoldList;
                            SoldList_DataGrid.Items.Refresh();
                            LastPrice.Foreground = new SolidColorBrush(Colors.Blue);
                            FocusManager.SetFocusedElement(GridMain, BarCode);
                            BarCode.SelectAll();
                        }
                    }
                    break;
                case Key.Tab:
                    //if (SoldList_DataGrid.SelectedIndex >= 0)
                    //{
                    //    SoldList_DataGrid.UnselectAll();
                    //    SoldList_DataGrid.UnselectAllCells();
                    //}
                    if (ModeOperation == "ScanMachine")
                    {
                        SoldList_DataGrid.UnselectAll();
                        FocusManager.SetFocusedElement(this, AddMoney_TextBox);
                        F1Mode_Label.Content = "Quét Máy";
                        ModeOperation = "HandPress";

                        var uri1 = new Uri("pack://application:,,,/Images/handandkey.png");
                        var bitmap1 = new BitmapImage(uri1);
                        ModeOperation_Image.Source = bitmap1;
                    }
                    else if (ModeOperation == "HandPress")
                    {
                        SoldList_DataGrid.UnselectAll();
                        FocusManager.SetFocusedElement(this, BarCode);
                        F1Mode_Label.Content = "Nhập Tay";
                        ModeOperation = "ScanMachine";

                        var uri = new Uri("pack://application:,,,/Images/ScanMachine.png");
                        var bitmap = new BitmapImage(uri);
                        ModeOperation_Image.Source = bitmap;
                    }
                    break;
                case Key.Divide:
                    PayConfirm pC2 = new PayConfirm();
                    if (pC2.ShowDialog() == true)
                    {
                        if (sL_Model.count != 0)
                        {
                            PrintBill();
                            AddSoldToDatabase();
                            billNumber = billNumber + 1;
                            SaveConfigFileRelease("billNumber", billNumber.ToString());
                            sL_Model.count = 0;
                            sL_Model.SoldList.Clear();
                            sL_Model.TotalPrice = 0;
                            addMoney = 0;
                            SoldList_DataGrid.ItemsSource = sL_Model.SoldList;
                            SoldList_DataGrid.Items.Refresh();
                            LastPrice.Foreground = new SolidColorBrush(Colors.Blue);
                            FocusManager.SetFocusedElement(GridMain, BarCode);
                            BarCode.SelectAll();
                        }
                    }
                    break;
                case Key.Multiply:
                    if (SoldList_DataGrid.SelectedIndex >= 0)
                    {
                        GoodsList good2 = Admin.GetGood(sL_Model.SoldList[SoldList_DataGrid.SelectedIndex].goodID);
                        UpdateQuantum updateQua2 = new UpdateQuantum(good2, sL_Model.SoldList[SoldList_DataGrid.SelectedIndex].quantumn);
                        if (updateQua2.ShowDialog() == true)
                        {
                            String quantum = updateQua2.Quantumn_TextBox.Text;
                            int new_quan;
                            bool parsed = Int32.TryParse(quantum, out new_quan);
                            sL_Model.UpdateQuantum(SoldList_DataGrid.SelectedIndex, new_quan, good2);
                            SoldList_DataGrid.Items.Refresh();
                            LastPrice.Text = sL_Model.TotalPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                            SoldList_DataGrid.UnselectAll();
                            if (ModeOperation == "ScanMachine")
                                FocusManager.SetFocusedElement(GridMain, BarCode);
                            else
                                FocusManager.SetFocusedElement(GridMain, AddMoney_TextBox);
                            sL_Model.count = sL_Model.SoldList.Count;
                        }
                        else
                        {
                            SoldList_DataGrid.UnselectAll();
                            if (ModeOperation == "ScanMachine")
                                FocusManager.SetFocusedElement(this, BarCode);
                            else
                                FocusManager.SetFocusedElement(this, AddMoney_TextBox);
                        }
                    }
                    break;
                case Key.Subtract:
                    e.Handled = true;
                    if (sL_Model.count != 0)
                    {
                        if (FocusManager.GetFocusedElement(GridMain) != SoldList_DataGrid)
                        {
                            FocusManager.SetFocusedElement(GridMain, SoldList_DataGrid);
                            SoldList_DataGrid.SelectionMode = DataGridSelectionMode.Single;
                            SoldList_DataGrid.SelectedIndex = sL_Model.count - 1;
                        }
                        else if (SoldList_DataGrid.SelectedIndex > 0)
                        {
                            SoldList_DataGrid.SelectedIndex = SoldList_DataGrid.SelectedIndex - 1;
                        }
                    }    
                    break;
                case Key.Add:
                    e.Handled = true;
                    if (sL_Model.count != 0)
                    {
                        if (FocusManager.GetFocusedElement(GridMain) != SoldList_DataGrid)
                        {
                            FocusManager.SetFocusedElement(GridMain, SoldList_DataGrid);
                            SoldList_DataGrid.SelectionMode = DataGridSelectionMode.Single;
                            SoldList_DataGrid.SelectedIndex = sL_Model.count + 1;
                        }
                        else if (SoldList_DataGrid.SelectedIndex != sL_Model.count - 1)
                        { 
                            SoldList_DataGrid.SelectedIndex = SoldList_DataGrid.SelectedIndex +1;
                        }
                    }
                    break;
                case Key.Decimal:
                    if (MessageBox.Show("Bạn có chắc chắn muốn huỷ phiếu tính tiền này ?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        sL_Model.count = 0;
                        sL_Model.SoldList.Clear();
                        sL_Model.TotalPrice = 0;
                        addMoney = 0;
                        SoldList_DataGrid.ItemsSource = sL_Model.SoldList;
                        SoldList_DataGrid.Items.Refresh();
                        LastPrice.Text = "";
                        addMoneyName = "------";
                        FocusManager.SetFocusedElement(GridMain, BarCode);
                        BarCode.SelectAll();
                    }
                    break;
            }
        }

        private void BarCodeTB_GetFocus(object sender, RoutedEventArgs e)
        {
            FocusManager.SetFocusedElement(GridMain, BarCode);
            SoldList_DataGrid.UnselectAll();
            ModeOperation = "ScanMachine";
            var uri = new Uri("pack://application:,,,/Images/ScanMachine.png");
            var bitmap = new BitmapImage(uri);
            ModeOperation_Image.Source = bitmap;
            F1Mode_Label.Content = "Nhập Tay";
            AddMoney_TextBox.Text = "";
        }

        private void PrintPrice_Button_Click(object sender, RoutedEventArgs e)
        {
            PrintPriceTag printPriceTag_Window = new PrintPriceTag();
            printPriceTag_Window.ShowDialog();
            // khoi tao trang thai ban dau
            FocusManager.SetFocusedElement(this, BarCode);
            BarCode.SelectAll();
        }

        private void AddGood_Button_Click(object sender, RoutedEventArgs e)
        {
            AddGood addGood_Window = new AddGood();
            addGood_Window.ShowDialog();
            // khoi tao trang thai ban dau
            FocusManager.SetFocusedElement(this, BarCode);
            BarCode.SelectAll();
        }

        private void EditData_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateGood updateGood_Window = new UpdateGood();
            updateGood_Window.ShowDialog();
            // khoi tao trang thai ban dau
            // khoi tao trang thai ban dau
            FocusManager.SetFocusedElement(this, BarCode);
            BarCode.SelectAll();

        }

        private void SBT_Click(object sender, RoutedEventArgs e)
        {
            StatisticalWindow SoldGood_Window = new StatisticalWindow();
            SoldGood_Window.ShowDialog();
            // khoi tao trang thai ban dau
            // khoi tao trang thai ban dau
            FocusManager.SetFocusedElement(this, BarCode);
            BarCode.SelectAll();
        }

        private void AMTB_PKD(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.D0 || e.Key == Key.NumPad0)
            {
                addMoney = addMoney * 10;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D1 || e.Key == Key.NumPad1)
            {
                addMoney = addMoney * 10 + 1;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D2 || e.Key == Key.NumPad2)
            {
                addMoney = addMoney * 10 + 2;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D3 || e.Key == Key.NumPad3)
            {
                addMoney = addMoney * 10 + 3;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D4 || e.Key == Key.NumPad4)
            {
                addMoney = addMoney * 10 + 4;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D5 || e.Key == Key.NumPad5)
            {
                addMoney = addMoney * 10 + 5;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D6 || e.Key == Key.NumPad6)
            {
                addMoney = addMoney * 10 + 6;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D7 || e.Key == Key.NumPad7)
            {
                addMoney = addMoney * 10 + 7;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D8 || e.Key == Key.NumPad8)
            {
                addMoney = addMoney * 10 + 8;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.D9 || e.Key == Key.NumPad9)
            {
                addMoney = addMoney * 10 + 9;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.Back)
            {
                addMoney = (addMoney - addMoney % 10) / 10;
                AddMoney_TextBox.Text = addMoney.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                AddMoney_TextBox.SelectionStart = AddMoney_TextBox.Text.Length - 2;
            }
            else if (e.Key == Key.Enter)
            {
                if (addMoney < 500 || addMoney % 500 != 0)
                {
                    MessageBox.Show("Số tiền cộng thêm không được nhỏ hơn 500 đ hoặc lẻ.", "Lỗi nhập tiền", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    LastPrice.Foreground = new SolidColorBrush(Colors.Red);
                    AddMoney();
                    SoldList_DataGrid.ItemsSource = sL_Model.SoldList;
                    SoldList_DataGrid.Items.Refresh();
                    LastPrice.Text = sL_Model.TotalPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
                    AddMoney_TextBox.Text = "";
                }
            }
            e.Handled = true; 
        }

        private void AddMoney()
        {
            if (addMoneyName == "------")
            {
                sL_Model.AddMoney(addMoney);

                // Scroll to the end
                if (SoldList_DataGrid.Items.Count > 0)
                {
                    var border = VisualTreeHelper.GetChild(SoldList_DataGrid, 0) as Decorator;
                    if (border != null)
                    {
                        var scroll = border.Child as ScrollViewer;
                        if (scroll != null) scroll.ScrollToEnd();
                    }
                }
                //

                addMoney = 0;
            }
            else
            {
                sL_Model.AddMoneyHaveName(addMoney, addMoneyName);

                // Scroll to the end
                if (SoldList_DataGrid.Items.Count > 0)
                {
                    var border = VisualTreeHelper.GetChild(SoldList_DataGrid, 0) as Decorator;
                    if (border != null)
                    {
                        var scroll = border.Child as ScrollViewer;
                        if (scroll != null) scroll.ScrollToEnd();
                    }
                }
                //

                // Software Remenbers Section - Doan Code Phan Mem Ghi Nho
                GoodsList remeberGood = new GoodsList();
                remeberGood.GoodID = addMoneyName.Substring(4);
                remeberGood.GoodName = addMoneyName;
                remeberGood.OnePrice = addMoney;
                remeberGood.ProfitMargin = 10;

                Admin.AddGood(remeberGood);
                
                //
                addMoneyName = "------";
                addMoney = 0;
                SoldList_DataGrid.UnselectAll();
                FocusManager.SetFocusedElement(this, BarCode);
                F1Mode_Label.Content = "Nhập Tay";
                ModeOperation = "ScanMachine";

                var uri = new Uri("pack://application:,,,/Images/ScanMachine.png");
                var bitmap = new BitmapImage(uri);
                ModeOperation_Image.Source = bitmap;
            }            
        }

        

        private void AMTB_GetFocus(object sender, RoutedEventArgs e)
        {
            addMoney = 0;
            FocusManager.SetFocusedElement(GridMain, AddMoney_TextBox);
            SoldList_DataGrid.UnselectAll();
            ModeOperation = "HandPress";
            var uri = new Uri("pack://application:,,,/Images/handandkey.png");
            var bitmap = new BitmapImage(uri);
            ModeOperation_Image.Source = bitmap;
            F1Mode_Label.Content = "Quét Máy";
            BarCode.Text = "";
        }

        // Print Helper Menthod
        void PrintBill()
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.PrintQueue = LocalPrintServer.GetDefaultPrintQueue();
            StackPanel stkPanel = new StackPanel();

            addHeaderBill(stkPanel); // add header

            Line line1 = new Line();
            Style lineStyle = new Style(typeof(System.Windows.Shapes.Line));
            lineStyle.BasedOn = this.TryFindResource("LineStyle") as Style;
            line1.Style = lineStyle;
            stkPanel.Children.Add(line1);

            StackPanel soldListDataView = new StackPanel(); // add body
            for (int i = 0; i < sL_Model.count; i++)
            {
                if (i != (sL_Model.count - 1))
                {
                    addSoldVectorToBill(stkPanel, sL_Model.SoldList.ElementAt(i), false);
                }
                else
                {
                    addSoldVectorToBill(stkPanel, sL_Model.SoldList.ElementAt(i), true);
                }
            }

            addTailBill(stkPanel); // add tail

            //Line line2 = new Line();
            //line2.Style = lineStyle;
            //stkPanel.Children.Add(line2);

            printDialog.PrintVisual(stkPanel, "A Scaled Drawing");
        }

        private void BarCode_PKD(object sender, KeyEventArgs e)
        {
            //if (e.Key == Key.Tab || e.Key == Key.Divide || e.Key == Key.Multiply || e.Key == Key.Subtract || e.Key == Key.Add || e.Key == Key.Decimal) {
            //    e.Handled = true;
            //}
            if( e.Key == Key.D0 ||
                e.Key == Key.D1 ||
                e.Key == Key.D2 ||
                e.Key == Key.D3 ||
                e.Key == Key.D4 ||
                e.Key == Key.D5 ||
                e.Key == Key.D6 ||
                e.Key == Key.D7 ||
                e.Key == Key.D8 ||
                e.Key == Key.D9
                ) {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void AMTB_KD(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Multiply)
            {
                e.Handled = true;
            }
        }

        private void BarCode_KD(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Multiply || e.Key == Key.Decimal)
            {
                e.Handled = true;
            }
        }




        // Save Config File Release ======================================================================
        void SaveConfigFileRelease(string key, string newValue) 
        {
            Configuration oConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            oConfig.AppSettings.Settings[key].Value = newValue;
            oConfig.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
        //=================================================================================================

        // Save Config File Debug =========================================================================
        public void SaveConfigFileDebug(string strKey, string newValue)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\App.config");

            if (!KeyExists(strKey))
            {
                throw new ArgumentNullException("Key", "<" + strKey + "> does not exist in the configuration. Update failed.");
            }
            XmlNode appSettingsNode = xmlDoc.SelectSingleNode("configuration/appSettings");

            foreach (XmlNode childNode in appSettingsNode)
            {
                if (childNode.Attributes["key"].Value == strKey)
                    childNode.Attributes["value"].Value = newValue;
            }
            xmlDoc.Save(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\App.config");
            xmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
        }

        public bool KeyExists(string strKey)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\App.config");

            XmlNode appSettingsNode = xmlDoc.SelectSingleNode("configuration/appSettings");

            foreach (XmlNode childNode in appSettingsNode)
            {
                if (childNode.Attributes["key"].Value == strKey)
                    return true;
            }
            return false;
        }
        //=================================================================================================

        // Add SoldVector to SoldList
        void AddSoldToDatabase()
        {
            SoldList _sold = new SoldList();
            foreach (SoldVector m in sL_Model.SoldList)
            {
                    _sold.DateTime = DateTime.Now;
                    _sold.BillNumber = billNumber;
                    _sold.GoodID = m.goodID;
                    _sold.GoodName = m.goodName;
                    _sold.Quantumn = m.quantumn;
                    _sold.Price = m.SoldPrice;
                    _sold.Profit = m.profit;
                    Admin.AddSold(_sold);
            }

        }

        // Main Window Closing Event
        void MainWindow_Closing_Event(Object sender, System.ComponentModel.CancelEventArgs e) 
        {
            AnalyzeStatistically updateGood_Window = new AnalyzeStatistically();
            updateGood_Window.ShowDialog();
        }

        // Check and Update Config File
        void CheckAndUpdateConfigFile()
        {

        }
        // Test function
        void Test() 
        {
            //Configuration oConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            

            //string temp;
            //temp = ConfigurationManager.AppSettings.Get("billNumber");
            //if(temp == "0")
            //{
            //    oConfig.AppSettings.Settings["billNumber"].Value = "1";
            //    oConfig.Save(ConfigurationSaveMode.Modified);
            //    ConfigurationManager.RefreshSection("appSettings");
            //}
            //else if (temp == "1")
            //{
            //    oConfig.AppSettings.Settings["billNumber"].Value = "0";
            //    oConfig.Save(ConfigurationSaveMode.Modified);
            //    ConfigurationManager.RefreshSection("appSettings");
            //}
            //temp = ConfigurationManager.AppSettings.Get("billNumber");
            //LastPrice.Text = temp;

            //LastPrice.Text = ConfigurationManager.AppSettings.Get("date");
            //AddMoney_TextBox.Text =ConfigurationManager.AppSettings.Get("date") + "  " + ConfigurationManager.AppSettings.Get("billNumber");

            decimal i = Admin.GetProfit(DateTime.Today);
            //AddMoney_TextBox.Text = i.ToString();
            DateTime date1 = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            DateTime date2 = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 1, 0, 0);
            decimal m = Admin.GetRevenueIntervalTime(date1,date2);
            AddMoney_TextBox.Text = m.ToString();

        }

        void addSoldVectorToBill(StackPanel stkPanel, SoldVector soldVector, Boolean isFinalMember)
        {
            TextBlock goodNameTB = new TextBlock();
            goodNameTB.Height = 15;
            goodNameTB.FontSize = 12;
            goodNameTB.FontFamily = new FontFamily("Calibri");
            goodNameTB.TextAlignment = TextAlignment.Left;
            goodNameTB.Text = soldVector.number.ToString() + "  " + soldVector.goodName;

            //////////////////////////////////////////////////////////////////////////////////////
            TextBlock note = new TextBlock();
            note.Height = 15;
            note.FontSize = 10;
            note.FontFamily = new FontFamily("Calibri");
            note.TextAlignment = TextAlignment.Right;
            String barcodeText = soldVector.goodID.ToString();
            GoodsList good = Admin.GetGood(barcodeText);
            if (good != null) {
                if (good.Block5Price != null && soldVector.quantumn >= good.Block5Number)
                {
                    note.Text = "* Giá 1 s.phẩm: " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + ". Giá " + good.Block5Number.ToString() + " s.phẩm trở lên: " 
                        + soldVector.PricePerUnit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                }
                // ======================================================================= 4
                else if (good.Block4Price != null && soldVector.quantumn >= good.Block4Number)
                {
                    note.Text = "* Giá 1 s.phẩm: " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + ". Giá " + good.Block4Number.ToString() + " s.phẩm trở lên: "
                        + soldVector.PricePerUnit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                }
                // ======================================================================= 3
                else if (good.Block3Price != null && soldVector.quantumn >= good.Block3Number)
                {
                    note.Text = "* Giá 1 s.phẩm: " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + ". Giá " + good.Block3Number.ToString() + " s.phẩm trở lên: "
                        + soldVector.PricePerUnit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                }
                // ======================================================================= 2
                else if (good.Block2Price != null && soldVector.quantumn >= good.Block2Number)
                {
                    note.Text = "* Giá 1 s.phẩm: " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + " Giá " + good.Block2Number.ToString() + " s.phẩm trở lên: "
                        + soldVector.PricePerUnit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                }
                // ======================================================================= 1
                else if (good.Block1Price != null && soldVector.quantumn >= good.Block1Number)
                {
                    note.Text = "* Giá 1 s.phẩm: " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + ". Giá " + good.Block1Number.ToString() + " s.phẩm trở lên: "
                        + soldVector.PricePerUnit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                }
                else if (good.Block1Price != null && good.Block1Number != null )
                {
                    if (good.OnePrice * good.Block1Number > good.Block1Price)
                    {
                        note.Text = "* Giá 1 s.phẩm: " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + ". Giá " + good.Block1Number.ToString() + " s.phẩm trở lên: "
                        + ((decimal)(good.Block1Price / good.Block1Number)).ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                    }   
                }
                else if(good.PackPrice != null)
                {
                    note.Text = "* Giá công ty " + ((decimal)(good.PackPrice)).ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"))
                        + ", chiết khấu " + (((double)good.PackPrice - (double)good.OnePrice) * 100 / (double)good.PackPrice).ToString("N2") 
                        + "% còn " + good.OnePrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN")) + ".";
                }
                else
                {
                    note.Text = "";
                }
            }
            else
            {
                note.Text = "";
            }

            //////////////////////////////////////////////////////////////////////////////////////
            TextBlock priceInfo1TB = new TextBlock();
            priceInfo1TB.Height = 15;
            priceInfo1TB.FontSize = 12;
            priceInfo1TB.FontFamily = new FontFamily("Calibri");
            priceInfo1TB.TextAlignment = TextAlignment.Right;
            priceInfo1TB.Text = soldVector.PricePerUnit.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));

            TextBlock priceInfo2TB = new TextBlock();
            priceInfo2TB.Height = 15;
            priceInfo2TB.FontSize = 12;
            priceInfo2TB.FontFamily = new FontFamily("Calibri");
            priceInfo2TB.TextAlignment = TextAlignment.Right;
            priceInfo2TB.Text = "x" + soldVector.quantumn.ToString();

            TextBlock priceInfo3TB = new TextBlock();
            priceInfo3TB.Height = 15;
            priceInfo3TB.FontSize = 12;
            priceInfo3TB.FontFamily = new FontFamily("Calibri");
            priceInfo3TB.TextAlignment = TextAlignment.Right;
            priceInfo3TB.Text = soldVector.SoldPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));

            TextBlock seperateLine = new TextBlock();
            seperateLine.Height = 15;
            seperateLine.FontSize = 12;
            seperateLine.FontFamily = new FontFamily("Calibri");
            seperateLine.TextAlignment = TextAlignment.Left;
            seperateLine.Text = "_______________________________________________________";

            ///////////////////////////////////////////////////////////////////////////////////////////
            Canvas canvas = new Canvas();
            canvas.Children.Add(goodNameTB);
            Canvas.SetTop(goodNameTB, 0);
            Canvas.SetLeft(goodNameTB, 0);

            if (note.Text != "")
            {
                canvas.Children.Add(priceInfo1TB); // line 2
                Canvas.SetTop(priceInfo1TB, 15);
                Canvas.SetRight(priceInfo1TB, 110);

                canvas.Children.Add(priceInfo2TB);
                Canvas.SetTop(priceInfo2TB, 15);
                Canvas.SetRight(priceInfo2TB, 68);

                canvas.Children.Add(priceInfo3TB);
                Canvas.SetTop(priceInfo3TB, 15);
                Canvas.SetRight(priceInfo3TB, 0);

                canvas.Children.Add(note); // line 3
                Canvas.SetTop(note, 30);
                Canvas.SetLeft(note, 0);

                if (!isFinalMember)
                {
                    canvas.Children.Add(seperateLine);
                    Canvas.SetTop(seperateLine, 30);
                    Canvas.SetLeft(seperateLine, 0);
                }

                canvas.Height = goodNameTB.Height + note.Height + priceInfo2TB.Height;
            }
            else
            {
                canvas.Children.Add(priceInfo1TB); // 
                Canvas.SetTop(priceInfo1TB, 15);
                Canvas.SetRight(priceInfo1TB, 110);

                canvas.Children.Add(priceInfo2TB);
                Canvas.SetTop(priceInfo2TB, 15);
                Canvas.SetRight(priceInfo2TB, 68);

                canvas.Children.Add(priceInfo3TB);
                Canvas.SetTop(priceInfo3TB, 15);
                Canvas.SetRight(priceInfo3TB, 0);

                if (!isFinalMember)
                {
                    canvas.Children.Add(seperateLine);
                    Canvas.SetTop(seperateLine, 15);
                    Canvas.SetLeft(seperateLine, 0);
                }

                canvas.Height = goodNameTB.Height + priceInfo2TB.Height;
            }
            
            StackPanel stkPanelBounCanvas = new StackPanel();
            canvas.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            stkPanelBounCanvas.Children.Add(canvas);

            stkPanel.Children.Add(stkPanelBounCanvas);
        }

        void addHeaderBill(StackPanel stkPanel)
        {
            Canvas canvas = new Canvas();
            double leftPadding = 0;

            // bitmap image
            Image image = new Image();
            BitmapImage BitImg = new BitmapImage(new Uri(
                                        "pack://application:,,,/Images/GoodsImage2.jpg"));
            BitImg.DecodePixelWidth = 5;
            BitImg.DecodePixelHeight = 5;
            image.Source = BitImg;
            //image.Height = 300;
            canvas.Children.Add(image);
            Canvas.SetLeft(image, 5);
            Canvas.SetTop(image, 0);

            // name
            TextBlock nameMart = new TextBlock();
            nameMart.FontStyle = FontStyles.Italic;
            nameMart.FontWeight = FontWeights.DemiBold;
            nameMart.Height = 22;
            nameMart.FontSize = 17;
            nameMart.FontFamily = new FontFamily("Noto Serif");
            nameMart.TextAlignment = TextAlignment.Left;
            nameMart.Text = "ĐỨC ĐẠT G7 MART";
            nameMart.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect1 = new Rect(nameMart.DesiredSize);
            leftPadding = 90 - measureRect1.Width / 2;
            canvas.Children.Add(nameMart);
            Canvas.SetLeft(nameMart, leftPadding);
            Canvas.SetTop(nameMart, 110);//0

            // address
            TextBlock addMart = new TextBlock();
            addMart.Height = 14;
            addMart.FontSize = 10;
            addMart.FontFamily = new FontFamily("Noto Serif");
            addMart.TextAlignment = TextAlignment.Left;
            addMart.Text = "36 13C, T 50, KP 3, P TTN, Q 12";
            addMart.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect2 = new Rect(addMart.DesiredSize);
            leftPadding = 90 - measureRect2.Width / 2;
            canvas.Children.Add(addMart);
            Canvas.SetLeft(addMart, leftPadding);
            Canvas.SetTop(addMart, 132);//21.5

            // slogan
            TextBlock sologan = new TextBlock();
            sologan.FontStyle = FontStyles.Italic;
            sologan.FontWeight = FontWeights.DemiBold;
            sologan.Height = 16;
            sologan.FontSize = 12;
            sologan.FontFamily = new FontFamily("Noto Serif");
            sologan.TextAlignment = TextAlignment.Left;
            sologan.Text = "GIEO NIỀM TIN ĐỂ VƯƠN XA";
            sologan.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect3 = new Rect(sologan.DesiredSize);
            leftPadding = 90 - measureRect3.Width / 2;
            canvas.Children.Add(sologan);
            Canvas.SetLeft(sologan, leftPadding);
            Canvas.SetTop(sologan, 147);//37

            // Vertical Line
            FileStream stream2 = new FileStream("VerticalLine.xaml", FileMode.Open);
            UIElement verticalLine;
            verticalLine = (UIElement)System.Windows.Markup.XamlReader.Load(stream2);
            canvas.Children.Add(verticalLine);
            Canvas.SetTop(verticalLine, 115);//5
            Canvas.SetLeft(verticalLine, 187);

            TextBlock Date = new TextBlock();
            Date.Height = 14;
            Date.FontSize = 10;
            Date.FontFamily = new FontFamily("Calibri");
            Date.TextAlignment = TextAlignment.Left;
            Date.VerticalAlignment = VerticalAlignment.Bottom;
            Date.Text = "Ngày: " + String.Format("{0:dd/MM/yyyy}", DateTime.Now);
            canvas.Children.Add(Date);
            Canvas.SetTop(Date, 118);//
            Canvas.SetLeft(Date, 195);

            TextBlock Time = new TextBlock();
            Time.Height = 14;
            Time.FontSize = 10;
            Time.FontFamily = new FontFamily("Calibri");
            Time.TextAlignment = TextAlignment.Left;
            Time.VerticalAlignment = VerticalAlignment.Bottom;
            Time.Text = "Giờ: " + String.Format("{0:HH:mm}", DateTime.Now);
            canvas.Children.Add(Time);
            Canvas.SetTop(Time, 132);//
            Canvas.SetLeft(Time, 195);

            TextBlock BillNumber = new TextBlock();
            BillNumber.Height = 14;
            BillNumber.FontSize = 10;
            BillNumber.FontFamily = new FontFamily("Calibri");
            BillNumber.TextAlignment = TextAlignment.Left;
            BillNumber.VerticalAlignment = VerticalAlignment.Bottom;
            BillNumber.Text = "Số Hoá Đơn: " + billNumber.ToString();
            canvas.Children.Add(BillNumber);
            Canvas.SetTop(BillNumber, 146);//
            Canvas.SetLeft(BillNumber, 195);

            canvas.Height = nameMart.Height + addMart.Height + sologan.Height + 118;
            stkPanel.Children.Add(canvas);
        }

        void addTailBill(StackPanel stkPanel)
        {
            Canvas canvas = new Canvas();
            double leftPadding = 0;

            // line
            Line line1 = new Line();
            Style lineStyle = new Style(typeof(System.Windows.Shapes.Line));
            lineStyle.BasedOn = this.TryFindResource("LineStyle") as Style;
            line1.Style = lineStyle;
            stkPanel.Children.Add(line1);

            // sum
            TextBlock sum = new TextBlock();
            sum.Height = 22;
            sum.FontSize = 14;
            sum.FontFamily = new FontFamily("Noto Serif");
            sum.TextAlignment = TextAlignment.Left;
            sum.Text = "TỔNG CỘNG:";
            canvas.Children.Add(sum);
            Canvas.SetLeft(sum, 0);
            Canvas.SetTop(sum, 4);

            // totalPrice
            TextBlock totalPrice = new TextBlock();
            totalPrice.Height = 22;
            totalPrice.FontSize = 14;
            totalPrice.FontFamily = new FontFamily("Noto Serif");
            totalPrice.TextAlignment = TextAlignment.Left;
            totalPrice.Text = sL_Model.TotalPrice.ToString("C0", CultureInfo.CreateSpecificCulture("vi-VN"));
            canvas.Children.Add(totalPrice);
            Canvas.SetRight(totalPrice, 0);
            Canvas.SetTop(totalPrice, 4);


            // thank you
            TextBlock thankYou = new TextBlock();
            thankYou.FontStyle = FontStyles.Italic;
            thankYou.FontWeight = FontWeights.DemiBold;
            thankYou.Height = 22;
            thankYou.FontSize = 15;
            thankYou.FontFamily = new FontFamily("Noto Serif");
            thankYou.TextAlignment = TextAlignment.Left;
            thankYou.VerticalAlignment = System.Windows.VerticalAlignment.Center;
            thankYou.Text = "XIN CẢM ƠN QUÝ KHÁCH.";
            thankYou.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
            Rect measureRect3 = new Rect(thankYou.DesiredSize);
            leftPadding = 142 - measureRect3.Width / 2;
            canvas.Children.Add(thankYou);
            Canvas.SetLeft(thankYou, leftPadding);
            Canvas.SetTop(thankYou, 25);


            // NOTE
            TextBlock note1 = new TextBlock();// line 1
            note1.Height = 14;
            note1.FontSize = 10;
            note1.FontFamily = new FontFamily("Noto Serif");
            note1.TextAlignment = TextAlignment.Left;
            note1.Text = "* Các mặt hàng không có giá niêm yết của công ty, cửa";
            canvas.Children.Add(note1);
            Canvas.SetLeft(note1, 0);
            Canvas.SetTop(note1, 48);
            TextBlock note2 = new TextBlock();// line 2
            note2.Height = 14;
            note2.FontSize = 10;
            note2.FontFamily = new FontFamily("Noto Serif");
            note2.TextAlignment = TextAlignment.Left;
            note2.Text = "hàng cũng đã chiết khấu trực tiếp.";
            canvas.Children.Add(note2);
            Canvas.SetLeft(note2, 0);
            Canvas.SetTop(note2, 60);
            canvas.Height = sum.Height + thankYou.Height + 2*(note1.Height) + 3;

            stkPanel.Children.Add(canvas);
        }
    }
}
