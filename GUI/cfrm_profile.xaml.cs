using BLL;
using FurnitureManagement.DTO;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FurnitureManagement
{
    public partial class cfrm_profile : UserControl
    {
        private AccountService _accountService = new AccountService();
        private string _currentUserEmail;

        public cfrm_profile(string email)
        {
            InitializeComponent();
            _currentUserEmail = email;
            LoadProfileData();
        }

        private void LoadProfileData()
        {
            try
            {
                Users user = _accountService.getUserByEmail(_currentUserEmail);

                if (user != null)
                {
                    txtUsername.Text = _accountService.createUsernameByEmail(user.Email);

                    txtFullName.Text = user.FullName;
                    txtEmail.Text = user.Email;
                    txtRole.Text = user.RoleName;

                   

                    lblUserID.Text = user.UserID;
                    lblCreated.Text = user.CreatedAt.ToString("dd/MM/yyyy");

                    if (user.LastLogin.HasValue)
                        lblLastLogin.Text = user.LastLogin.Value.ToString("dd/MM/yyyy");
                    else
                        lblLastLogin.Text = "Never";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}