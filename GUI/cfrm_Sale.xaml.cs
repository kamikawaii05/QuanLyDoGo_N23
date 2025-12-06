using BLL;
using FurnitureManagement.BLL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FurnitureManagement
{
    public partial class cfrm_Sale : UserControl
    {
        private SaleService _saleService = new SaleService();
        private AccountService u = new AccountService();  
        private ProductService _prodService = new ProductService();
        private DataView _productView;


        private ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();
        private DataRowView _selectedProduct;
        private bool _suppressTextChanged = false;

        public cfrm_Sale()
        {
            InitializeComponent();
            dgCart.ItemsSource = _cartItems;
            Load();
        }

        private void Load()
        {
            try
            {
                DataTable dt = _prodService.GetProductList();
                _productView = dt.DefaultView;

                DataTable dtCus = _saleService.GetAllCustomers();

                cbCustomer.ItemsSource = dtCus.DefaultView;
                cbCustomer.DisplayMemberPath = "FullName";
                cbCustomer.SelectedValuePath = "CustomerID";

                cbCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message);
            }
        }

        private void txtProductSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string key = txtProductSearch.Text.Trim();
                if (string.IsNullOrEmpty(key) || _suppressTextChanged)
                {
                    popupSearch.IsOpen = false;
                    _selectedProduct = null;
                    return;
                }
                if (lbSuggestions != null)
                {
                    _productView.RowFilter = $"ProductName LIKE '%{key}%' OR ID LIKE '%{key}%'";
                    lbSuggestions.ItemsSource = _productView;
                    popupSearch.IsOpen = (lbSuggestions.Items.Count > 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message);
            }
        }

        private void lbSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSuggestions.SelectedItem is DataRowView row)
            {
                _selectedProduct = row;
                txtProductSearch.Text = row["ProductName"].ToString();
                txtPrice.Text = string.Format("{0:N0}", row["SalePrice"]);
                popupSearch.IsOpen = false;
                txtQuantity.Focus();
                txtQuantity.SelectAll();
            }
        }

        private void txtProductSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down && popupSearch.IsOpen) lbSuggestions.Focus();
            else if (e.Key == Key.Enter && popupSearch.IsOpen && lbSuggestions.Items.Count > 0) lbSuggestions.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null) { MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo"); return; }
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0) { MessageBox.Show("Số lượng không hợp lệ!", "Cảnh báo"); txtQuantity.Focus(); return; }

            try
            {
                string id = _selectedProduct["ID"].ToString();
                string name = _selectedProduct["ProductName"].ToString();
                long price = Convert.ToInt64(_selectedProduct["SalePrice"]);
                int stock = Convert.ToInt32(_selectedProduct["StockQty"]);

                if (qty > stock) { MessageBox.Show($"Tồn kho không đủ! (Chỉ còn {stock})", "Cảnh báo"); return; }

                var existingItem = _cartItems.FirstOrDefault(x => x.ProductID == id);
                if (existingItem != null)
                {
                    if (existingItem.Quantity + qty > stock) { MessageBox.Show("Tổng số lượng vượt quá tồn kho!", "Cảnh báo"); return; }
                    existingItem.Quantity += qty;
                }
                else
                {
                    _cartItems.Add(new CartItem() { ProductID = id, ProductName = name, Price = price, Quantity = qty, Stock = stock });
                }
                RefreshCartGrid();
                txtProductSearch.Clear();
                txtQuantity.Text = "0";
                txtPrice.Text = "0";
                _selectedProduct = null;
                txtProductSearch.Focus();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi"); }
        }

        private void RefreshCartGrid()
        {
            long total = _cartItems.Sum(x => x.LineTotal);
            lblSubTotal.Text = $"{total:N0} đ";
            lblTotal.Text = $"{total:N0} đ";
            txtFinalTotal.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).DataContext is CartItem item) { _cartItems.Remove(item); RefreshCartGrid(); }
        }

        private void txtAmountPaid_TextChanged(object sender, TextChangedEventArgs e) { CalculateChange(); }

        private void CalculateChange()
        {
            if (txtAmountPaid == null || txtChange == null || _cartItems == null) return;

            try
            {
                long total = _cartItems.Sum(x => x.LineTotal);
                long paid = 0;

                // Kiểm tra chuỗi rỗng trước khi xử lý
                if (!string.IsNullOrEmpty(txtAmountPaid.Text))
                {
                    long.TryParse(txtAmountPaid.Text.Replace(",", "").Replace(".", ""), out paid);
                }

                long change = paid - total;
                if (change < 0)
                {

                    txtChange.Text = "0 đ";

                    txtChange.Foreground = System.Windows.Media.Brushes.Red; // Đổi màu đỏ cho dễ nhìn

                }



                else
                {
                    txtChange.Text = $"{change:N0} đ";
                    txtChange.Foreground = System.Windows.Media.Brushes.Black;
                }
            }
            catch
            {
                // Bỏ qua lỗi nếu có vấn đề format lúc gõ
            }
        }

        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            e.Handled = new Regex("[^0-9]+").IsMatch(e.Text);
        }

        private void btnCheckout_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra điều kiện (Validation)
            if (_cartItems.Count == 0) { MessageBox.Show("Giỏ hàng trống!"); return; }
            if (cbCustomer.SelectedValue == null) { MessageBox.Show("Chưa chọn khách hàng!"); return; }

            try
            {
                // --- BƯỚC 1: THU THẬP DỮ LIỆU TỪ MÀN HÌNH (GOM DATA) ---

                // a. Lấy ID Khách hàng (cho bảng Sales và Invoices)
                string cusID = cbCustomer.SelectedValue.ToString();

                // b. Lấy ID Nhân viên (Ví dụ từ UserSession nếu có, ở đây đang hardcode)

                string empID = "US000001";

                // c. Lấy Tổng tiền từ danh sách sản phẩm
                long total = _cartItems.Sum(x => x.LineTotal);

                // d. Lấy Tiền khách trả từ TextBox (Xử lý chuỗi)
                long paid = 0;
                long.TryParse(txtAmountPaid.Text.Replace(",", "").Replace(".", ""), out paid);

                // e. Lấy Ghi chú
                string note = txtNote.Text;

                // Validate Tiền trả
                if (paid < total) { MessageBox.Show("Khách đưa chưa đủ tiền!"); return; }

                // 2. Hộp thoại xác nhận
                var resultConfirm = MessageBox.Show(
                    $"Xác nhận thanh toán đơn hàng {total:N0} đ?",
                    "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (resultConfirm != MessageBoxResult.Yes) return;

                // --- BƯỚC 2: GỬI DỮ LIỆU XUỐNG SERVICE (BLL) ---
                // Gọi hàm ProcessCheckout để BLL tự tạo đối tượng Sales và Invoices
                string result = _saleService.ProcessCheckout(cusID, empID, total, paid, note, _cartItems);

                // --- BƯỚC 3: XỬ LÝ KẾT QUẢ TRẢ VỀ ---
                if (result.StartsWith("Error"))
                {
                    MessageBox.Show(result, "Lỗi thanh toán", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    // result lúc này là Mã Hóa Đơn mới (ví dụ: IN00005)
                    NavigateToInvoiceDetail(result);

                    // Reset Form để bán đơn mới
                    _cartItems.Clear();
                    RefreshCartGrid();
                    txtAmountPaid.Text = "0";
                    txtNote.Clear();
                    cbCustomer.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ngoại lệ: " + ex.Message);
            }
        }

        private void NavigateToInvoiceDetail(string invoiceID)
        {
            frm_MainSystem mainSystem = null;
            foreach (Window window in Application.Current.Windows)
            {
                if (window is frm_MainSystem)
                {
                    mainSystem = window as frm_MainSystem;
                    break;
                }
            }

            if (mainSystem != null && mainSystem._navigationManager != null)
            {
                mainSystem._navigationManager.NavigateTo<cfrm_Sale>("New Sale");
            }
            else
            {
                MessageBox.Show("Không thể thực hiện điều hướng.");
            }
        }

        private void btnNewCustomer_Click(object sender, RoutedEventArgs e)
        {
            addCustomer customerPopup = new addCustomer();
            if (customerPopup.ShowDialog() == true) { Load(); MessageBox.Show("Đã thêm khách hàng!", "Thông báo"); }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (_cartItems.Count > 0 && MessageBox.Show("Hủy đơn hàng?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _cartItems.Clear(); RefreshCartGrid(); txtAmountPaid.Text = "0"; txtChange.Text = "0"; txtNote.Clear(); cbCustomer.SelectedIndex = -1;
            }
        }

        private void cbCustomer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnCheckout.IsEnabled = (cbCustomer.SelectedValue != null);
        }
    }
}