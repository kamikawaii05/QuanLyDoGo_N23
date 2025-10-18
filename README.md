# QuanLyDoGo_N23
CẤU TRÚC DỰ ÁN QUẢN LÝ ĐỒ GỖ THEO MÔ HÌNH 3 LỚP
Mô hình này sẽ chia giải pháp (Solution) thành 4 dự án (Project) riêng biệt:
DTO (Data Transfer Objects): Lớp chứa các đối tượng truyền dữ liệu.
DAL (Data Access Layer): Lớp truy cập dữ liệu (kết nối và truy vấn CSDL).
BLL (Business Logic Layer): Lớp xử lý logic nghiệp vụ.
UI (User Interface): Lớp giao diện người dùng (dự án WinForms chính).

Cấu trúc Solution trong Visual Studio
Đây là cách tổ chức các thư mục và tệp tin trong Solution Explorer:
QuanLyCuaHangDoGo.sln (Tệp Solution)
│
├── 📦 QLCHDoGo.DTO (Project Class Library - Lớp Đối tượng truyền dữ liệu)
│   ├── NguoiDung.cs (User)
│   ├── SanPham.cs (Product)
│   ├── KhachHang.cs (Customer)
│   ├── DonHang.cs (Order)
│   ├── ChiTietDonHang.cs (Order Detail)
│   └── BaoCaoDoanhThu.cs (DTO đặc biệt cho báo cáo)
│
├── 📦 QLCHDoGo.DAL (Project Class Library - Lớp Truy cập dữ liệu)
│   ├── DBConnection.cs (Class quản lý kết nối CSDL)
│   ├── NguoiDungRepository.cs (Truy vấn liên quan đến Người dùng/Tài khoản)
│   ├── SanPhamRepository.cs (Truy vấn liên quan đến Sản phẩm)
│   ├── KhachHangRepository.cs (Truy vấn liên quan đến Khách hàng)
│   └── DonHangRepository.cs (Truy vấn liên quan đến Đơn hàng & Chi tiết ĐH)
│
├── 📦 QLCHDoGo.BLL (Project Class Library - Lớp Nghiệp vụ)
│   ├── TaiKhoanService.cs (Xử lý logic Đăng nhập, Tạo tài khoản, Khóa...)
│   ├── SanPhamService.cs (Xử lý logic Thêm/Sửa/Xóa sản phẩm, ẩn giá gốc...)
│   ├── KhachHangService.cs (Xử lý logic tìm kiếm, tạo khách hàng tự động)
│   ├── GiaoDichService.cs (Xử lý logic thanh toán, tạo đơn hàng)
│   └── BaoCaoService.cs (Xử lý logic tính toán báo cáo, lợi nhuận)
│
└── 📦 QLCHDoGo.UI (Project Windows Forms App - Lớp Giao diện)
    ├── Forms/ (Thư mục chứa các Form)
    │   ├── frmDangNhap.cs (Form Đăng nhập)
    │   ├── frmMain.cs (Form chính của ứng dụng)
    │   ├── frmDoiMatKhauLanDau.cs (Form cho nhân viên mới đổi MK)
    │   ├── frmThongTinCaNhan.cs (Form xem/cập nhật thông tin cá nhân)
    │   ├── Admin/ (Thư mục con cho các form của Admin)
    │   │   ├── frmQuanLyNhanVien.cs (Xem danh sách, khóa/mở nhân viên)
    │   │   ├── frmChiTietNhanVien.cs (Form thêm/cập nhật nhân viên)
    │   │   └── frmQuanLySanPham.cs (Form CRUD sản phẩm của Admin)
    │   ├── NhanVien/ (Thư mục con cho các form của Nhân viên)
    │   │   ├── frmBanHang.cs (Form POS - Giao dịch/Thanh toán chính)
    │   │   ├── frmXemSanPham.cs (Form chỉ xem sản phẩm, không có giá gốc)
    │   │   └── frmLichSuKhachHang.cs (Form xem lịch sử mua hàng của khách)
    │   └── Chung/ (Thư mục con cho các form dùng chung)
    │       └── frmBaoCao.cs (Form xem báo cáo doanh thu)
    │
    ├── TienIch/ (Thư mục chứa các lớp hỗ trợ - Utilities)
    │   ├── GuiEmail.cs (Lớp gửi email thông báo tài khoản mới)
    │   ├── MaHoaMatKhau.cs (Lớp băm (hash) và xác thực mật khẩu)
    │   ├── XuatHoaDonPDF.cs (Lớp tạo file PDF hóa đơn)
    │   └── PhienDangNhap.cs (Lớp static lưu thông tin người dùng đang đăng nhập)
    │
    ├── Program.cs (Tệp khởi động ứng dụng)
    └── App.config (Chứa chuỗi kết nối CSDL - Connection String)



