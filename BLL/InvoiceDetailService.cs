using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace FurnitureManagement.BLL
{
    public class InvoiceDetailService
    {
        // Giả sử bạn đang dùng InvoiceRepo (DAL) để lấy data thô
        private readonly InvoiceDetailRepo _repoDetail = new InvoiceDetailRepo();
        private readonly ProductRepo _productRepo = new ProductRepo();

        /// <summary>
        /// Lấy danh sách chi tiết hóa đơn, bổ sung thêm thông tin tính toán và hiển thị (RowNumber, TotalPrice).
        /// </summary>
        // SỬA KIỂU TRẢ VỀ: Đảm bảo trả về DTO hiển thị (InvoiceItemDTO)
        //public List<InvoiceItem> GetDisplayDetails(string invoiceID)
        //{
        //    if (string.IsNullOrWhiteSpace(invoiceID))
        //        return new List<InvoiceItem>();

        //    try
        //    {
        //        // 1. Lấy data thô (InvoiceDetail) từ DAL
        //        var rawDetails = _repoDetail.GetDetailsByInvoiceID(invoiceID);

        //        // 2. Lấy cache (hoặc tất cả) sản phẩm để JOIN tên sản phẩm tại BLL
        //        DataTable dtProducts = _productRepo.GetAllProducts();

        //        // 3. Build DTO hiển thị (InvoiceItemDTO)
        //        var result = new List<InvoiceItem>();
        //        int stt = 1;

        //        foreach (var item in rawDetails)
        //        {
        //            // Lấy tên sản phẩm bằng LINQ trên DataTable
        //            DataRow productRow = dtProducts.AsEnumerable()
        //                                .FirstOrDefault(row => row.Field<string>("ProductID") == item.ProductID);

        //            // SỬA LỖI: Khởi tạo DTO hiển thị (InvoiceItemDTO)
        //            result.Add(new InvoiceItem
        //            {
        //                RowNumber = stt++, // OK: Thuộc tính này có trong InvoiceItemDTO

        //                ProductName = productRow != null ? productRow.Field<string>("ProductName") : "(Sản phẩm không tồn tại)",

        //                Quantity = item.Quantity,
        //                UnitPrice = item.UnitPrice,

        //                // Tính toán thành tiền
        //                TotalPrice = item.Quantity * item.UnitPrice
        //            });
        //        }

        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Lỗi nghiệp vụ khi lấy chi tiết hóa đơn: " + ex.Message);
        //    }
        //}
    }
}