using BLL;
using FurnitureManagement.DTO;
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

namespace FurnitureManagement
{
    /// <summary>
    /// Interaction logic for addCustomer.xaml
    /// </summary>
    public partial class addCustomer : Window
    {
        private readonly CustomerService _cusService = new CustomerService();
        public addCustomer()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }

            try
            {
                Customers newCus = new Customers();
                newCus.FullName = txtName.Text.Trim();
                newCus.Email = txtEmail.Text.Trim();
                newCus.Phone = txtPhone.Text.Trim();
                newCus.Address = txtAddress.Text.Trim();
                newCus.Note = txtNote.Text.Trim();

                string result = _cusService.createCus(newCus);

                if (result == "Success")
                {
                    MessageBox.Show("Added customer successfully!");

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Please try again!");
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
