using BLL;
using FurnitureManagement.BLL;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;


namespace FurnitureManagement
{
    public partial class cfrm_Users : UserControl
    {
        private AccountService _user = new AccountService();

        public cfrm_Users()
        {
            InitializeComponent();

            LoadData();
        }

        private void LoadData()
        {
            userTable.ItemsSource = _user.getUserList().DefaultView;
        }

        private void addUser_Click(object sender, RoutedEventArgs e)
        {
            addUser popup = new addUser();
            if (popup.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            DataRowView row = btn.DataContext as DataRowView;

            if (row != null)
            {
                Users u = new Users();
                u.UserID = row["UserID"].ToString();
                u.FullName = row["FullName"].ToString();
                u.Email = row["Email"].ToString();
                u.Phone = row["Phone"].ToString();

                if (row["RoleID"] != DBNull.Value) u.RoleID = Convert.ToInt32(row["RoleID"]);
                if (row["IsActive"] != DBNull.Value) u.IsActive = Convert.ToBoolean(row["IsActive"]);
                if (row["IsLocked"] != DBNull.Value) u.IsLocked = Convert.ToBoolean(row["IsLocked"]);

                updateUser form = new updateUser(u);
                if (form.ShowDialog() == true)
                {
                    LoadData(); 
                }
            }
        }


        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            DataRowView row = btn.DataContext as DataRowView;

            if (row != null)
            {
                string userId = row["UserID"].ToString();
                string fullName = row["FullName"].ToString();

                var result = MessageBox.Show($"Are you sure you want to delete user '{fullName}'?\nThis action cannot be undone.",
                                             "Confirm Delete",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        string msg = _user.delete(userId);

                        if (msg == "Success")
                        {
                            MessageBox.Show("User deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("System Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            DataRowView row = btn.DataContext as DataRowView;

            if (row != null)
            {
                string userId = row["UserID"].ToString();
                string fullName = row["FullName"].ToString();

                bool isLocked = row["IsLocked"] != DBNull.Value && Convert.ToBoolean(row["IsLocked"]);

                string message = isLocked
                    ? $"Are you sure you want to UNLOCK user '{fullName}'?"
                    : $"Are you sure you want to LOCK user '{fullName}'?\n(They will not be able to log in)";

                if (MessageBox.Show(message, "Confirm Action", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    string result = _user.ToggleLock(userId, isLocked);

                    if (result != "Error")
                    {
                        MessageBox.Show(result == "Locked"
                            ? "Account locked successfully!"
                            : "Account unlocked successfully!");

                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("An error occurred!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

    }
}