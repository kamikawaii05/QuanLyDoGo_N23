using BLL;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Windows;

namespace FurnitureManagement
{
    public partial class addUser : Window
    {
        private readonly RoleService _roleService = new RoleService();
        private readonly AccountService _userService = new AccountService();

        public addUser()
        {
            InitializeComponent();
            LoadRole();
            txtFullName.Focus();
        }

        private void LoadRole()
        {
            try
            {
                DataTable dt = _roleService.GetRole();
                cbRole.ItemsSource = dt.DefaultView;
                cbRole.DisplayMemberPath = "RoleName";
                cbRole.SelectedValuePath = "RoleID";
                if (cbRole.Items.Count > 0) cbRole.SelectedIndex = 0;
            }
            catch { }
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Please enter full name!"); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { MessageBox.Show("Please enter email!"); return; }
            if (string.IsNullOrWhiteSpace(txtPhone.Text)) { MessageBox.Show("Please enter Phonenumber!"); return; }

            if (cbRole.SelectedValue == null) { MessageBox.Show("Please select role!"); return; }

            try
            {
                Users u = new Users();
                u.FullName = txtFullName.Text.Trim();
                u.Email = txtEmail.Text.Trim();
                u.Phone = txtPhone.Text.Trim();
                u.RoleID = (int)cbRole.SelectedValue;

                string result = _userService.CreateAccount(u);
                if (result.StartsWith("Error") || result == "Email already exists!")
                {
                    MessageBox.Show(result, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Account created successfully!\n\n" +
                                    $"The system is automatically sending the password to your email: {u.Email}\n" +
                                    $"Password: {result}",
                                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("System Error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}