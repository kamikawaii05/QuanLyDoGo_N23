using BLL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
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
                MessageBox.Show("Please enter customer name!");
                txtName.Focus();
                return;
            }
            

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter customer phonenumber!");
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
