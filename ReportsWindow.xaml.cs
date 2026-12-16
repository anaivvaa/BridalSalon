using System;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace practica
{
    public partial class ReportsWindow : Window
    {
        private readonly string _connectionString;
        private bool _webViewReady = false;
        private Button? _current; // кнопка открытого отчёта

        public ReportsWindow(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
            dpReportFrom.SelectedDate = new DateTime(DateTime.Today.Year, 1, 1);
            dpReportTo.SelectedDate = DateTime.Today;
            dpReportFrom.SelectedDateChanged += DateChanged;
            dpReportTo.SelectedDateChanged += DateChanged;
            InitWebView();
        }

        private async void InitWebView()
        {
            try
            {
                await webView.EnsureCoreWebView2Async();
                _webViewReady = true;
                BtnReport3_Click(btnReport3, new RoutedEventArgs());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка WebView2: " + ex.Message);
            }
        }

        private void ShowReport(Button source, string html)
        {
            if (!_webViewReady || webView.CoreWebView2 == null) return;

            webView.NavigateToString(html);
            _current = source;

            foreach (var button in new[] { btnReport1, btnReport2, btnReport3 })
                button.Tag = button == source ? "active" : null;
        }

        // ─────────────────────────────────────────────────────
        // ОТЧЁТ 1 — Каталог платьев
        // ─────────────────────────────────────────────────────
        private async void BtnReport1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                tbStatus.Text = "Загрузка каталога...";

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Статистика
                var dtStats = new DataTable();
                new SqlDataAdapter(@"
                    SELECT
                        COUNT(*)                        AS total,
                        MIN(Price_dress)                AS min_price,
                        MAX(Price_dress)                AS max_price,
                        AVG(CAST(Price_dress AS FLOAT)) AS avg_price
                    FROM Dress", conn).Fill(dtStats);

                // Основная таблица
                var dt = new DataTable();
                new SqlDataAdapter(@"
                    SELECT
                        d.ID_dress,
                        d.Name_dress,
                        d.Price_dress,
                        d.Color_dress,
                        d.Date_of_manufactured,
                        t.Type_dress,
                        m.Material,
                        mf.Manufacturer
                    FROM Dress d
                    JOIN Type_of_dress    t  ON d.ID_type_dress   = t.ID_Type_of_dress
                    JOIN Dress_Material   m  ON d.ID_Material      = m.ID_Material
                    JOIN Manufacturer     mf ON d.ID_Manufacturer  = mf.ID_Manufacturer
                    ORDER BY d.Name_dress", conn).Fill(dt);

                ShowReport(btnReport1, ReportHtml.Catalog(dtStats, dt, DateTime.Now));
                tbStatus.Text = $"Каталог: платьев — {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                tbStatus.Text = "Ошибка";
                MessageBox.Show(ex.Message, "Ошибка — Каталог");
            }
        }

        // ─────────────────────────────────────────────────────
        // ОТЧЁТ 2 — Продажи за период
        // ─────────────────────────────────────────────────────
        private async void BtnReport2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // ── Читаем даты ──────────────────────────────────────
                if (dpReportFrom.SelectedDate == null || dpReportTo.SelectedDate == null)
                {
                    MessageBox.Show("Укажите обе даты периода.", "Продажи за период");
                    return;
                }

                DateTime dateFrom = dpReportFrom.SelectedDate.Value.Date;
                DateTime dateTo = dpReportTo.SelectedDate.Value.Date;

                if (dateFrom > dateTo)
                {
                    MessageBox.Show("Дата «от» не может быть позже даты «до».",
                                    "Продажи за период");
                    return;
                }

                tbStatus.Text = $"Загрузка продаж {dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}...";

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // ── Итоговая статистика ───────────────────────────────
                var cmdSum = new SqlCommand(@"
            SELECT
                COUNT(*)                                          AS cnt_receipts,
                ISNULL(SUM(r.receipt_product_amount), 0)          AS total_qty,
                ISNULL(SUM(r.receipt_product_amount
                           * d.Price_dress), 0)                   AS total_revenue
            FROM Receipt r
            JOIN Dress d ON r.ID_dress = d.ID_dress
            WHERE r.receipt_data >= @from
              AND r.receipt_data <= @to", conn);

                cmdSum.Parameters.Add("@from", SqlDbType.Date).Value = dateFrom;
                cmdSum.Parameters.Add("@to", SqlDbType.Date).Value = dateTo;

                var dtSum = new DataTable();
                new SqlDataAdapter(cmdSum).Fill(dtSum);

                // ── Детализация ───────────────────────────────────────
                var cmdDetail = new SqlCommand(@"
            SELECT
                r.ID_number,
                r.receipt_data,
                CONVERT(VARCHAR(5), r.receipt_time)           AS receipt_time,
                d.Name_dress,
                d.Color_dress,
                t.Type_dress,
                r.receipt_product_amount                      AS qty,
                d.Price_dress,
                r.receipt_product_amount * d.Price_dress      AS line_total,
                r.register_number
            FROM Receipt r
            JOIN Dress         d ON r.ID_dress       = d.ID_dress
            JOIN Type_of_dress t ON d.ID_type_dress  = t.ID_Type_of_dress
            WHERE r.receipt_data >= @from
              AND r.receipt_data <= @to
            ORDER BY r.receipt_data DESC, r.receipt_time DESC", conn);

                cmdDetail.Parameters.Add("@from", SqlDbType.Date).Value = dateFrom;
                cmdDetail.Parameters.Add("@to", SqlDbType.Date).Value = dateTo;

                var dtDetail = new DataTable();
                new SqlDataAdapter(cmdDetail).Fill(dtDetail);

                // ── Топ-5 платьев ─────────────────────────────────────
                var cmdTop = new SqlCommand(@"
            SELECT TOP 5
                d.Name_dress,
                SUM(r.receipt_product_amount)                 AS qty,
                SUM(r.receipt_product_amount * d.Price_dress) AS revenue
            FROM Receipt r
            JOIN Dress d ON r.ID_dress = d.ID_dress
            WHERE r.receipt_data >= @from
              AND r.receipt_data <= @to
            GROUP BY d.Name_dress
            ORDER BY revenue DESC", conn);

                cmdTop.Parameters.Add("@from", SqlDbType.Date).Value = dateFrom;
                cmdTop.Parameters.Add("@to", SqlDbType.Date).Value = dateTo;

                var dtTop = new DataTable();
                new SqlDataAdapter(cmdTop).Fill(dtTop);

                ShowReport(btnReport2,
                    ReportHtml.Sales(dateFrom, dateTo, dtSum, dtDetail, dtTop, DateTime.Now));
                tbStatus.Text = $"Продажи за {dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}: чеков — {dtDetail.Rows.Count}";
            }
            catch (Exception ex)
            {
                tbStatus.Text = "Ошибка";
                MessageBox.Show(ex.Message, "Ошибка — Продажи");
            }

        }


        // ─────────────────────────────────────────────────────
        // ОТЧЁТ 3 — Аналитика
        // ─────────────────────────────────────────────────────
        private async void BtnReport3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                tbStatus.Text = "Загрузка аналитики...";

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Общие цифры
                var dtMain = new DataTable();
                new SqlDataAdapter(@"
                    SELECT
                        (SELECT COUNT(*) FROM Dress)                  AS dresses,
                        (SELECT COUNT(*) FROM Order_c)                AS orders,
                        (SELECT COUNT(*) FROM Buyer)                  AS buyers,
                        (SELECT COUNT(*) FROM Receipt)                AS receipts,
                        (SELECT ISNULL(SUM(receipt_product_amount
                                          * d2.Price_dress), 0)
                         FROM Receipt r2
                         JOIN Dress d2 ON r2.ID_dress = d2.ID_dress) AS total_revenue,
                        (SELECT ISNULL(SUM(remainings), 0)
                         FROM Accounting_journal)                     AS total_stock
                    ", conn).Fill(dtMain);

                // Платья по материалам
                var dtMat = new DataTable();
                new SqlDataAdapter(@"
                    SELECT m.Material,
                           COUNT(d.ID_dress)       AS cnt,
                           AVG(d.Price_dress)       AS avg_price
                    FROM Dress d
                    JOIN Dress_Material m ON d.ID_Material = m.ID_Material
                    GROUP BY m.Material
                    ORDER BY cnt DESC", conn).Fill(dtMat);

                // Платья по типам
                var dtTypes = new DataTable();
                new SqlDataAdapter(@"
                    SELECT t.Type_dress,
                           COUNT(d.ID_dress) AS cnt
                    FROM Dress d
                    JOIN Type_of_dress t ON d.ID_type_dress = t.ID_Type_of_dress
                    GROUP BY t.Type_dress
                    ORDER BY cnt DESC", conn).Fill(dtTypes);

                // Заказы по статусам
                var dtOrders = new DataTable();
                new SqlDataAdapter(@"
                    SELECT Status_order, COUNT(*) AS cnt
                    FROM Order_c
                    GROUP BY Status_order
                    ORDER BY cnt DESC", conn).Fill(dtOrders);

                // Топ-5 производителей по кол-ву платьев
                var dtMfr = new DataTable();
                new SqlDataAdapter(@"
                    SELECT TOP 5 mf.Manufacturer,
                           COUNT(d.ID_dress)  AS cnt,
                           AVG(d.Price_dress) AS avg_price
                    FROM Dress d
                    JOIN Manufacturer mf ON d.ID_Manufacturer = mf.ID_Manufacturer
                    GROUP BY mf.Manufacturer
                    ORDER BY cnt DESC", conn).Fill(dtMfr);

                // Остатки по платьям (текущий месяц или последний доступный)
                var dtStock = new DataTable();
                new SqlDataAdapter(@"
                    SELECT d.Name_dress,
                           ISNULL(SUM(aj.remainings), 0) AS stock
                    FROM Dress d
                    LEFT JOIN Accounting_journal aj ON aj.ID_dress = d.ID_dress
                    GROUP BY d.ID_dress, d.Name_dress
                    ORDER BY stock DESC", conn).Fill(dtStock);

                ShowReport(btnReport3, ReportHtml.Analytics(
                    dtMain, dtMat, dtTypes, dtOrders, dtMfr, dtStock, DateTime.Now));
                tbStatus.Text = "Аналитика загружена";
            }
            catch (Exception ex)
            {
                tbStatus.Text = "Ошибка";
                MessageBox.Show(ex.Message, "Ошибка — Аналитика");
            }
        }

        
        private async void BtnExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (_current == null)
            {
                MessageBox.Show("Сначала сформируйте отчёт.", "Экспорт PDF");
                return;
            }

            try
            {
                tbStatus.Text = "Подготовка PDF...";

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Сохранить отчёт как PDF",
                    Filter = "PDF файл (*.pdf)|*.pdf",
                    FileName = $"report_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                };

                if (dlg.ShowDialog() != true)
                {
                    tbStatus.Text = "Экспорт отменён";
                    return;
                }

                // Лист A4, размеры задаются в дюймах
                var ps = webView.CoreWebView2.Environment.CreatePrintSettings();
                ps.ShouldPrintBackgrounds = true;
                ps.ShouldPrintHeaderAndFooter = false;
                ps.PageWidth = 8.27;
                ps.PageHeight = 11.69;
                ps.MarginTop = 0.4;
                ps.MarginBottom = 0.4;
                ps.MarginLeft = 0.4;
                ps.MarginRight = 0.4;

                bool ok = await webView.CoreWebView2.PrintToPdfAsync(dlg.FileName, ps);

                tbStatus.Text = ok
                    ? $"PDF сохранён: {System.IO.Path.GetFileName(dlg.FileName)}"
                    : "Не удалось сохранить PDF";

                if (ok && MessageBox.Show("PDF сохранён. Открыть?", "Готово",
                        MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(dlg.FileName)
                        { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                tbStatus.Text = "Ошибка экспорта";
                MessageBox.Show(ex.Message, "Ошибка PDF");
            }
        }

        private void DateChanged(object? sender, SelectionChangedEventArgs e)
        {
            // Даты влияют только на отчёт по продажам
            if (_current != btnReport2 ||
                dpReportFrom.SelectedDate == null || dpReportTo.SelectedDate == null ||
                dpReportFrom.SelectedDate > dpReportTo.SelectedDate)
                return;

            BtnReport2_Click(btnReport2, new RoutedEventArgs());
        }

        private async void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (_current == null)
            {
                MessageBox.Show("Сначала сформируйте отчёт.", "Печать");
                return;
            }

            try
            {
                await webView.ExecuteScriptAsync("window.print();");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка печати");
            }
        }
    }
}
