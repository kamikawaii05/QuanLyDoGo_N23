# QuanLyDoGo_N23
# 🚀 Dự án Quản lý Cửa hàng Đồ gỗ (WinForms)

Đây là một ứng dụng Desktop (Windows Forms) được xây dựng trên nền tảng .NET Framework, mô phỏng hệ thống quản lý bán hàng cho một cửa hàng đồ gỗ. Dự án được cấu trúc theo **mô hình 3 lớp (BLL, DAL)** kết hợp với **DTO** và một project **UI** riêng biệt để đảm bảo tính tổ chức, dễ bảo trì và mở rộng.

---

## 🌟 Tính năng chính

* **Quản lý Tài khoản:** Phân quyền Admin / Nhân viên.
* **Bảo mật:** Tự động tạo tài khoản Admin mặc định, tạo tài khoản nhân viên với mật khẩu ngẫu nhiên (gửi qua email), yêu cầu đổi mật khẩu lần đầu, băm (hash) mật khẩu.
* **Quản lý Nhân viên:** Admin có thể Thêm / Khóa / Mở khóa tài khoản nhân viên.
* **Quản lý Sản phẩm:** Admin có toàn quyền CRUD (Thêm/Sửa/Xóa). Nhân viên chỉ có thể xem sản phẩm và bị ẩn giá nhập (giá gốc).
* **Giao diện Bán hàng (POS):** Giao diện thanh toán chuyên nghiệp, tìm kiếm và thêm sản phẩm vào giỏ hàng.
* **Quản lý Khách hàng:** Tự động tìm khách hàng cũ qua SĐT hoặc tạo khách hàng mới ngay tại màn hình thanh toán.
* **Xử lý Giao dịch:** Tính toán tổng tiền, tiền thối. Sử dụng CSDL Transaction để đảm bảo toàn vẹn dữ liệu khi tạo đơn hàng, chi tiết đơn hàng và cập nhật số lượng tồn kho.
* **Xuất Hóa đơn:** Tự động tạo và xuất hóa đơn dạng PDF sau khi thanh toán.
* **Báo cáo Doanh thu:** Xem báo cáo theo mốc thời gian. Admin có thể xem được **Lợi nhuận** (dựa trên giá nhập), nhân viên chỉ xem được **Doanh thu**.

---

## 🏛️ Kiến trúc & Mô hình 3 Lớp

Dự án được chia thành 4 Project riêng biệt trong cùng một Solution để tách biệt rõ ràng các mối quan tâm (Separation of Concerns):

