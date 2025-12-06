using DTO;
using furnitureManagement; // Namespace chứa class Connection
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class SaleRepo
    {
        // Lấy chuỗi kết nối từ class Connection Singleton
        private string _connectionString = Connection.Instance.strCon;

        // Hàm xử lý toàn bộ quy trình: Tạo Sales -> Lưu SaleDetails -> Tạo Invoices
        public string ProcessFullSale(Sales sale, Invoices invoice, List<SaleDetails> saleDetails)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception) { return "Error: Không kết nối được CSDL."; }

                // Bắt đầu Transaction để đảm bảo toàn vẹn dữ liệu
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // ====================================================
                    // BƯỚC 1: TẠO ĐƠN HÀNG (SALES)
                    // ====================================================
                    // Insert vào bảng Sales và lấy ngay SaleID vừa sinh ra
                    string qSale = @"
                        INSERT INTO Sales (CustomerID, EmployeeID, TotalAmount, Note, Status, SaleDate)
                        OUTPUT INSERTED.SaleID
                        VALUES (@Cus, @Emp, @Total, @Note, @Status, @Date)";

                    SqlCommand cmdSale = new SqlCommand(qSale, conn, transaction);
                    cmdSale.Parameters.AddWithValue("@Cus", sale.CustomerID);
                    cmdSale.Parameters.AddWithValue("@Emp", sale.EmployeeID);
                    cmdSale.Parameters.AddWithValue("@Total", sale.TotalAmount);
                    cmdSale.Parameters.AddWithValue("@Note", sale.Note ?? (object)DBNull.Value);
                    cmdSale.Parameters.AddWithValue("@Status", sale.Status); // Thường là 'Completed'
                    cmdSale.Parameters.AddWithValue("@Date", sale.SaleDate);

                    // Lấy SaleID (Ví dụ: SL000001)
                    string newSaleID = (string)cmdSale.ExecuteScalar();

                    if (string.IsNullOrEmpty(newSaleID))
                    {
                        transaction.Rollback();
                        return "Error: Không tạo được mã Đơn hàng (Sales).";
                    }

                    // ====================================================
                    // BƯỚC 2: LƯU CHI TIẾT ĐƠN HÀNG (SALE DETAILS)
                    // ====================================================
                    // Việc Insert vào bảng này sẽ KÍCH HOẠT TRIGGER TRỪ KHO trong SQL
                    string qSaleDetail = @"INSERT INTO SaleDetails (SaleID, ProductID, Quantity, UnitPrice) 
                                           VALUES (@SaleID, @ProdID, @Qty, @Price)";

                    foreach (var item in saleDetails)
                    {
                        SqlCommand cmdSD = new SqlCommand(qSaleDetail, conn, transaction);
                        cmdSD.Parameters.AddWithValue("@SaleID", newSaleID); // Dùng ID vừa lấy ở bước 1
                        cmdSD.Parameters.AddWithValue("@ProdID", item.ProductID);
                        cmdSD.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdSD.Parameters.AddWithValue("@Price", item.UnitPrice);

                        cmdSD.ExecuteNonQuery();
                    }

                    // ====================================================
                    // BƯỚC 3: TẠO HÓA ĐƠN (INVOICES)
                    // ====================================================
                    // Liên kết Hóa đơn với Đơn hàng thông qua SaleID
                    string qInvoice = @"
                        INSERT INTO Invoices (SaleID, CustomerID, EmployeeID, TotalAmount, AmountPaid, ChangeAmount, Note, Status, CreatedAt)
                        OUTPUT INSERTED.InvoiceID
                        VALUES (@SaleID, @Cus, @Emp, @Total, @Paid, @Change, @Note, @Status, @Date)";

                    SqlCommand cmdInv = new SqlCommand(qInvoice, conn, transaction);
                    cmdInv.Parameters.AddWithValue("@SaleID", newSaleID); // <-- LIÊN KẾT QUAN TRỌNG
                    cmdInv.Parameters.AddWithValue("@Cus", invoice.CustomerID);
                    cmdInv.Parameters.AddWithValue("@Emp", invoice.EmployeeID);
                    cmdInv.Parameters.AddWithValue("@Total", invoice.TotalAmount);
                    cmdInv.Parameters.AddWithValue("@Paid", invoice.AmountPaid);
                    cmdInv.Parameters.AddWithValue("@Change", invoice.ChangeAmount);
                    cmdInv.Parameters.AddWithValue("@Note", invoice.Note ?? (object)DBNull.Value);
                    cmdInv.Parameters.AddWithValue("@Status", invoice.Status); // Thường là 'Paid'
                    cmdInv.Parameters.AddWithValue("@Date", invoice.CreatedAt);

                    // Lấy InvoiceID (Ví dụ: IN000001)
                    string newInvoiceID = (string)cmdInv.ExecuteScalar();

                    if (string.IsNullOrEmpty(newInvoiceID))
                    {
                        transaction.Rollback();
                        return "Error: Không tạo được mã Hóa đơn (Invoices).";
                    }

                    // ====================================================
                    // BƯỚC 4: HOÀN TẤT
                    // ====================================================
                    transaction.Commit();

                    // Trả về InvoiceID để GUI hiển thị lên màn hình chi tiết
                    return newInvoiceID;
                }
                catch (Exception ex)
                {
                    // Nếu có bất kỳ lỗi nào (kể cả lỗi Trigger trừ kho không đủ hàng)
                    // Hệ thống sẽ Rollback toàn bộ, không lưu Sales cũng không lưu Invoices
                    try { transaction.Rollback(); } catch { }
                    return "Error: " + ex.Message;
                }
            }
        }
    }
}