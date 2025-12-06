using FurnitureManagement.BLL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FurnitureManagement
{
    public partial class cfrm_Homepage : UserControl
    {
        private readonly ReportService _reportService = new ReportService();
        private readonly ProductService _productService = new ProductService();

        private int _roleID;

        private readonly Brush ColorSales = (Brush)new BrushConverter().ConvertFrom("#29B6F6");
        private readonly Brush ColorProfit = (Brush)new BrushConverter().ConvertFrom("#28A745");

        public cfrm_Homepage(int roleID)
        {
            InitializeComponent();
            _roleID = roleID;
            this.Loaded += Cfrm_Homepage_Loaded;
        }

        private void Cfrm_Homepage_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyAuthorization();

            LoadTodayStats();
            LoadWeekStats();
            LoadLowStockProducts();
            LoadRecentSales();
            LoadTrendChart();
        }

        private void ApplyAuthorization()
        {
            if (txtRecentProfitHeader != null) txtRecentProfitHeader.Visibility = Visibility.Visible;
            if (icRecentSales != null) icRecentSales.Tag = Visibility.Visible;

            if (_roleID == 2)
            {
                if (btnViewReports != null)
                    btnViewReports.Visibility = Visibility.Collapsed;
                if (txtRecentProfitHeader != null)
                    txtRecentProfitHeader.Visibility = Visibility.Collapsed;
                if (icRecentSales != null)
                    icRecentSales.Tag = Visibility.Collapsed;
            }
        }

        private void LoadTodayStats()
        {
            try
            {
                DashboardStats stats;
                _reportService.GetReportData(DateTime.Today, DateTime.Now, out stats);

                txtTodaySales.Text = string.Format("{0:N0}đ", stats.TotalSales);
                txtTodayOrders.Text = stats.TotalOrders.ToString();
                txtTodayItems.Text = stats.TotalItemsSold.ToString();
                txtTodayProfit.Text = string.Format("{0:N0}đ", stats.TotalProfit);

                if (_roleID == 2)
                {
                    txtTodayProfit.Text = "Not Access";
                    txtTodayProfit.FontSize = 14;
                    txtTodayProfit.Foreground = Brushes.Gray;
                }
                else
                {
                    txtTodayProfit.Text = string.Format("{0:N0}đ", stats.TotalProfit);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading today stats: " + ex.Message);
            }
        }

        private void LoadWeekStats()
        {
            try
            {
                DashboardStats stats;
                DateTime fromDate = DateTime.Today.AddDays(-6);
                _reportService.GetReportData(fromDate, DateTime.Now, out stats);

                txtWeekSales.Text = string.Format("{0:N0}đ", stats.TotalSales);
                txtWeekOrders.Text = stats.TotalOrders.ToString();
                txtWeekItems.Text = stats.TotalItemsSold.ToString();
                txtWeekProfit.Text = string.Format("{0:N0}đ", stats.TotalProfit);

                if (_roleID == 2)
                {
                    txtWeekProfit.Text = "Not Access";
                }
                else
                {
                    txtWeekProfit.Text = string.Format("{0:N0}đ", stats.TotalProfit);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading week stats: " + ex.Message);
            }
        }

        private void LoadLowStockProducts()
        {
            try
            {
                DataTable dt = _productService.GetProductList();

                var lowStockList = dt.AsEnumerable()
                    .Where(row => {
                        int stock = row.Field<int>("StockQty");
                        int minStock = row.Table.Columns.Contains("MinStockQty") && row["MinStockQty"] != DBNull.Value
                                       ? row.Field<int>("MinStockQty")
                                       : 5;
                        return stock <= minStock;
                    })
                    .Select(row => new
                    {
                        ProductName = row.Field<string>("ProductName"),
                        Category = row.Field<string>("Category"),
                        StockQty = row.Field<int>("StockQty")
                    })
                    .Take(5)
                    .ToList();

                if (lowStockList.Count > 0)
                {
                    if (pnlLowStockData != null) pnlLowStockData.Visibility = Visibility.Visible;
                    if (txtNoLowStock != null) txtNoLowStock.Visibility = Visibility.Collapsed;

                    if (lvLowStock != null) lvLowStock.ItemsSource = lowStockList;
                }
                else
                {
                    if (pnlLowStockData != null) pnlLowStockData.Visibility = Visibility.Collapsed;
                    if (txtNoLowStock != null) txtNoLowStock.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading low stock: " + ex.Message);
            }
        }

        private void LoadRecentSales()
        {
            try
            {
                DashboardStats dummyStats;
                DateTime toDate = DateTime.Now;
                DateTime fromDate = toDate.AddDays(-30);

                var allSales = _reportService.GetReportData(fromDate, toDate, out dummyStats);

                var recentSales = allSales.OrderByDescending(x => x.Date)
                                          .Take(8)
                                          .ToList();

                if (icRecentSales != null)
                {
                    icRecentSales.ItemsSource = recentSales;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading recent sales: " + ex.Message);
            }
        }

        private void cvTrendChart_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            LoadTrendChart();
        }

        private void LoadTrendChart()
        {
            try
            {
                DashboardStats stats;
                DateTime toDate = DateTime.Now;
                DateTime fromDate = toDate.AddDays(-30);

                List<ReportItem> data = _reportService.GetReportData(fromDate, toDate, out stats);
                DrawTrendChart(data, fromDate, toDate);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading trend chart: " + ex.Message);
            }
        }

        private void btnManageProducts_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as frm_MainSystem;
            if (mainWindow != null)
            {
                mainWindow.OpenProductsPage();
            }
        }

        private void btnViewReports_Click(object sender, RoutedEventArgs e)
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
                mainSystem._navigationManager.NavigateTo<cfrm_Report>("Report");
            }
            else
            {
                MessageBox.Show("Không thể thực hiện điều hướng.");
            }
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

        private void DrawTrendChart(List<ReportItem> data, DateTime fromDate, DateTime toDate)
        {
            cvTrendChart.Children.Clear();
            if (cvTrendChart.ActualWidth == 0 || cvTrendChart.ActualHeight == 0) return;

            var salesDict = data.GroupBy(x => x.Date.Date).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
            var profitDict = data.GroupBy(x => x.Date.Date).ToDictionary(g => g.Key, g => g.Sum(x => x.Profit));

            double w = cvTrendChart.ActualWidth;
            double h = cvTrendChart.ActualHeight;
            double marginLeft = 50;
            double marginBottom = 40;
            double marginTop = 20;
            double marginRight = 10;

            double chartW = w - marginLeft - marginRight;
            double chartH = h - marginBottom - marginTop;

            long maxVal = 0;
            if (data.Any())
            {
                long maxSales = salesDict.Values.DefaultIfEmpty(0).Max();
                long maxProfit = profitDict.Values.DefaultIfEmpty(0).Max();
                maxVal = Math.Max(maxSales, maxProfit);
            }
            if (maxVal == 0) maxVal = 1000000;
            maxVal = (long)(maxVal * 1.1);

            int steps = 5;
            for (int i = 0; i <= steps; i++)
            {
                double val = (double)maxVal * i / steps;
                double y = marginTop + chartH - (val / maxVal * chartH);

                Line gridLine = new Line
                {
                    X1 = marginLeft,
                    Y1 = y,
                    X2 = w - marginRight,
                    Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 4, 2 },
                    Opacity = 0.5
                };
                cvTrendChart.Children.Add(gridLine);

                TextBlock txtVal = new TextBlock
                {
                    Text = val >= 1000000 ? (val / 1000000).ToString("N0") + "M" : val.ToString("#,##0"),
                    FontSize = 10,
                    Foreground = Brushes.Gray,
                    Width = marginLeft - 5,
                    TextAlignment = TextAlignment.Right
                };
                Canvas.SetLeft(txtVal, 0);
                Canvas.SetTop(txtVal, y - 7);
                cvTrendChart.Children.Add(txtVal);
            }

            PointCollection pSales = new PointCollection();
            PointCollection pProfit = new PointCollection();

            int totalDays = (toDate.Date - fromDate.Date).Days + 1;
            double stepX = chartW / (totalDays > 1 ? totalDays - 1 : 1);

            int labelStep = 5;

            for (int i = 0; i < totalDays; i++)
            {
                DateTime currDate = fromDate.Date.AddDays(i);
                long valSales = salesDict.ContainsKey(currDate) ? salesDict[currDate] : 0;
                long valProfit = profitDict.ContainsKey(currDate) ? profitDict[currDate] : 0;

                double x = marginLeft + (i * stepX);
                double ySales = marginTop + chartH - ((double)valSales / maxVal * chartH);
                double yProfit = marginTop + chartH - ((double)valProfit / maxVal * chartH);

                pSales.Add(new Point(x, ySales));
                pProfit.Add(new Point(x, yProfit));

                if (i % labelStep == 0 || i == totalDays - 1)
                {
                    TextBlock txtDate = new TextBlock
                    {
                        Text = currDate.ToString("dd/MM"),
                        FontSize = 10,
                        Foreground = Brushes.Gray
                    };
                    Canvas.SetLeft(txtDate, x - 10);
                    Canvas.SetTop(txtDate, marginTop + chartH + 5);
                    cvTrendChart.Children.Add(txtDate);
                }
            }

            Polyline lineSales = new Polyline { Points = pSales, Stroke = ColorSales, StrokeThickness = 2 };
            cvTrendChart.Children.Add(lineSales);

            if (_roleID != 2)
            {
                Polyline lineProfit = new Polyline { Points = pProfit, Stroke = ColorProfit, StrokeThickness = 2 };
                cvTrendChart.Children.Add(lineProfit);
            }

            for (int i = 0; i < pSales.Count; i++)
            {
                DateTime d = fromDate.Date.AddDays(i);
                long vS = salesDict.ContainsKey(d) ? salesDict[d] : 0;
                long vP = profitDict.ContainsKey(d) ? profitDict[d] : 0;

                DrawDot(cvTrendChart, pSales[i].X, pSales[i].Y, ColorSales, $"{d:dd/MM}\nSales: {vS:N0}");

                if (_roleID != 2)
                {
                    DrawDot(cvTrendChart, pProfit[i].X, pProfit[i].Y, ColorProfit, $"{d:dd/MM}\nProfit: {vP:N0}");
                }
            }

            DrawLegend(cvTrendChart, cvTrendChart.ActualWidth);
        }

        private void DrawDot(Canvas cv, double x, double y, Brush color, string tooltip)
        {
            Ellipse dot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = Brushes.White,
                Stroke = color,
                StrokeThickness = 2,
                ToolTip = tooltip,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            Canvas.SetLeft(dot, x - 4);
            Canvas.SetTop(dot, y - 4);
            Panel.SetZIndex(dot, 10);
            cv.Children.Add(dot);
        }

        private void DrawLegend(Canvas cv, double canvasWidth)
        {
            StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal };

            panel.Children.Add(CreateLegendItem(ColorSales, "Sales"));

            if (_roleID != 2)
            {
                panel.Children.Add(new Border { Width = 20 });
                panel.Children.Add(CreateLegendItem(ColorProfit, "Profit"));
            }

            panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

            double left = canvasWidth - panel.DesiredSize.Width - 10;

            Canvas.SetLeft(panel, left);
            Canvas.SetTop(panel, 0);
            cv.Children.Add(panel);
        }

        private UIElement CreateLegendItem(Brush color, string text)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border box = new Border
            {
                Width = 10,
                Height = 10,
                BorderBrush = color,
                BorderThickness = new Thickness(2),
                Background = Brushes.Transparent,
                CornerRadius = new CornerRadius(5)
            };
            TextBlock txt = new TextBlock
            {
                Text = text,
                Margin = new Thickness(5, 0, 0, 0),
                Foreground = Brushes.Gray,
                FontSize = 10
            };
            sp.Children.Add(box);
            sp.Children.Add(txt);
            return sp;
        }
    }
}