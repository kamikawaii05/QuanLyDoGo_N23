using FurnitureManagement.BLL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FurnitureManagement
{
    public partial class cfrm_Report : UserControl
    {
        private ReportService _service = new ReportService();

        private readonly Brush ColorSales = (Brush)new BrushConverter().ConvertFrom("#29B6F6");
        private readonly Brush ColorProfit = (Brush)new BrushConverter().ConvertFrom("#FF80AB");

        public cfrm_Report()
        {
            InitializeComponent();

            this.Loaded += Cfrm_Report_Loaded;
            cboReportPeriod.SelectionChanged += CboReportPeriod_SelectionChanged;
        }

        private void Cfrm_Report_Loaded(object sender, RoutedEventArgs e)
        {
            dpFromDate.SelectedDate = DateTime.Today;
            dpToDate.SelectedDate = DateTime.Now;
            LoadData();
            LoadMonthlyChart();
        }

        private void CboReportPeriod_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboReportPeriod.SelectedItem is ComboBoxItem item)
            {
                string selectedText = item.Content.ToString();
                if (selectedText == "Custom Range") return;

                DateTime from, to;
                _service.GetDateRange(selectedText, out from, out to);

                dpFromDate.SelectedDateChanged -= DatePicker_SelectedDateChanged;
                dpToDate.SelectedDateChanged -= DatePicker_SelectedDateChanged;

                dpFromDate.SelectedDate = from;
                dpToDate.SelectedDate = to;

                dpFromDate.SelectedDateChanged += DatePicker_SelectedDateChanged;
                dpToDate.SelectedDateChanged += DatePicker_SelectedDateChanged;

                LoadData();
            }
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadData();
        }

        private void btnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void cvDailySales_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (dgReport.ItemsSource is List<ReportItem> currentData && dpFromDate.SelectedDate.HasValue && dpToDate.SelectedDate.HasValue)
            {
                DrawDailySalesChart(currentData, dpFromDate.SelectedDate.Value, dpToDate.SelectedDate.Value);
            }
        }

        private void LoadData()
        {
            if (dpFromDate.SelectedDate == null || dpToDate.SelectedDate == null) return;

            DateTime from = dpFromDate.SelectedDate.Value;
            DateTime to = dpToDate.SelectedDate.Value;

            if (from > to)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                DashboardStats stats;
                List<ReportItem> data = _service.GetReportData(from, to, out stats);

                dgReport.ItemsSource = data;
                txtTotalSales.Text = string.Format("{0:N0}đ", stats.TotalSales);
                txtTotalOrders.Text = stats.TotalOrders.ToString();
                txtTotalItems.Text = stats.TotalItemsSold.ToString();
                txtTotalProfit.Text = string.Format("{0:N0}đ", stats.TotalProfit);

                DrawDailySalesChart(data, from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawDailySalesChart(List<ReportItem> data, DateTime fromDate, DateTime toDate)
        {
            cvDailySales.Children.Clear();
            if (cvDailySales.ActualWidth == 0 || cvDailySales.ActualHeight == 0) return;

            var salesDict = data.GroupBy(x => x.Date.Date).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
            var profitDict = data.GroupBy(x => x.Date.Date).ToDictionary(g => g.Key, g => g.Sum(x => x.Profit));

            double w = cvDailySales.ActualWidth;
            double h = cvDailySales.ActualHeight;
            double marginLeft = 60;
            double marginBottom = 60;
            double marginTop = 40;
            double marginRight = 20;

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
                cvDailySales.Children.Add(gridLine);

                TextBlock txtVal = new TextBlock
                {
                    Text = val.ToString("#,##0"),
                    FontSize = 10,
                    Foreground = Brushes.Gray,
                    Width = marginLeft - 5,
                    TextAlignment = TextAlignment.Right
                };
                Canvas.SetLeft(txtVal, 0);
                Canvas.SetTop(txtVal, y - 6);
                cvDailySales.Children.Add(txtVal);
            }

            PointCollection pSales = new PointCollection();
            PointCollection pProfit = new PointCollection();

            int totalDays = (toDate.Date - fromDate.Date).Days + 1;
            if (totalDays < 1) totalDays = 1;

            double stepX = chartW / (totalDays > 1 ? totalDays - 1 : 1);

            int labelStep = 1;
            if (totalDays > 20)
                labelStep = (int)Math.Ceiling((double)totalDays / 20);

            for (int i = 0; i < totalDays; i++)
            {
                DateTime currDate = fromDate.Date.AddDays(i);
                long valSales = salesDict.ContainsKey(currDate) ? salesDict[currDate] : 0;
                long valProfit = profitDict.ContainsKey(currDate) ? profitDict[currDate] : 0;

                double x = marginLeft + (i * stepX);
                if (totalDays == 1) x = marginLeft + (chartW / 2);

                double ySales = marginTop + chartH - ((double)valSales / maxVal * chartH);
                double yProfit = marginTop + chartH - ((double)valProfit / maxVal * chartH);

                pSales.Add(new Point(x, ySales));
                pProfit.Add(new Point(x, yProfit));

                if (i % labelStep == 0)
                {
                    TextBlock txtDate = new TextBlock
                    {
                        Text = currDate.ToString("dd/MM/yyyy"),
                        FontSize = 10,
                        Foreground = Brushes.Gray,
                        RenderTransform = new RotateTransform(-45)
                    };

                    Canvas.SetLeft(txtDate, x - 25);
                    Canvas.SetTop(txtDate, marginTop + chartH + 35);
                    cvDailySales.Children.Add(txtDate);
                }
            }

            Polyline lineSales = new Polyline { Points = pSales, Stroke = ColorSales, StrokeThickness = 2 };
            Polyline lineProfit = new Polyline { Points = pProfit, Stroke = ColorProfit, StrokeThickness = 2 };

            cvDailySales.Children.Add(lineProfit);
            cvDailySales.Children.Add(lineSales);

            for (int i = 0; i < pSales.Count; i++)
            {
                DateTime d = fromDate.Date.AddDays(i);
                long vS = salesDict.ContainsKey(d) ? salesDict[d] : 0;
                long vP = profitDict.ContainsKey(d) ? profitDict[d] : 0;

                DrawDot(pSales[i].X, pSales[i].Y, ColorSales, $"{d:dd/MM}\nSales: {vS:N0}");
                DrawDot(pProfit[i].X, pProfit[i].Y, ColorProfit, $"{d:dd/MM}\nProfit: {vP:N0}");
            }

            DrawLegend(w);
        }

        private void DrawDot(double x, double y, Brush color, string tooltip)
        {
            Ellipse dot = new Ellipse
            {
                Width = 10,
                Height = 10,
                Fill = Brushes.White,
                Stroke = color,
                StrokeThickness = 2,
                ToolTip = tooltip,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            Canvas.SetLeft(dot, x - 5);
            Canvas.SetTop(dot, y - 5);
            Panel.SetZIndex(dot, 10);
            cvDailySales.Children.Add(dot);
        }

        private void DrawLegend(double canvasWidth)
        {
            StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal };

            panel.Children.Add(CreateLegendItem(ColorSales, "Sales"));
            panel.Children.Add(new Border { Width = 20 });
            panel.Children.Add(CreateLegendItem(ColorProfit, "Profit"));

            TextBlock title = new TextBlock
            {
                Text = "Daily Sales and Profit",
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 5),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            StackPanel container = new StackPanel { Orientation = Orientation.Vertical };
            container.Children.Add(title);
            container.Children.Add(panel);

            container.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double left = (canvasWidth - container.DesiredSize.Width) / 2;

            Canvas.SetLeft(container, left);
            Canvas.SetTop(container, 0);
            cvDailySales.Children.Add(container);
        }

        private UIElement CreateLegendItem(Brush color, string text)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            Border box = new Border
            {
                Width = 12,
                Height = 12,
                BorderBrush = color,
                BorderThickness = new Thickness(2),
                Background = Brushes.Transparent
            };

            TextBlock txt = new TextBlock
            {
                Text = text,
                Margin = new Thickness(5, 0, 0, 0),
                Foreground = Brushes.Gray,
                FontSize = 11
            };

            sp.Children.Add(box);
            sp.Children.Add(txt);
            return sp;
        }
        private void cvMonthlySales_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            LoadMonthlyChart();
        }

        private void LoadMonthlyChart()
        {
            try
            {
                int year = DateTime.Now.Year;
                DateTime startYear = new DateTime(year, 1, 1);
                DateTime endYear = new DateTime(year, 12, 31);

                DashboardStats stats;
                List<ReportItem> dataYear = _service.GetReportData(startYear, endYear, out stats);

                DrawMonthlySalesChart(dataYear);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void DrawMonthlySalesChart(List<ReportItem> data)
        {
            cvMonthlySales.Children.Clear();
            if (cvMonthlySales.ActualWidth == 0 || cvMonthlySales.ActualHeight == 0) return;

            var monthlyData = data.GroupBy(x => x.Date.Month)
                                  .Select(g => new {
                                      Month = g.Key,
                                      Revenue = g.Sum(x => x.Amount),
                                      Orders = g.Count()
                                  })
                                  .ToDictionary(k => k.Month, v => v);

            double w = cvMonthlySales.ActualWidth;
            double h = cvMonthlySales.ActualHeight;
            double marginLeft = 60;
            double marginBottom = 40;
            double marginTop = 40;
            double marginRight = 20;

            double chartW = w - marginLeft - marginRight;
            double chartH = h - marginBottom - marginTop;

            long maxRev = 0;
            if (monthlyData.Any()) maxRev = monthlyData.Values.Max(x => x.Revenue);
            if (maxRev == 0) maxRev = 1000000;
            maxRev = (long)(maxRev * 1.2);

            int steps = 5;
            for (int i = 0; i <= steps; i++)
            {
                double val = (double)maxRev * i / steps;
                double y = marginTop + chartH - (val / maxRev * chartH);

                Line grid = new Line
                {
                    X1 = marginLeft,
                    Y1 = y,
                    X2 = w - marginRight,
                    Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1,
                    Opacity = 0.5
                };
                cvMonthlySales.Children.Add(grid);

                TextBlock txt = new TextBlock
                {
                    Text = val.ToString("#,##0"),
                    FontSize = 10,
                    Foreground = Brushes.Gray,
                    Width = marginLeft - 5,
                    TextAlignment = TextAlignment.Right
                };
                Canvas.SetLeft(txt, 0);
                Canvas.SetTop(txt, y - 7);
                cvMonthlySales.Children.Add(txt);
            }

            double stepX = chartW / 12;
            double barWidth = stepX * 0.6;

            Brush brushBar = (Brush)new BrushConverter().ConvertFrom("#28A745");
            Brush brushLine = (Brush)new BrushConverter().ConvertFrom("#CC66CC");

            PointCollection pOrders = new PointCollection();
            string[] monthNames = { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            for (int m = 1; m <= 12; m++)
            {
                long revenue = monthlyData.ContainsKey(m) ? monthlyData[m].Revenue : 0;
                int orders = monthlyData.ContainsKey(m) ? monthlyData[m].Orders : 0;

                double centerX = marginLeft + ((m - 1) * stepX) + (stepX / 2);

                double barHeight = (double)revenue / maxRev * chartH;
                Rectangle bar = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    Fill = brushBar,
                    ToolTip = $"Month: {m}\nRevenue: {revenue:N0}"
                };

                Canvas.SetLeft(bar, centerX - (barWidth / 2));
                Canvas.SetTop(bar, marginTop + chartH - barHeight);
                cvMonthlySales.Children.Add(bar);

                double yOrder = marginTop + chartH - ((double)orders / maxRev * chartH);
                pOrders.Add(new Point(centerX, yOrder));

                TextBlock txtMonth = new TextBlock
                {
                    Text = monthNames[m],
                    FontSize = 11,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,
                    Width = stepX
                };
                Canvas.SetLeft(txtMonth, marginLeft + ((m - 1) * stepX));
                Canvas.SetTop(txtMonth, marginTop + chartH + 5);
                cvMonthlySales.Children.Add(txtMonth);
            }

            Polyline line = new Polyline { Points = pOrders, Stroke = brushLine, StrokeThickness = 2 };
            cvMonthlySales.Children.Add(line);

            foreach (Point p in pOrders)
            {
                Ellipse dot = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Stroke = brushLine,
                    StrokeThickness = 2,
                    Fill = Brushes.White
                };
                Canvas.SetLeft(dot, p.X - 4);
                Canvas.SetTop(dot, p.Y - 4);
                Panel.SetZIndex(dot, 5);
                cvMonthlySales.Children.Add(dot);
            }

            DrawMonthlyLegend(w);
        }

        private void DrawMonthlyLegend(double w)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };

            sp.Children.Add(CreateLegendItem((Brush)new BrushConverter().ConvertFrom("#28A745"), "Revenue"));
            sp.Children.Add(new Border { Width = 20 });
            sp.Children.Add(CreateLegendItem((Brush)new BrushConverter().ConvertFrom("#CC66CC"), "Orders"));

            TextBlock title = new TextBlock { Text = "Monthly Sales Overview", FontWeight = FontWeights.Bold, Foreground = Brushes.Gray, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 5) };

            StackPanel container = new StackPanel { Orientation = Orientation.Vertical };
            container.Children.Add(title);
            container.Children.Add(sp);

            container.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(container, (w - container.DesiredSize.Width) / 2);
            Canvas.SetTop(container, 10);
            cvMonthlySales.Children.Add(container);
        }
    }
}