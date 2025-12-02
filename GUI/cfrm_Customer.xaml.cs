using BLL;
using FurnitureManagement.DTO;
using System.Windows;
using System.Windows.Controls;
using System.Data;

namespace FurnitureManagement
{
    /// <summary>
    /// Interaction logic for cfrm_Customer.xaml
    /// </summary>
    public partial class cfrm_Customer : UserControl
    {
        CustomerService cus = new CustomerService();
        public cfrm_Customer()
        {
            InitializeComponent();
            Load();

        }
        public void Load()
        {
            cusTable.ItemsSource = cus.getListCus().DefaultView;
        }

    private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            DataRowView row = btn.DataContext as DataRowView;

            if (row != null)
            {
                Customers selectedCus = new Customers();
                selectedCus.CustomerID = row["CustomerID"].ToString();

                selectedCus.FullName = row["FullName"].ToString();
                selectedCus.Email = row["Email"].ToString();
                selectedCus.Phone = row["Phone"].ToString();
                selectedCus.Address = row["Address"].ToString();
                selectedCus.Note = row["Note"].ToString();

                updateCustomer updateScreen = new updateCustomer(selectedCus);

                if (updateScreen.ShowDialog() == true)
                {
                    Load(); 
                }
            }
        }

        private void btnEDelete_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            DataRowView row = btn.DataContext as DataRowView;
            if (row != null)
            {
                string customerId = row["CustomerID"].ToString();
                MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    string deleteResult = cus.delete(customerId);
                    if (deleteResult == "Success")
                    {
                        MessageBox.Show("Customer deleted successfully.");
                        Load(); 
                    }
                    else
                    {
                        MessageBox.Show(deleteResult, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void addNewCustomer(object sender, RoutedEventArgs e)
        {
            addCustomer popup = new addCustomer();
            if(popup.ShowDialog() == true)
            {
                Load();
            }
        }


    }
}
