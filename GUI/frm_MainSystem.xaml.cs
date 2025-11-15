using BLL;
using System.Windows;
using System.Windows.Controls;

namespace FurnitureManagement
{
    public partial class frm_MainSystem : Window
    {
        private readonly NavigationManager _navigationManager;
        private readonly AccountService _account;
        public frm_MainSystem(string email)
        {
            InitializeComponent();
            _account = new AccountService();
            _navigationManager = new NavigationManager(MainContentArea, PageTitle, name); 
            _navigationManager.NavigateTo<cfrm_Homepage>("Homepage");
            string username = _account.createUsernameByEmail(email);
            _navigationManager.setUsername(username);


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
            _navigationManager.NavigateTo<cfrm_Homepage>("Homepage");
        }

        private void NewSaleButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Sale>("New Sale");
        }

        private void InvoicesButton_Click(object sender, RoutedEventArgs e)
        {
            // _navigationManager.NavigateTo<cfrm_Invoices>("Invoices");
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            //_navigationManager.NavigateTo<cfrm_Products>("Products");
        }

        private void CustomersButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Customer>("Customer");
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            _navigationManager.NavigateTo<cfrm_Report>("Report");
        }

        private void EmailLogsButton_Click(object sender, RoutedEventArgs e)
        {
            // _navigationManager.NavigateTo<cfrm_EmailLogs>("Email logs");
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            // _navigationManager.NavigateTo<cfrm_Users>("Users");
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void profileButton_Click(object sender, RoutedEventArgs e)
        {
            //_navigationManager.NavigateTo<cfrm_profile>("Profile");
            MessageBox.Show("Chức năng đang được phát triển!");
        }
    }
}