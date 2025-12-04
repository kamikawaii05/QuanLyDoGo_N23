using FurnitureManagement.BLL;
using FurnitureManagement.DTO; 
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace FurnitureManagement
{
    public partial class cfrm_Products : UserControl
    {
        private ProductService _prodService = new ProductService();

        public cfrm_Products(int roleID)
        {
            InitializeComponent();

            LoadData();
            if (roleID == 2)
            {
                foreach (var col in ProductDataGrid.Columns)
                {
                    if (col.Header.ToString() == "Actions")
                    {
                        col.Visibility = Visibility.Collapsed;
                        break;
                    }
                }
                add.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            ProductDataGrid.ItemsSource = _prodService.GetProductList().DefaultView;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            addProduct popup = new addProduct();
            if (popup.ShowDialog() == true)
            {
                LoadData();
            }
        }


        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            
            ProductDataGrid.ItemsSource = _prodService.SearchProduct(keyword).DefaultView;
        }
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            DataRowView row = btn.DataContext as DataRowView; 

            if (row != null)
            {
                Products p = new Products();
                p.ProductID = row["ID"].ToString(); 
                p.ProductName = row["ProductName"].ToString();
                p.Description = row["Description"].ToString();
                p.CategoryID = (int)row["CategoryID"]; 
                p.ImagePath = row["ImagePath"].ToString();

                p.CostPrice = Convert.ToInt64(row["CostPrice"]);
                p.SalePrice = Convert.ToInt64(row["SalePrice"]);
                p.StockQty = Convert.ToInt32(row["StockQty"]);
                p.MinStockQty = Convert.ToInt32(row["MinStockQty"]);

                updateProduct form = new updateProduct(p);
                if (form.ShowDialog() == true)
                {
                    LoadData(); 
                }
            }
        }


        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            DataRowView row = btn.DataContext as DataRowView;

            if (row != null)
            {
                string productId = row["ID"].ToString();
                string productName = row["ProductName"].ToString();

                var result = MessageBox.Show($"Are you sure you want to delete '{productName}'?",
                                             "Confirmation",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    string msg = _prodService.deleteProduct(productId);

                    if (msg == "Success")
                    {
                        MessageBox.Show("Deleted successfully!");
                        LoadData(); 
                    }
                    else
                    {
                        MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            ProductDataGrid.ItemsSource = _prodService.SearchProduct(keyword).DefaultView;
        }
    }
}