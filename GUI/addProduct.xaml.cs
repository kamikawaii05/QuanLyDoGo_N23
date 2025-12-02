using BLL;
using FurnitureManagement.BLL; 
using FurnitureManagement.DTO;
using Microsoft.Win32;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace FurnitureManagement 
{
    public partial class addProduct : Window
    {
        private readonly ProductService _prodService = new ProductService();
        private readonly CategoryService _catService = new CategoryService();

        private string _selectedImagePath = "";

        public addProduct()
        {
            InitializeComponent();
            LoadCategories();
            txtName.Focus();
        }

        private void LoadCategories()
        {
                DataTable dt = _catService.GetAllCategories();
                cbCategory.ItemsSource = dt.DefaultView;

                cbCategory.DisplayMemberPath = "CategoryName";
                cbCategory.SelectedValuePath = "CategoryID";

                if (cbCategory.Items.Count > 0) cbCategory.SelectedIndex = 0;
            
        }

   
        private void btnUpload_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image files (*.png;*.jpg)|*.png;*.jpg";
            if (dlg.ShowDialog() == true)
            {
                imgPreview.Source = new BitmapImage(new Uri(dlg.FileName));
                _selectedImagePath = dlg.FileName; 
            }
        }

        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter product name!"); return;
            }
            if (cbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category!"); return;
            }

            try
            {
                Products p = new Products();
                p.ProductName = txtName.Text.Trim();

                p.CategoryID = (int)cbCategory.SelectedValue;

                p.Description = txtDesc.Text.Trim();
                p.ImagePath = _selectedImagePath;
                p.CreatedAt = DateTime.Now;

                long cost = 0, sale = 0;
                int stock = 0, minStock = 0;

                long.TryParse(txtCost.Text, out cost);
                long.TryParse(txtPrice.Text, out sale);
                int.TryParse(txtStock.Text, out stock);
                int.TryParse(txtMinStock.Text, out minStock);

                p.CostPrice = cost;
                p.SalePrice = sale;
                p.StockQty = stock;
                p.MinStockQty = minStock;

                string result = _prodService.addProduct(p);

                if (result == "Success")
                {
                    MessageBox.Show("Product added successfully!");
                    this.DialogResult = true; 
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}