* **📦 QLCHDoGo.DTO (Data Transfer Objects):**
    * Là một Class Library, chỉ chứa các lớp POCO (Plain Old C# Object).
    * Mục đích: Dùng để truyền dữ liệu giữa các lớp (UI ↔ BLL ↔ DAL). Không chứa bất kỳ logic nghiệp vụ hay truy vấn CSDL nào.

* **📦 QLCHDoGo.DAL (Data Access Layer):**
    * Là một Class Library, chịu trách nhiệm duy nhất cho việc tương tác với Cơ sở dữ liệu (CSDL).
    * Chứa các lớp `Repository` (ví dụ: `SanPhamRepository`) thực hiện các câu lệnh SQL (SELECT, INSERT, UPDATE, DELETE).
    * Chứa lớp `DBConnection` để quản lý việc mở/đóng kết nối CSDL.

* **📦 QLCHDoGo.BLL (Business Logic Layer):**
    * Là một Class Library, đóng vai trò "bộ não" của ứng dụng.
    * Chứa tất cả các logic nghiệp vụ, quy tắc, tính toán và xác thực dữ liệu.
    * Lớp BLL sẽ gọi xuống DAL để lấy hoặc cất dữ liệu, sau đó xử lý logic trước khi trả DTO về cho UI.
    * **Ví dụ:** Khi nhân viên xem sản phẩm, BLL gọi `DAL.LayTatCa()`, sau đó lặp qua danh sách sản phẩm và set `GiaNhap = 0` trước khi trả về cho UI.

* **📦 QLCHDoGo.UI (User Interface):**
    * Là một dự án Windows Forms App, đây là lớp giao diện mà người dùng tương tác.
    * Chỉ chứa logic liên quan đến hiển thị (ẩn/hiện button, gán dữ liệu vào DataGridView...) và bắt sự kiện người dùng (click, gõ phím).
    * **UI không bao giờ được gọi trực tiếp xuống DAL.** Mọi yêu cầu dữ liệu hoặc xử lý nghiệp vụ đều phải thông qua BLL.

---

## 📁 Cấu trúc Thư mục (Solution)
```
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
```

## ⚙️ Luồng hoạt động chi tiết

Sơ đồ thể hiện sự tương tác giữa các lớp cho các chức năng chính.

### 1. Quản lý Tài khoản

* **Tài khoản Admin tích hợp sẵn:**
    1.  `UI (frmDangNhap)`: Người dùng nhấn "Đăng nhập".
    2.  `UI` ➡️ `BLL (TaiKhoanService.DangNhap)`: Gọi hàm đăng nhập với email, pass.
    3.  `BLL` ➡️ `DAL (NguoiDungRepository.LayTheoEmail)`: Lấy user từ CSDL.
    4.  `BLL (Logic):`
        * Nếu DAL trả về `null` (CSDL trống): BLL tự tạo DTO Admin mới (dùng `TienIch.MaHoaMatKhau` để băm pass) ➡️ `DAL (NguoiDungRepository.TaoMoi)`.
        * Nếu DAL trả về user: BLL dùng `MaHoaMatKhau.KiemTraMatKhau` để so sánh.
    5.  `UI`: Nếu đăng nhập thành công, lưu thông tin vào `TienIch.PhienDangNhap.NguoiDungHienTai`.

* **Tạo tài khoản Nhân viên (bởi Admin):**
    1.  `UI (frmQuanLyNhanVien)`: Admin nhập Họ tên, Email, nhấn "Thêm mới".
    2.  `UI` ➡️ `BLL (TaiKhoanService.TaoNhanVien)`:
    3.  `BLL (Logic):` Tạo mật khẩu mặc định (vd: `123456@`), băm mật khẩu, tạo DTO `NguoiDung` mới (set `Quyen = "NhanVien"`, `DangNhapLanDau = true`).
    4.  `BLL` ➡️ `DAL (NguoiDungRepository.TaoMoi)`.
    5.  `BLL` ➡️ `TienIch (GuiEmail.GuiMatKhauMacDinh)`: Gửi email chứa MK mặc định.

* **Đăng nhập lần đầu (Nhân viên):**
    1.  `UI (frmDangNhap)` ➡️ `BLL (TaiKhoanService.DangNhap)`.
    2.  `BLL` trả về DTO `NguoiDung` có cờ `DangNhapLanDau == true`.
    3.  `UI (Logic):` Kiểm tra cờ này, ẩn `frmMain` và mở `frmDoiMatKhauLanDau`.
    4.  `UI (frmDoiMatKhauLanDau)`: Người dùng nhập MK mới.
    5.  `UI` ➡️ `BLL (TaiKhoanService.DatMatKhauMoi)`.
    6.  `BLL`: Băm MK mới, gọi `DAL.CapNhatMatKhau` và `DAL.TatCoDangNhapLanDau`.

### 2. Quản lý Sản phẩm

* **Admin xem/sửa/xóa (frmQuanLySanPham):**
    * `UI` ➡️ `BLL (SanPhamService.LayDanhSachDayDu)` ➡️ `DAL (SanPhamRepository.LayTatCa)`.
    * UI hiển thị đầy đủ thông tin (bao gồm `GiaNhap`).

* **Logic Xóa (Nghiệp vụ quan trọng):**
    1.  `UI`: Admin nhấn "Xóa".
    2.  `UI` ➡️ `BLL (SanPhamService.XoaSanPham)`.
    3.  `BLL` ➡️ `DAL (DonHangRepository.KiemTraSanPhamTrongDonHang)`: Kiểm tra ràng buộc.
    4.  `BLL (Logic):`
        * Nếu đã tồn tại trong đơn hàng, BLL trả về lỗi "Không thể xóa".
        * Nếu không, `BLL` ➡️ `DAL (SanPhamRepository.Xoa)`.

* **Nhân viên xem (frmXemSanPham):**
    1.  `UI` ➡️ `BLL (SanPhamService.LayDanhSachChoNhanVien)`.
    2.  `BLL` ➡️ `DAL (SanPhamRepository.LayTatCa)`.
    3.  `BLL (Logic):` Lặp qua danh sách DTO, set `sp.GiaNhap = 0` cho tất cả sản phẩm.
    4.  `BLL` trả về danh sách đã "lọc" giá gốc cho UI.

### 3. Quản lý Khách hàng & Giao dịch (frmBanHang - POS)

* **Tìm khách hàng:**
    1.  `UI`: Nhân viên nhập SĐT.
    2.  `UI` ➡️ `BLL (KhachHangService.TimKhachHangTheoSDT)`.
    3.  `BLL` ➡️ `DAL (KhachHangRepository.LayTheoSDT)`.
    4.  `UI (Logic):` Nếu BLL trả về `KhachHang`, tự động điền tên. Nếu `null`, để trống cho nhân viên nhập (khách mới).

* **Logic Thanh toán (Quan trọng - Sử dụng Transaction):**
    1.  `UI`: Nhấn "Thanh toán". UI thu thập dữ liệu (DTO `DonHang`, `List<ChiTietDonHang>`, DTO `KhachHang`).
    2.  `UI` ➡️ `BLL (GiaoDichService.ThucHienThanhToan)`.
    3.  `BLL (Transaction Start)`
    4.  `BLL` ➡️ `BLL (KhachHangService.LayHoacTaoKhachHang)`: (Nghiệp vụ lồng)
        * `BLL (KhachHang)` ➡️ `DAL (KhachHang.LayTheoSDT)`.
        * Nếu `null` (khách mới), `DAL (KhachHang.TaoMoi)`.
        * Trả về `MaKH` (mới hoặc cũ).
    5.  `BLL`: Gán `MaKH` vào `DonHang`, sau đó `BLL` ➡️ `DAL (DonHangRepository.TaoDonHang)`.
    6.  `BLL`: Lấy `MaDonHang` vừa tạo.
    7.  `BLL (Loop)`: Lặp qua `List<ChiTietDonHang>`:
        * Gán `MaDonHang` vào chi tiết.
        * `BLL` ➡️ `DAL (DonHangRepository.TaoChiTiet)`.
        * `BLL` ➡️ `DAL (SanPhamRepository.GiamSoLuongTon)`.
    8.  `BLL (Transaction Commit)`: Nếu tất cả thành công, commit CSDL.
    9.  `BLL` trả về thành công cho `UI`.
    10. `UI` ➡️ `TienIch (XuatHoaDonPDF.TaoHoaDon)`: Gọi hàm xuất hóa đơn.

### 4. Báo cáo & Phân tích (frmBaoCao)

1.  `UI`: Người dùng chọn ngày, nhấn "Xem".
2.  `UI` ➡️ `BLL (BaoCaoService.TaoBaoCao)`: Gửi kèm `tuNgay`, `denNgay` và `PhienDangNhap.NguoiDungHienTai.Quyen`.
3.  `BLL` ➡️ `DAL (DonHangRepository.LayDonHangTheoKhoangThoiGian)`.
4.  `BLL (Logic phân quyền):`
    * Tính `TongDoanhThu`, `SoLuongDonHang` (chung cho cả 2 quyền).
    * **Nếu `Quyen == "Admin"`:**
        * Lặp qua từng chi tiết đơn hàng đã bán.
        * Với mỗi `maSP`, `BLL` ➡️ `DAL (SanPhamRepository.LayGiaNhap)`.
        * Tính `LoiNhuan = (DonGiaBan - GiaNhap) * SoLuong`.
        * Cộng dồn vào `TongLoiNhuan`.
5.  `BLL` trả về DTO `BaoCaoDoanhThu` (chứa `TongDoanhThu` và `TongLoiNhuan` (nếu có)).
6.  `UI (Logic):` Dựa vào `PhienDangNhap.NguoiDungHienTai.Quyen` để quyết định ẩn hay hiện Label Lợi nhuận.

---

## 🔧 Cấu hình

Chuỗi kết nối Cơ sở dữ liệu (Connection String) được quản lý tại tệp `QLCHDoGo.UI/App.config`.

**Ví dụ:**
```xml
<configuration>
  <connectionStrings>
    <add name="MyConnectionString" 
         connectionString="Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;User ID=YOUR_USER;Password=YOUR_PASSWORD" />
  </connectionStrings>
</configuration>



