using BLL;
using System;
using System.Windows;

namespace FurnitureManagement
{
    public partial class frm_login : Window
    {
        private AccountService account = new AccountService();
        public frm_login()
        {
            InitializeComponent();
        }


        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            txtErrorMessage.Visibility = Visibility.Collapsed;

            try
            {
                string email = txtUsername.Text;
                string password = txtPassword.Password;

                // Default admin account
                bool admin = (email == "admin@gmail.com" && password == "admin");

                var result = account.Login(email, password);
                


                if (admin || result == AccountService.LoginResult.Success)
                {
                    frm_MainSystem mainSystem = new frm_MainSystem(email);
                    mainSystem.Show();
                    this.Close();
                }
                else if (result == AccountService.LoginResult.FirstLogin)
                {
                    MessageBox.Show("This is your first login. Please change your password.");
                    frm_changePassword change = new frm_changePassword(email);
                    change.Show();
                    this.Close();
                }
                else
                {
                    txtErrorMessage.Text = "Invalid email or password.";
                    txtErrorMessage.Visibility = Visibility.Visible;
                }
            }
            catch (ArgumentException ex)
            {
                txtErrorMessage.Text = ex.Message;
                txtErrorMessage.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                txtErrorMessage.Text = "Lỗi: " + ex.Message;
                txtErrorMessage.Visibility = Visibility.Visible;
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}