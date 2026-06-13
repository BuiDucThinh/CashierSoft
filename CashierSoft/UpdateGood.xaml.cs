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
//using System.Data.Linq;

namespace CashierSoft
{
    /// <summary>
    /// Interaction logic for UpdateGood.xaml
    /// </summary>
    public partial class UpdateGood : Window
    {
        List<GoodsList> goodList = new List<GoodsList>();
        List<GoodsList> searchList;
        List<UpdateInfo> udifList = new List<UpdateInfo>();

        public UpdateGood()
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

        private void GoodList_DG_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            var v = e.Row.Item;
            GoodsList m = (GoodsList)v;
            String _id = m.GoodID;
            String _type = e.Column.Header.ToString();            
            TextBox temp = e.EditingElement as TextBox;
            String _value = temp.Text.Trim();
            //if (_value == "")
            //    _value = "NULL";

            udifList.Add(new UpdateInfo(_id,_type,_value));
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (udifList.Count != 0)
            {
                foreach (UpdateInfo m in udifList)
                {
                    Admin.Update(m);
                }
            }
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