Luồng hoạt động chi tiết của các chức năng
1. Quản lý tài khoản
Tài khoản Admin tích hợp sẵn:
Trong frmDangNhap.cs (UI), khi nhấn nút "Đăng nhập".
UI gọi BLL.TaiKhoanService.DangNhap("admin@gmail.com", "admin").
BLL (TaiKhoanService):
Gọi DAL.NguoiDungRepository.LayTheoEmail("admin@gmail.com").
DAL: Truy vấn CSDL.
BLL: Nếu DAL trả về null (CSDL trống), BLL sẽ tự động tạo một đối tượng NguoiDung (Admin) mới với mật khẩu "admin" đã được băm (dùng TienIch.MaHoaMatKhau.HashPassword), sau đó gọi DAL.NguoiDungRepository.TaoMoi(adminUser).
Nếu DAL trả về user, BLL dùng MaHoaMatKhau.KiemTraMatKhau để so sánh.
UI: Đăng nhập thành công, lưu user vào TienIch.PhienDangNhap.NguoiDungHienTai.
Tạo tài khoản nhân viên (bởi Admin):
Trong frmQuanLyNhanVien.cs (UI), Admin nhấn "Thêm mới", nhập Họ tên, Email.
UI gọi BLL.TaiKhoanService.TaoNhanVien(hoTen, email).
BLL (TaiKhoanService):
Tạo một mật khẩu mặc định (ví dụ: 123456@).
Băm mật khẩu này.
Tạo DTO NguoiDung mới (với Quyen = "NhanVien", DangNhapLanDau = true).
Gọi DAL.NguoiDungRepository.TaoMoi(userMoi).
Nếu DAL tạo thành công, BLL gọi TienIch.GuiEmail.GuiMatKhauMacDinh(email, matKhauMacDinh).
UI: Thông báo tạo thành công.
Đăng nhập lần đầu (Nhân viên):
frmDangNhap.cs (UI) gọi BLL.TaiKhoanService.DangNhap(email, matKhauMacDinh).
BLL trả về DTO NguoiDung có DangNhapLanDau == true.
UI: Kiểm tra cờ này, ẩn frmMain và mở frmDoiMatKhauLanDau.cs.
UI (frmDoiMatKhauLanDau): Nhập mật khẩu mới (không cần mật khẩu cũ).
UI gọi BLL.TaiKhoanService.DatMatKhauMoi(userId, matKhauMoi).
BLL: Băm MK mới, gọi DAL.NguoiDungRepository.CapNhatMatKhau và DAL.NguoiDungRepository.TatCoDangNhapLanDau(userId).
UI: Đóng form, mở frmMain.
Khóa/Mở khóa nhân viên (Admin):
frmQuanLyNhanVien.cs (UI) hiển thị danh sách (lấy từ BLL.TaiKhoanService.LayDanhSachNhanVien()).
Admin nhấn nút "Khóa".
UI gọi BLL.TaiKhoanService.ThayDoiTrangThaiKhoa(userId, true).
BLL gọi DAL.NguoiDungRepository.CapNhatTrangThaiKhoa(userId, true).
2. Quản lý sản phẩm
Admin xem/sửa/xóa (frmQuanLySanPham.cs):
UI: Form load, gọi BLL.SanPhamService.LayDanhSachDayDu().
BLL gọi DAL.SanPhamRepository.LayTatCa().
UI: Hiển thị đầy đủ thông tin (cả GiaNhap).
UI (Admin): Nhấn "Xóa".
UI gọi BLL.SanPhamService.XoaSanPham(maSP).
BLL (SanPhamService):
Gọi DAL.DonHangRepository.KiemTraSanPhamTrongDonHang(maSP).
Nếu kết quả là true (đã có trong đơn hàng), BLL trả về lỗi "Không thể xóa".
Nếu false, BLL gọi DAL.SanPhamRepository.Xoa(maSP).
UI: Hiển thị kết quả.
Nhân viên xem (frmXemSanPham.cs):
UI: Form load, gọi BLL.SanPhamService.LayDanhSachChoNhanVien().
BLL (SanPhamService):
Gọi DAL.SanPhamRepository.LayTatCa().
Logic nghiệp vụ: Lặp qua danh sách DTO SanPham và set sp.GiaNhap = 0 cho tất cả.
Trả về danh sách đã "lọc" giá gốc.
UI: Hiển thị danh sách (không thấy giá gốc).
3. Quản lý khách hàng & Giao dịch (frmBanHang.cs)
Đây là form POS (Point of Sale) chính:
Tìm và thêm sản phẩm:
UI: Nhân viên tìm/chọn sản phẩm, nhập số lượng, nhấn "Thêm vào giỏ".
UI gọi BLL.SanPhamService.LaySanPhamTheoId(maSP) (phiên bản cho nhân viên, không trả giá gốc).
UI: Thêm vào ListView (giỏ hàng), tự động tính toán lại TongTien (logic tính toán này nằm ở UI).
Nhập thông tin khách hàng:
UI: Nhân viên nhập SĐT vào txtSoDienThoai.
UI (sự kiện TextChanged hoặc Leave): Gọi BLL.KhachHangService.TimKhachHangTheoSDT(sdt).
BLL gọi DAL.KhachHangRepository.LayTheoSDT(sdt).
UI:
Nếu BLL trả về KhachHang (khách cũ): Tự động điền txtHoTen và txtDiaChi.
Nếu BLL trả về null (khách mới): txtHoTen và txtDiaChi vẫn trống để nhập mới.
Thanh toán:
UI: Nhân viên nhập "Tiền khách đưa", UI tự tính "Tiền trả lại". Nhấn "Thanh toán".
UI thu thập tất cả dữ liệu:
Tạo DTO KhachHang (từ SĐT, Tên, Địa chỉ).
Tạo List<ChiTietDonHang> (từ ListView giỏ hàng).
Tạo DTO DonHang (với TongTien, TienKhachDua, MaNhanVien từ PhienDangNhap).
UI gọi BLL.GiaoDichService.ThucHienThanhToan(donHangMoi, danhSachChiTiet, khachHangInfo).
BLL (GiaoDichService):
Bắt đầu Transaction CSDL.
Gọi BLL.KhachHangService.LayHoacTaoKhachHang(khachHangInfo):
BLL (KhachHang) gọi DAL.KhachHang.LayTheoSDT().
Nếu null (khách mới), gọi DAL.KhachHang.TaoMoi(khachHangInfo).
Trả về MaKH (mới hoặc cũ).
Gán MaKH vào donHangMoi.MaKhachHang.
Gọi DAL.DonHangRepository.TaoDonHang(donHangMoi) (và lấy về MaDonHang mới tạo).
Lặp qua danhSachChiTiet:
Gán ct.MaDonHang = MaDonHang mới.
Gọi DAL.DonHangRepository.TaoChiTiet(ct).
Gọi DAL.SanPhamRepository.GiamSoLuongTon(ct.MaSP, ct.SoLuong).
Commit Transaction.
UI:
Nếu BLL trả về thành công.
Gọi TienIch.XuatHoaDonPDF.TaoHoaDon(donHangMoi, danhSachChiTiet, khachHangInfo).
Xóa giỏ hàng, reset form cho giao dịch tiếp theo.
4. Báo cáo & Phân tích (frmBaoCao.cs)
UI: Người dùng chọn mốc thời gian (Hôm nay, 7 ngày qua, hoặc khoảng tùy chọn). Nhấn "Xem".
UI gọi BLL.BaoCaoService.TaoBaoCao(tuNgay, denNgay, PhienDangNhap.NguoiDungHienTai.Quyen).
BLL (BaoCaoService):
Gọi DAL.DonHangRepository.LayDonHangTheoKhoangThoiGian(tuNgay, denNgay).
Tính toán TongDoanhThu, SoLuongDonHang, TongSoSanPham.
Logic Nghiệp vụ: Kiểm tra Quyen:
Nếu Quyen == "Admin":
Lặp qua từng chi tiết đơn hàng.
Gọi DAL.SanPhamRepository.LayGiaNhap(maSP).
Tính LoiNhuan = (DonGiaBan - GiaNhap) * SoLuong.
Cộng dồn vào TongLoiNhuan.
BLL trả về DTO BaoCaoDoanhThu (chứa tất cả số liệu tổng hợp và danh sách đơn hàng).
UI:
Hiển thị các số liệu tổng (Doanh thu, Số đơn...).
Hiển thị danh sách đơn hàng lên DataGridView.
Kiểm tra PhienDangNhap.NguoiDungHienTai.Quyen: Nếu là Admin, hiển thị Label Lợi nhuận. Nếu là Nhân viên, ẩn Label Lợi nhuận đi.


