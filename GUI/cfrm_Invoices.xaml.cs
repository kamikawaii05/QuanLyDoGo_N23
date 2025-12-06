    using FurnitureManagement.BLL;
    using FurnitureManagement.DTO;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Data;

    namespace FurnitureManagement
    {
        public partial class cfrm_Invoices : UserControl
        {
            private SaleService _saleService = new SaleService();
            private InvoiceService inS = new InvoiceService();
            private ICollectionView _view;

            public cfrm_Invoices()
            {
                InitializeComponent();
                LoadData();
            }

            private void LoadData()
            {
                try
                {
                    // Load dữ liệu ban đầu
                    var listInvoices = inS.GetAllInvoices();
                    _view = CollectionViewSource.GetDefaultView(listInvoices);
                    InvoiceGrid.ItemsSource = _view;
            }
            catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
                }
            }

            private void ApplyFilter()
            {
                if (_view == null) return;

                DateTime? fromDate = dpFromDate.SelectedDate?.Date;
                DateTime? toDate = dpToDate.SelectedDate?.Date;
                string keyword = txtSearchInvoice.Text.Trim();
                if (fromDate.HasValue && toDate.HasValue)
                {
                    if (fromDate.Value > toDate.Value)
                    {
                        MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                                        "Lỗi nhập liệu",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Warning);
                        return; 
                    }
                }
                _view.Filter = (item) =>
                {
                    var invoice = item as Invoices;
                    if (invoice == null) return false;

                    if (fromDate.HasValue && invoice.CreatedAt.Date < fromDate.Value) return false;
                    if (toDate.HasValue && invoice.CreatedAt.Date > toDate.Value) return false;

                    if (!string.IsNullOrEmpty(keyword))
                    {
                        if (string.IsNullOrEmpty(invoice.InvoiceID)) return false;

                        
                        bool notInID = invoice.InvoiceID.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0;

                        bool notInName = true;
                        if (!string.IsNullOrEmpty(invoice.CustomerName))
                        {
                            notInName = invoice.CustomerName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0;
                        }

                        if (notInID && notInName)
                        {
                            return false;
                        }
                    }

                    return true;
                };

                _view.Refresh();
            }
            private void txtSearchInvoice_TextChanged(object sender, TextChangedEventArgs e)
            {
                ApplyFilter();
            }

            private void dpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
            {
                ApplyFilter();
            }

            private void btnFilter_Click(object sender, RoutedEventArgs e)
            {
                ApplyFilter();
            }
            private void btnNewSale_Click(object sender, RoutedEventArgs e)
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

            private void btnView_Click(object sender, RoutedEventArgs e)
            {
                var invoice = (sender as Button)?.DataContext as Invoices;

                if (invoice != null)
                {
                    // 2. Lấy ID Hóa đơn
                    string invoiceID = invoice.InvoiceID;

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
                        mainSystem._navigationManager.NavigateTo<cfrm_InvoiceDetail>("InvoiceDetail");
                    }
                    else
                    {
                        MessageBox.Show("Không thể thực hiện điều hướng.");
                    }
                }
        
            }
            private void btnPrint_Click(object sender, RoutedEventArgs e)
            {
                var invoice = (sender as Button)?.DataContext as Invoices;
                if (invoice != null) MessageBox.Show($"In hóa đơn: {invoice.InvoiceID}");
            }
        }
    }