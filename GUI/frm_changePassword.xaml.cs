using BLL;
using System;
using System.Windows;


namespace FurnitureManagement
{
    /// <summary>
    /// Interaction logic for frm_signup.xaml
    /// </summary>
    public partial class frm_changePassword : Window
    {
        private string _currentUserEmail;
        private AccountService account = new AccountService();
        public frm_changePassword(string email)
        {
            InitializeComponent();
            _currentUserEmail = email;
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string newPassword = txtNewPassword.Password;
                string confirmPassword = txtConfirmPassword.Password;
                if (string.IsNullOrWhiteSpace(newPassword))
                    throw new ArgumentException("Please enter a new password!");
                if (newPassword.Length < 6)
                    throw new ArgumentException("Password must be at least 6 characters long!");
                if (newPassword != confirmPassword)
                    throw new ArgumentException("Passwords do not match!");
                bool isUpdated = account.SetNewPassword(_currentUserEmail, newPassword);

                if (isUpdated)
                {
                    MessageBox.Show("Password updated successfully. Please log in with your new password.");
                    frm_login loginForm = new frm_login();
                    loginForm.Show();
                    this.Close();
                }
                else
                {
                    throw new Exception("Failed to update password. Please try again.");
                }
            }
            catch (ArgumentException ex)
            {
                txtErrorMessage.Text = ex.Message;
                txtErrorMessage.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                txtErrorMessage.Text = "Error: " + ex.Message;
                txtErrorMessage.Visibility = Visibility.Visible;
            }
        }
    }
}
