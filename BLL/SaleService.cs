using DTO;
using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;

namespace FurnitureManagement.BLL
{
    public class SaleService
    {
        private SaleRepo _saleRepo = new SaleRepo();
        private ProductRepo _prodRepo = new ProductRepo();
        private CustomerRepo _cusRepo = new CustomerRepo();

        // Các hàm lấy dữ liệu phụ trợ
        public DataTable GetAllProducts() => _prodRepo.GetAllProducts();
        public DataTable SearchProduct(string keyword) => _prodRepo.SearchProducts(keyword);
        public DataTable GetAllCustomers() => _cusRepo.getAllCus();

        // --- HÀM XỬ LÝ THANH TOÁN TOÀN DIỆN (NEW) ---
        // Nhận vào các thông tin cơ bản: Khách, Nhân viên, Tiền, Ghi chú, Giỏ hàng
        public string ProcessCheckout(string cusId, string empId, long total, long paid, string note, ObservableCollection<CartItem> cartItems)
        {
            // 1. Kiểm tra dữ liệu đầu vào (Validation)
            if (cartItems.Count == 0) return "Error: Giỏ hàng trống!";
            if (string.IsNullOrEmpty(cusId)) return "Error: Vui lòng chọn khách hàng!";
            if (paid < total) return "Error: Số tiền khách đưa không đủ!";

            try
            {
                // 2. Tạo đối tượng SALES (Quản lý đơn hàng & Kho)
                Sales sale = new Sales
                {
                    CustomerID = cusId,
                    EmployeeID = empId,
                    TotalAmount = total,
                    Note = note,
                    Status = "Completed", // Đơn hàng hoàn tất
                    SaleDate = DateTime.Now
                };

                // 3. Tạo đối tượng INVOICES (Quản lý thu chi/Tiền)
                Invoices invoice = new Invoices
                {
                    CustomerID = cusId,
                    EmployeeID = empId,
                    TotalAmount = total,
                    AmountPaid = paid,
                    ChangeAmount = paid - total,
                    Note = note,
                    Status = "Paid",      // Đã thanh toán
                    CreatedAt = DateTime.Now
                };

                // 4. Chuyển đổi Giỏ hàng (CartItem) -> Chi tiết đơn hàng (SaleDetails)
                List<SaleDetails> details = cartItems.Select(item => new SaleDetails
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                }).ToList();

                // 5. Gọi xuống DAL để thực hiện Transaction (Tạo Sale -> Tạo Invoice -> Trừ Kho)
                // Hàm ProcessFullSale trả về InvoiceID (ví dụ "IN000001")
                return _saleRepo.ProcessFullSale(sale, invoice, details);
            }
            catch (System.Exception ex)
            {
                return "Error: Lỗi hệ thống BLL - " + ex.Message;
            }
        }
    }
}