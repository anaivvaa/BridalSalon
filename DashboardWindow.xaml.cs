using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using LiveChartsCore.SkiaSharpView;
using System.ComponentModel;

namespace practica
{
    public partial class DashboardWindow : Window
    {
        private readonly DashboardRepository _repo;
        private bool _loading = true;

        public DashboardWindow(string connectionString)
        {
            InitializeComponent();

            pieChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            barChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;
            lineChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden;

            _repo = new DashboardRepository(connectionString);
            LoadFilterCombos();
            _loading = false;
            Refresh();
        }

        private void LoadFilterCombos()
        {
            var types = _repo.GetDressTypes();
            var buyers = _repo.GetBuyers();

            foreach (var (cbType, cbBuyer) in new[]
            {
                (cbFilterType,  cbFilterBuyer),
                (cbFilterType2, cbFilterBuyer2)
            })
            {
                cbType.Items.Add(new ComboBoxItem { Content = "Все", Tag = 0 });
                foreach (DataRow row in types.Rows)
                    cbType.Items.Add(new ComboBoxItem
                    {
                        Content = row["Type_dress"].ToString(),
                        Tag = Convert.ToInt32(row["ID_Type_of_dress"])
                    });
                cbType.SelectedIndex = 0;

                cbBuyer.Items.Add(new ComboBoxItem { Content = "Все", Tag = 0 });
                foreach (DataRow row in buyers.Rows)
                    cbBuyer.Items.Add(new ComboBoxItem
                    {
                        Content = row["buyer_name"].ToString(),
                        Tag = Convert.ToInt32(row["ID_buyer"])
                    });
                cbBuyer.SelectedIndex = 0;
            }

            var from = new DateTime(2024, 1, 1);
            var to = DateTime.Today;
            dpFrom.SelectedDate = dpFrom2.SelectedDate = from;
            dpTo.SelectedDate = dpTo2.SelectedDate = to;
        }

        // Фильтр из вкладки «Заказы»
        private OrderFilter BuildFilter()
        {
            var f = new OrderFilter();

            if (cbFilterType.SelectedItem is ComboBoxItem ti && ti.Tag is int tid && tid != 0)
                f.TypeId = tid;

            if (cbFilterStatus.SelectedItem is ComboBoxItem si && si.Content?.ToString() != "Все")
                f.Status = si.Content!.ToString();

            if (cbFilterBuyer.SelectedItem is ComboBoxItem bi && bi.Tag is int bid && bid != 0)
                f.BuyerId = bid;

            f.DateFrom = dpFrom.SelectedDate;
            f.DateTo = dpTo.SelectedDate;

            if (decimal.TryParse(tbPriceFrom.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out decimal pf))
                f.PriceFrom = pf;

            if (decimal.TryParse(tbPriceTo.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out decimal pt))
                f.PriceTo = pt;

            return f;
        }

        // Фильтр из вкладки «Показатели»
        private OrderFilter BuildFilter2()
        {
            var f = new OrderFilter();

            if (cbFilterType2.SelectedItem is ComboBoxItem ti && ti.Tag is int tid && tid != 0)
                f.TypeId = tid;

            if (cbFilterStatus2.SelectedItem is ComboBoxItem si && si.Content?.ToString() != "Все")
                f.Status = si.Content!.ToString();

            if (cbFilterBuyer2.SelectedItem is ComboBoxItem bi && bi.Tag is int bid && bid != 0)
                f.BuyerId = bid;

            f.DateFrom = dpFrom2.SelectedDate;
            f.DateTo = dpTo2.SelectedDate;

            if (decimal.TryParse(tbPriceFrom2.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out decimal pf))
                f.PriceFrom = pf;

            if (decimal.TryParse(tbPriceTo2.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out decimal pt))
                f.PriceTo = pt;

            return f;
        }

