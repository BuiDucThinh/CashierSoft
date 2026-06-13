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

namespace CashierSoft
{
    /// <summary>
    /// Interaction logic for StatisticalWindow.xaml
    /// </summary>
    public partial class StatisticalWindow : Window
    {
        List<SoldList> searchList;

        public StatisticalWindow()
        {
            InitializeComponent();
        }

        private void KeyWord_TextChange(object sender, TextChangedEventArgs e)
        {
            String keyWord = KeyWord_TextBox.Text.Trim();
            if (keyWord != "")
            {
                searchList = Admin.SearchSoldList(keyWord);
                if (searchList.Count != 0)
                {
                    searchList.Reverse();
                    SoldList_DataGrid.ItemsSource = searchList;
                    SoldList_DataGrid.Items.Refresh();
                }
                else
                {
                    SoldList_DataGrid.ItemsSource = null;
                    SoldList_DataGrid.Items.Refresh();
                }
            }
            else
            {
                SoldList_DataGrid.ItemsSource = null;
                SoldList_DataGrid.Items.Refresh();
            }
        }

        private void SeDaCh_DatePicker1(object sender, SelectionChangedEventArgs e)
        {
            // ... Get DatePicker reference.
            var picker = sender as DatePicker;

            // ... Get nullable DateTime from SelectedDate.
            DateTime date = (DateTime)picker.SelectedDate;
            if (date == null)
            {
                
            }
            else
            {
                // ... No need to display the time.
                //this.Title = date.Value.ToShortDateString();
                searchList = Admin.SearchSoldListByDate(date);
                if (searchList.Count != 0)
                {
                    SoldList_ByDate_DataGrid.ItemsSource = searchList;
                    SoldList_ByDate_DataGrid.Items.Refresh();
                }
                else
                {
                    SoldList_ByDate_DataGrid.ItemsSource = null;
                    SoldList_ByDate_DataGrid.Items.Refresh();
                }
            }

        }
    }
}
