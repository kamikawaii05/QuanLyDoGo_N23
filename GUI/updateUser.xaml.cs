using BLL;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Windows;

namespace FurnitureManagement
{
    public partial class updateUser : Window
    {
        private readonly RoleService _roleService = new RoleService();
        private readonly AccountService _userService = new AccountService();

        private Users _currentUser;

        public updateUser(Users userToEdit)
        {
            InitializeComponent();
            _currentUser = userToEdit;

            LoadRole();
            LoadDataToForm();
        }

        private void LoadRole()
        {
            try
            {
                DataTable dt = _roleService.GetRole();
                cbRole.ItemsSource = dt.DefaultView;
                cbRole.DisplayMemberPath = "RoleName";
                cbRole.SelectedValuePath = "RoleID";
            }
            catch { }
        }

        private void LoadDataToForm()
        {
            if (_currentUser != null)
            {
                txtFullName.Text = _currentUser.FullName;
                txtEmail.Text = _currentUser.Email;
                txtPhone.Text = _currentUser.Phone;

                cbRole.SelectedValue = _currentUser.RoleID;
            }
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Full name is required!"); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { MessageBox.Show("Email is required!"); return; }
            if (cbRole.SelectedValue == null) { MessageBox.Show("Please select a role!"); return; }

            try
            {
                _currentUser.FullName = txtFullName.Text.Trim();
                _currentUser.Email = txtEmail.Text.Trim();
                _currentUser.Phone = txtPhone.Text.Trim();
                _currentUser.RoleID = (int)cbRole.SelectedValue;

                string result = _userService.update(_currentUser);

                if (result == "Success")
                {
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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