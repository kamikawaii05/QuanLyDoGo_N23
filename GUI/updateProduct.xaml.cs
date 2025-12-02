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
    public partial class updateProduct : Window
    {
        private readonly ProductService _prodService = new ProductService();
        private readonly CategoryService _catService = new CategoryService();

        private Products _currentProd;

        private string _newImagePath = "";

        public updateProduct(Products p)
        {
            InitializeComponent();
            _currentProd = p; 

            LoadCategories();    
            LoadDataToForm(); 
            txtName.Focus();
        }

        private void LoadCategories()
        {
            try
            {
                DataTable dt = _catService.GetAllCategories();
                cbCategory.ItemsSource = dt.DefaultView;
                cbCategory.DisplayMemberPath = "CategoryName";
                cbCategory.SelectedValuePath = "CategoryID";
            }
            catch { }
        }

        private void LoadDataToForm()
        {
            if (_currentProd == null) return;

            txtName.Text = _currentProd.ProductName;
            txtDesc.Text = _currentProd.Description;
            txtCost.Text = _currentProd.CostPrice.ToString();
            txtPrice.Text = _currentProd.SalePrice.ToString();
            txtStock.Text = _currentProd.StockQty.ToString();
            txtMinStock.Text = _currentProd.MinStockQty.ToString();

            cbCategory.SelectedValue = _currentProd.CategoryID;

            if (!string.IsNullOrEmpty(_currentProd.ImagePath))
            {
                imgPreview.Source = new BitmapImage(new Uri(_currentProd.ImagePath));
                _newImagePath = _currentProd.ImagePath;
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Please enter name!"); return; }
            if (cbCategory.SelectedValue == null) { MessageBox.Show("Please select a category!"); return; }

            try
            {
                _currentProd.ProductName = txtName.Text.Trim();
                _currentProd.CategoryID = (int)cbCategory.SelectedValue;
                _currentProd.Description = txtDesc.Text.Trim();
                _currentProd.ImagePath = _newImagePath; 

                long.TryParse(txtCost.Text, out long cost); _currentProd.CostPrice = cost;
                long.TryParse(txtPrice.Text, out long price); _currentProd.SalePrice = price;
                int.TryParse(txtStock.Text, out int stock); _currentProd.StockQty = stock;
                int.TryParse(txtMinStock.Text, out int min); _currentProd.MinStockQty = min;

                string result = _prodService.updateProduct(_currentProd);

                if (result == "Success")
                {
                    MessageBox.Show("Updated successfully!");
                    this.DialogResult = true;
                    this.Close();
                }
                else MessageBox.Show(result, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpload_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image files (*.png;*.jpg)|*.png;*.jpg";
            if (dlg.ShowDialog() == true)
            {
                imgPreview.Source = new BitmapImage(new Uri(dlg.FileName));
                _newImagePath = dlg.FileName; 
            }
        }

        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) { this.Close(); }
    }
}