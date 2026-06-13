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
    /// Interaction logic for UpdateQuantum.xaml
    /// </summary>
    public partial class UpdateQuantum : Window
    {
        GoodsList good;
        public UpdateQuantum(GoodsList _good, int old_number)
        {
            InitializeComponent();
            good = _good;
            Quantumn_TextBox.Text = old_number.ToString();
            Quantumn_TextBox.SelectAll();
        }

        private void Enter_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Cancel_Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void QTTB_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    DialogResult = true;
                    break;
                case Key.Decimal:
                    DialogResult = false;
                    break;
            }
        }

    }
}
