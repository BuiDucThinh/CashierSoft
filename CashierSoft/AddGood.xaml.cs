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

namespace CashierSoft
{
    /// <summary>
    /// Interaction logic for AddGood.xaml
    /// </summary>
    public partial class AddGood : Window
    {
        public AddGood()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            bool pass = true;
            decimal temp;

            // check data - Kiem tra du lieu
            // GoodID - Ma Vach
            if (ID_TextBox.Text.Trim() == "")
            {
                MessageBox.Show("Giá trị Mã vạch đang không có. Mời bạn sửa lại.", "Lỗi Nhập Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                pass = false;
                FocusManager.SetFocusedElement(this, ID_TextBox);
            }
            else if (Name_TextBox.Text.Trim() == "")
            {
                MessageBox.Show("Giá trị Tên hàng đang không có. Mời bạn sửa lại.", "Lỗi Nhập Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                pass = false;
                FocusManager.SetFocusedElement(this, Name_TextBox);
            }
            else if (OnePrice_TextBox.Text.Trim() == "")
            {
                MessageBox.Show("Giá trị Giá bán đang không có. Mời bạn sửa lại.", "Lỗi Nhập Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                pass = false;
                FocusManager.SetFocusedElement(this, OnePrice_TextBox);
            }
            else if (ProfitMargin_TextBox.Text.Trim() == "")
            {
                MessageBox.Show("Giá trị Tỷ suất lợi nhuận đang không có. Mời bạn sửa lại.", "Lỗi Nhập Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                pass = false;
                FocusManager.SetFocusedElement(this, ProfitMargin_TextBox);
            }
            else if (OnePrice_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(OnePrice_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá bán không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, OnePrice_TextBox);
                    OnePrice_TextBox.SelectAll();
                }
            }
            else if (PackPrice_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(PackPrice_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá bao bì không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, PackPrice_TextBox);
                    PackPrice_TextBox.SelectAll();
                }
            }
            else if (Block1Price_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(Block1Price_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá ngưỡng 1 không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, Block1Price_TextBox);
                    Block1Price_TextBox.SelectAll();
                }
            }
            else if (Block2Price_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(Block2Price_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá ngưỡng 2 không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, Block2Price_TextBox);
                    Block2Price_TextBox.SelectAll();
                }
            }
            else if (Block3Price_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(Block3Price_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá ngưỡng 3 không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, Block3Price_TextBox);
                    Block3Price_TextBox.SelectAll();
                }
            }
            else if (Block4Price_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(Block4Price_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá ngưỡng 4 không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, Block4Price_TextBox);
                    Block4Price_TextBox.SelectAll();
                }
            }
            else if (Block5Price_TextBox.Text.Trim() != "")
            {
                Decimal.TryParse(Block5Price_TextBox.Text.Trim(), out temp);
                if (temp < 500 || temp % 500 != 0)
                {
                    MessageBox.Show("Giá ngưỡng 5 không được nhỏ hơn 500 hoặc lẻ", "Lỗi nhập dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    pass = false;
                    FocusManager.SetFocusedElement(this, Block5Price_TextBox);
                    Block5Price_TextBox.SelectAll();
                }
            }

            // sau khi kiem tra tinh hop le cua cac gia tri nguoi dung nhap vao ta xu ly tiep
            if (pass)
            {
                GoodsList newGood = new GoodsList();

                //ID
                String _ID = ID_TextBox.Text.Trim();
                GoodsList good = Admin.GetGood(_ID);
                if (good != null) // kiem tra xem id nay da duoc dung hay chua
                {
                    ID_TextBox.Text = "";
                    MessageBox.Show("ID đã được dùng.", "Thông báo lỗi.", MessageBoxButton.OK);
                    ID_TextBox.Text = "";
                    FocusManager.SetFocusedElement(this, ID_TextBox);
                }
                else // neu chua thi import vao
                {
                    newGood.GoodID = _ID;

                    //Name - Ten Hang
                    String _Name = Name_TextBox.Text.Trim();
                    newGood.GoodName = _Name;

                    //OnePrice - Gia Ban
                    decimal _OnePrice;
                    String _temp = OnePrice_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _OnePrice))
                        newGood.OnePrice = _OnePrice;

                    //AcquisitionCost - Gia Nhap
                    decimal _AcquisitionCost;
                    _temp = AcquisitionCost_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _AcquisitionCost))
                        newGood.AcquisitionCost = _AcquisitionCost;

                    //ProfitMargin - Ty Suat Loi Nhuan
                    decimal _ProfitMargin;
                    _temp = ProfitMargin_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _ProfitMargin))
                        newGood.ProfitMargin = _ProfitMargin;

                    //PackPrice  - Gia Bao Bi
                    decimal _PackPrice;
                    _temp = PackPrice_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _PackPrice))
                        newGood.PackPrice = _PackPrice;


                    //======================================================================= 1
                    //Block1Number - So Luong Nguong 1
                    int _Block1Number;
                    _temp = Block1Number_TextBox.Text.Trim();
                    if (Int32.TryParse(_temp, out _Block1Number))
                        newGood.Block1Number = _Block1Number;

                    //Block1Price - Gia Nguong 1
                    decimal _Block1Price;
                    _temp = Block1Price_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _Block1Price))
                        newGood.Block1Price = _Block1Price;

                    //======================================================================= 2
                    //Block2Number - So Luong Nguong 2
                    int _Block2Number;
                    _temp = Block2Number_TextBox.Text.Trim();
                    if (Int32.TryParse(_temp, out _Block2Number))
                        newGood.Block2Number = _Block2Number;

                    //Block2Price - Gia Nguong 2
                    decimal _Block2Price;
                    _temp = Block2Price_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _Block2Price))
                        newGood.Block2Price = _Block2Price;


                    //======================================================================= 3
                    //Block3Number - So Luong Nguong 3
                    int _Block3Number;
                    _temp = Block3Number_TextBox.Text.Trim();
                    if (Int32.TryParse(_temp, out _Block3Number))
                        newGood.Block3Number = _Block3Number;

                    //Block3Price - Gia Nguong 3
                    decimal _Block3Price;
                    _temp = Block3Price_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _Block3Price))
                        newGood.Block3Price = _Block3Price;

                    //======================================================================= 4
                    //Block4Number - So Luong Nguong 4
                    int _Block4Number;
                    _temp = Block4Number_TextBox.Text.Trim();
                    if (Int32.TryParse(_temp, out _Block4Number))
                        newGood.Block4Number = _Block4Number;

                    //Block4Price - Gia Nguong 4
                    decimal _Block4Price;
                    _temp = Block4Price_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _Block4Price))
                        newGood.Block4Price = _Block4Price;

                    //======================================================================= 5
                    //Block5Number - So Luong Nguong 5
                    int _Block5Number;
                    _temp = Block5Number_TextBox.Text.Trim();
                    if (Int32.TryParse(_temp, out _Block5Number))
                        newGood.Block5Number = _Block5Number;

                    //Block5Price - Gia Nguong 5
                    decimal _Block5Price;
                    _temp = Block5Price_TextBox.Text.Trim();
                    if (Decimal.TryParse(_temp, out _Block5Price))
                        newGood.Block5Price = _Block5Price;

                    Admin.AddGood(newGood);
                    ID_TextBox.Text = "";
                    FocusManager.SetFocusedElement(this, ID_TextBox);
                }  
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void IDTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void OPTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void PPTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B1NTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B1PTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B2NTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B2PTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void ACTBTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void PMTBTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B3NTBTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B3PTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B4NTBTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B4PTBTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B5NTBTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }

        private void B5PTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
                e.Handled = true;
        }
       
    }
}
