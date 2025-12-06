using BLL;
using FurnitureManagement.DTO;
using System.Windows;
using System.Windows.Controls;

namespace FurnitureManagement
{
    public partial class frm_MainSystem : Window
    {
        public NavigationManager _navigationManager { get; set; }
        private readonly AccountService _account;
        private Users u;
        public frm_MainSystem(string email)
        {
            InitializeComponent();
            _account = new AccountService();
            _navigationManager = new NavigationManager(MainContentArea, PageTitle, name); 
            string username = _account.createUsernameByEmail(email);
            _navigationManager.setUsername(username);
            if (email == "admin@gmail.com")
            {
                u = new Users();
                u.UserID = "ADMIN_HARDCODE";
                u.FullName = "System";
                u.Email = email;
                u.RoleID = 1; 
            }
            else
            {
                u = _account.getUserByEmail(email);
            }
            OpenHomepage();
            ApplyAuthorization();

        }

        private void ApplyAuthorization()
        {
            if (u == null) return;
            if (u.RoleID == 2)
            {
                user.Visibility = Visibility.Collapsed;   
                report.Visibility = Visibility.Collapsed; 
            }
        }
        public void OpenHomepage()
        {
            int roleId = (u != null) ? u.RoleID : 0;
            MainContentArea.Children.Clear();
            MainContentArea.Children.Add(new cfrm_Homepage(roleId));
            PageTitle.Text = "Dashboard";
        }
        public void OpenProductsPage()
        {
            int roleId = (u != null) ? u.RoleID : 0;
            var productScreen = new cfrm_Products(roleId);

            MainContentArea.Children.Clear();
            MainContentArea.Children.Add(productScreen);
            PageTitle.Text = "Products";
        }

        private void HamburgerButton_Click(object sender, RoutedEventArgs e)
        {
            if (SidebarColumn.Width == new GridLength(300))
            {
                SidebarColumn.Width = new GridLength(0);
            }
            else
            {
                SidebarColumn.Width = new GridLength(300);
            }
        }


        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            int roleId = (u != null) ? u.RoleID : 0;
            MainContentArea.Children.Clear();
            MainContentArea.Children.Add(new cfrm_Homepage(roleId));
            PageTitle.Text = "Dashboard";
        }

        private void NewSaleButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Sale>("New Sale");
        }

        private void InvoicesButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Invoices>("Invoices");
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            OpenProductsPage();
        }

        private void CustomersButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Customer>("Customer");
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Report>("Report");
        }


        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Users>("Users");
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            frm_login loginWindow = new frm_login();
            loginWindow.Show();
            this.Close();
        }
        private void profileButton_Click(object sender, RoutedEventArgs e)
        {
            var profilePage = new cfrm_profile(u.Email);

            MainContentArea.Children.Clear();
            MainContentArea.Children.Add(profilePage);
            PageTitle.Text = "My Profile";
        }
    }
}