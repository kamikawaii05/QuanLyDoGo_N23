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
        private readonly TextBlock _username;
        public NavigationManager(Grid mainContentArea, TextBlock pageTitle, TextBlock username)
        {
            _mainContentArea = mainContentArea;
            _pageTitle = pageTitle;
            _username = username;
        }
        public void NavigateTo<TControl>(string title) where TControl : UserControl, new()
        {
            TControl userControl = new TControl();

            _mainContentArea.Children.Clear();

            _mainContentArea.Children.Add(userControl);

            _pageTitle.Text = title;
        }
        public void setUsername(string username)
        {
            _username.Text = $"Welcome, {username}!";
        }

    }
}