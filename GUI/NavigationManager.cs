using System.Windows.Controls;

namespace FurnitureManagement
{
    /// <summary>
    /// Class riêng biệt dùng để quản lý việc điều hướng
    /// và tải các UserControl vào khu vực nội dung chính.
    /// </summary>
    public class NavigationManager
    {
        private readonly Grid _mainContentArea;
        private readonly TextBlock _pageTitle;

        public NavigationManager(Grid mainContentArea, TextBlock pageTitle)
        {
            _mainContentArea = mainContentArea;
            _pageTitle = pageTitle;
        }

        /// <summary>
        /// THAY ĐỔI LỚN:
        /// Hàm này giờ đây là Generic. Nó có thể nhận vào bất kỳ
        /// UserControl nào và tự động tạo mới (new) nó.
        /// "where TControl : UserControl, new()" có nghĩa là:
        /// TControl phải là một UserControl và phải có hàm khởi tạo (constructor) rỗng.
        /// </summary>
        public void NavigateTo<TControl>(string title) where TControl : UserControl, new()
        {
            TControl userControl = new TControl();

            _mainContentArea.Children.Clear();

            _mainContentArea.Children.Add(userControl);

            _pageTitle.Text = title;
        }
        
    }
}