        private void Refresh()
        {
            try
            {
                // --- Вкладка 1: таблица + графики ---
                var filter = BuildFilter();

                dgOrders.ItemsSource = _repo.GetOrders(filter).DefaultView;

                DrawPieChart(filter);
                DrawBarChart();
                DrawLineChart(filter);

                // --- Вкладка 2: KPI + таблица ---
                var filter2 = BuildFilter2();

                dgOrders2.ItemsSource = _repo.GetOrders(filter2).DefaultView;

                var s = _repo.GetStats(filter2);
                tbCountOrders.Text = s.CountOrders.ToString();
                tbSumRevenue.Text = $"{s.SumRevenue:N0}";
                tbAvgPrice.Text = s.AvgPrice == 0 ? "—" : $"{s.AvgPrice:N0}";
                tbMinPrice.Text = s.MinPrice == 0 ? "—" : $"{s.MinPrice:N0}";
                tbMaxPrice.Text = s.MaxPrice == 0 ? "—" : $"{s.MaxPrice:N0}";
                tbTotalStock.Text = s.TotalStock.ToString();

                tbStatus.Text = $"✨ Обновлено: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                tbStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DrawPieChart(OrderFilter filter)
        {
            var data = _repo.GetOrdersByStatus(filter);

            var colors = new[]
            {
                SKColor.Parse("#D4A0B5"),
                SKColor.Parse("#9080C0"),
                SKColor.Parse("#C9A96E")
            };

            var series = new List<ISeries>();

            for (int i = 0; i < data.Count; i++)
            {
                series.Add(new PieSeries<double>
                {
                    Values = new[] { data[i].Value },
                    Name = data[i].Name,
                    Fill = new SolidColorPaint(colors[i % colors.Length]),
                    InnerRadius = 40,
                    MaxRadialColumnWidth = 50,
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 10
                });
            }

            pieChart.Series = series;
        }

        private void DrawBarChart()
        {
            var data = _repo.GetTopDressSales();

            var labels = new List<string>();
            var values = new List<double>();

            foreach (var d in data)
            {
                labels.Add(d.Name);
                values.Add(d.Value);
            }

            barChart.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = values,
                    Name = "Продано",
                    Fill = new SolidColorPaint(SKColor.Parse("#D4A0B5")),
                    MaxBarWidth = 25,
                    Padding = 8
                }
            };

            barChart.XAxes = new[]
            {
                new Axis { Labels = labels, LabelsRotation = 15, TextSize = 10 }
            };

            barChart.YAxes = new[]
            {
                new Axis { MinLimit = 0, TextSize = 10 }
            };
        }

        private void DrawLineChart(OrderFilter filter)
        {
            var data = _repo.GetOrdersByMonth(filter);

            var labels = new List<string>();
            var values = new List<double>();

            foreach (var d in data)
            {
                labels.Add(d.Label);
                values.Add(d.Value);
            }

            lineChart.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = values,
                    Name = "Заказов",
                    Stroke = new SolidColorPaint(SKColor.Parse("#9080C0"), 2),
                    GeometrySize = 5,
                    Fill = null
                }
            };

            lineChart.XAxes = new[]
            {
                new Axis { Labels = labels, LabelsRotation = 15, TextSize = 10 }
            };

            lineChart.YAxes = new[]
            {
                new Axis { MinLimit = 0, TextSize = 10 }
            };
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_loading) return;
            Refresh();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            _loading = true;

            cbFilterType.SelectedIndex = 0;
            cbFilterType2.SelectedIndex = 0;

            cbFilterStatus.SelectedIndex = 0;
            cbFilterStatus2.SelectedIndex = 0;

            cbFilterBuyer.SelectedIndex = 0;
            cbFilterBuyer2.SelectedIndex = 0;

            dpFrom.SelectedDate = dpFrom2.SelectedDate = new DateTime(2024, 1, 1);
            dpTo.SelectedDate = dpTo2.SelectedDate = DateTime.Today;

            tbPriceFrom.Text = tbPriceFrom2.Text = "";
            tbPriceTo.Text = tbPriceTo2.Text = "";

            _loading = false;
            Refresh();
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            try
            {
                // Отписываемся от событий рендеринга до уничтожения
                pieChart.Series = Array.Empty<ISeries>();
                barChart.Series = Array.Empty<ISeries>();
                lineChart.Series = Array.Empty<ISeries>();

                // Даём WPF обработать очередь событий перед закрытием
                Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Render);
            }
            catch { }

            base.OnClosing(e);
        }

    }

    }