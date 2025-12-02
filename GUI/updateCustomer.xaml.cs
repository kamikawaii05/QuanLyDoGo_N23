using BLL;
using FurnitureManagement.DTO;
using System;
using System.Windows;


namespace FurnitureManagement
{
    /// <summary>
    /// Interaction logic for updateCustomer.xaml
    /// </summary>
    public partial class updateCustomer : Window
    {
        private readonly CustomerService _cusService = new CustomerService();
        private Customers _currentCustomer;
        public updateCustomer(Customers cus)
        {
            InitializeComponent();
            _currentCustomer = cus; 
            LoadDataToForm();
        }

        private void LoadDataToForm()
        {
            if (_currentCustomer != null)
            {
                txtName.Text = _currentCustomer.FullName;
                txtEmail.Text = _currentCustomer.Email;
                txtPhone.Text = _currentCustomer.Phone;
                txtAddress.Text = _currentCustomer.Address;
                txtNote.Text = _currentCustomer.Note;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter data!");
                return;
            }

            try
            {
                _currentCustomer.FullName = txtName.Text.Trim();
                _currentCustomer.Email = txtEmail.Text.Trim();
                _currentCustomer.Phone = txtPhone.Text.Trim();
                _currentCustomer.Address = txtAddress.Text.Trim();
                _currentCustomer.Note = txtNote.Text.Trim();
                string result = _cusService.updateCus(_currentCustomer);

                if (result == "Success")
                {
                    MessageBox.Show("Updated successfully!");
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result, "Error: ", MessageBoxButton.OK, MessageBoxImage.Error);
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
