using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace practica
{
    public partial class ReportsWindow : Window
    {
        private readonly string _connectionString;
        private bool _webViewReady = false;
        private string _currentHtml = "";

        public ReportsWindow(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
            InitWebView();
        }

        private async void InitWebView()
        {
            try
            {
                await webView.EnsureCoreWebView2Async();
                _webViewReady = true;
                ShowHtml(WelcomePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка WebView2: " + ex.Message);
            }
        }

        private void ShowHtml(string html)
        {
            _currentHtml = html;
            if (_webViewReady && webView.CoreWebView2 != null)
                webView.NavigateToString(html);
        }

        // ─── CSS ─────────────────────────────────────────────
        private static string Css() => @"
        <style>
            * { box-sizing: border-box; }
            body {
                font-family: Georgia, serif;
                background: linear-gradient(135deg, #FFF8F8, #FDF0F5);
                padding: 28px;
                color: #3A2040;
                margin: 0;
            }
            .wrap { max-width: 1100px; margin: auto; }

            .header {
                background: linear-gradient(90deg, #C9A96E, #D4A0B5, #B8A0C8);
                padding: 18px 24px;
                border-radius: 12px;
                color: white;
                margin-bottom: 20px;
            }
            .header h2 { margin: 0 0 4px; font-size: 20px; }
            .header .sub { font-size: 12px; opacity: 0.85; }

            .stats { display: flex; gap: 12px; margin-bottom: 20px; flex-wrap: wrap; }
            .stat {
                background: white;
                padding: 16px 20px;
                border-radius: 10px;
                flex: 1;
                min-width: 140px;
                text-align: center;
                box-shadow: 0 2px 8px rgba(0,0,0,0.07);
            }
            .stat .num { font-size: 26px; font-weight: bold; color: #9080C0; }
            .stat .lbl { font-size: 11px; color: #999; margin-top: 4px; }

            table {
                width: 100%;
                border-collapse: collapse;
                background: white;
                border-radius: 10px;
                overflow: hidden;
                box-shadow: 0 2px 8px rgba(0,0,0,0.07);
                margin-bottom: 20px;
            }
            th, td { padding: 10px 14px; border-bottom: 1px solid #f0e0ec; font-size: 12px; }
            th { background: #f3e6f5; color: #5A3060; font-weight: bold; text-align: left; }
            tr:last-child td { border-bottom: none; }
            tr:hover td { background: #fef0f8; }

            .badge {
                padding: 3px 10px;
                border-radius: 10px;
                font-size: 11px;
                display: inline-block;
                font-weight: bold;
            }
            .arrived    { background: #d4f0d4; color: #2a7a2a; }
            .road       { background: #fff0d0; color: #8a6a00; }
            .stock      { background: #d0e8ff; color: #1a4a8a; }

            .section-title {
                color: #6A3080;
                font-size: 15px;
                font-weight: bold;
                margin: 22px 0 10px;
                padding-bottom: 6px;
                border-bottom: 2px solid #EDD5E8;
            }

            .bar-wrap {
                background: #EDD5E8;
                border-radius: 4px;
                overflow: hidden;
                height: 18px;
            }
            .bar-fill {
                background: linear-gradient(90deg, #B8A0C8, #D4A0B5);
                height: 100%;
                display: flex;
                align-items: center;
                padding-left: 6px;
                font-size: 10px;
                color: white;
                min-width: 24px;
            }

            .footer {
                text-align: center;
                margin-top: 24px;
                font-size: 11px;
                color: #bbb;
            }

            .welcome {
                display: flex;
                justify-content: center;
                align-items: center;
                height: 65vh;
                flex-direction: column;
                color: #C0A0C8;
            }
            .welcome .icon { font-size: 56px; margin-bottom: 16px; }
            .welcome .txt  { font-size: 17px; }
            .welcome .sub  { font-size: 12px; margin-top: 8px; color: #D4B8D4; }

            .no-data {
                text-align: center;
                padding: 40px;
                color: #C0A0C8;
                font-size: 14px;
                background: white;
                border-radius: 10px;
            }
        </style>";

        private string WelcomePage() =>
            $"<html><head><meta charset='utf-8'>{Css()}</head><body>" +
            "<div class='welcome'>" +
            "<div class='icon'>📋</div>" +
            "<div class='txt'>Выберите отчёт</div>" +
            "<div class='sub'>Каталог · Продажи за период · Аналитика</div>" +
            "</div></body></html>";

        // ─────────────────────────────────────────────────────
        // ОТЧЁТ 1 — Каталог платьев
        // ─────────────────────────────────────────────────────
        private async void BtnReport1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                tbStatus.Text = "⏳ Загрузка каталога...";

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

                var sb = new StringBuilder();
                sb.Append($"<html><head><meta charset='utf-8'>{Css()}</head><body><div class='wrap'>");
                sb.Append("<div class='header'>" +
                          "<h2>📋 Каталог платьев</h2>" +
                          $"<div class='sub'>Всего записей: {dt.Rows.Count}</div>" +
                          "</div>");

                // Карточки статистики
                if (dtStats.Rows.Count > 0)
                {
                    var s = dtStats.Rows[0];
                    sb.Append("<div class='stats'>");
                    sb.Append($"<div class='stat'><div class='num'>{s["total"]}</div><div class='lbl'>Платьев в каталоге</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{Convert.ToDecimal(s["min_price"]):N0} ₽</div><div class='lbl'>Минимальная цена</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{Convert.ToDecimal(s["max_price"]):N0} ₽</div><div class='lbl'>Максимальная цена</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{Convert.ToDouble(s["avg_price"]):N0} ₽</div><div class='lbl'>Средняя цена</div></div>");
                    sb.Append("</div>");
                }

                // Таблица
                sb.Append("<table>");
                sb.Append("<tr><th>#</th><th>Название</th><th>Тип</th><th>Цвет</th>" +
                          "<th>Материал</th><th>Производитель</th>" +
                          "<th>Дата пошива</th><th>Цена</th></tr>");

                int i = 1;
                foreach (DataRow r in dt.Rows)
                {
                    var date = r["Date_of_manufactured"] is DBNull
                        ? "—"
                        : Convert.ToDateTime(r["Date_of_manufactured"]).ToString("dd.MM.yyyy");

                    sb.Append($"<tr>" +
                              $"<td>{i++}</td>" +
                              $"<td><b>{r["Name_dress"]}</b></td>" +
                              $"<td>{r["Type_dress"]}</td>" +
                              $"<td>{r["Color_dress"]}</td>" +
                              $"<td>{r["Material"]}</td>" +
                              $"<td>{r["Manufacturer"]}</td>" +
                              $"<td>{date}</td>" +
                              $"<td><b>{Convert.ToDecimal(r["Price_dress"]):N2} ₽</b></td>" +
                              "</tr>");
                }

                sb.Append("</table>");
                sb.Append($"<div class='footer'>Сформировано: {DateTime.Now:dd.MM.yyyy HH:mm}</div>");
                sb.Append("</div></body></html>");

                ShowHtml(sb.ToString());
                tbStatus.Text = $"✅ Каталог: {dt.Rows.Count} платьев";
            }
            catch (Exception ex)
            {
                tbStatus.Text = "❌ Ошибка";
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

                tbStatus.Text = $"⏳ Загрузка продаж {dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}...";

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

                // ── Строим HTML ───────────────────────────────────────
                var sb = new StringBuilder();
                sb.Append($"<html><head><meta charset='utf-8'>{Css()}</head>" +
                          "<body style='background:white'><div class='wrap'>");

                sb.Append("<div class='header'>" +
                          "<h2>🔎 Продажи за период</h2>" +
                          $"<div class='sub'>{dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}</div>" +
                          "</div>");

                // Карточки итогов
                if (dtSum.Rows.Count > 0)
                {
                    var s = dtSum.Rows[0];
                    sb.Append("<div class='stats'>");
                    sb.Append($"<div class='stat'>" +
                              $"<div class='num'>{s["cnt_receipts"]}</div>" +
                              $"<div class='lbl'>Чеков выбито</div></div>");
                    sb.Append($"<div class='stat'>" +
                              $"<div class='num'>{s["total_qty"]}</div>" +
                              $"<div class='lbl'>Платьев продано</div></div>");
                    sb.Append($"<div class='stat'>" +
                              $"<div class='num'>{Convert.ToDecimal(s["total_revenue"]):N0} ₽</div>" +
                              $"<div class='lbl'>Общая выручка</div></div>");
                    sb.Append("</div>");
                }

                // Топ платьев
                if (dtTop.Rows.Count > 0)
                {
                    sb.Append("<div class='section-title'>🏆 Топ платьев по выручке</div>");
                    sb.Append("<table><tr><th>#</th><th>Платье</th>" +
                              "<th>Кол-во</th><th>Выручка</th></tr>");
                    int rank = 1;
                    foreach (DataRow r in dtTop.Rows)
                    {
                        sb.Append($"<tr>" +
                                  $"<td>{rank++}</td>" +
                                  $"<td><b>{r["Name_dress"]}</b></td>" +
                                  $"<td>{r["qty"]} шт.</td>" +
                                  $"<td><b>{Convert.ToDecimal(r["revenue"]):N2} ₽</b></td>" +
                                  "</tr>");
                    }
                    sb.Append("</table>");
                }

                // Детализация
                sb.Append("<div class='section-title'>📄 Все продажи за период</div>");

                if (dtDetail.Rows.Count == 0)
                {
                    sb.Append("<div class='no-data'>" +
                              "За выбранный период продаж не найдено</div>");
                }
                else
                {
                    sb.Append("<table><tr>" +
                              "<th>#</th><th>Чек</th><th>Дата</th><th>Время</th>" +
                              "<th>Платье</th><th>Цвет</th><th>Тип</th>" +
                              "<th>Кол-во</th><th>Цена</th><th>Итого</th>" +
                              "<th>Касса</th></tr>");

                    int i = 1;
                    foreach (DataRow r in dtDetail.Rows)
                    {
                        sb.Append($"<tr>" +
                                  $"<td>{i++}</td>" +
                                  $"<td>{r["ID_number"]}</td>" +
                                  $"<td>{Convert.ToDateTime(r["receipt_data"]):dd.MM.yyyy}</td>" +
                                  $"<td>{r["receipt_time"]}</td>" +
                                  $"<td><b>{r["Name_dress"]}</b></td>" +
                                  $"<td>{r["Color_dress"]}</td>" +
                                  $"<td>{r["Type_dress"]}</td>" +
                                  $"<td>{r["qty"]} шт.</td>" +
                                  $"<td>{Convert.ToDecimal(r["Price_dress"]):N2} ₽</td>" +
                                  $"<td><b>{Convert.ToDecimal(r["line_total"]):N2} ₽</b></td>" +
                                  $"<td>#{r["register_number"]}</td>" +
                                  "</tr>");
                    }
                    sb.Append("</table>");
                }

                sb.Append($"<div class='footer'>" +
                          $"Сформировано: {DateTime.Now:dd.MM.yyyy HH:mm}</div>");
                sb.Append("</div></body></html>");

                ShowHtml(sb.ToString());
                tbStatus.Text = $"✅ Найдено {dtDetail.Rows.Count} продаж " +
                                $"за {dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}";
            }
            catch (Exception ex)
            {
                tbStatus.Text = "❌ Ошибка";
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
                tbStatus.Text = "⏳ Загрузка аналитики...";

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

                // ─── Строим HTML ───
                var sb = new StringBuilder();
                sb.Append($"<html><head><meta charset='utf-8'>{Css()}</head><body><div class='wrap'>");
                sb.Append("<div class='header'>" +
                          "<h2>📈 Аналитический отчёт</h2>" +
                          $"<div class='sub'>Данные на {DateTime.Now:dd.MM.yyyy}</div>" +
                          "</div>");

                // Главные цифры
                if (dtMain.Rows.Count > 0)
                {
                    var m = dtMain.Rows[0];
                    sb.Append("<div class='stats'>");
                    sb.Append($"<div class='stat'><div class='num'>{m["dresses"]}</div><div class='lbl'>Платьев в каталоге</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{m["orders"]}</div><div class='lbl'>Заказов всего</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{m["buyers"]}</div><div class='lbl'>Покупателей</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{m["receipts"]}</div><div class='lbl'>Чеков выбито</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{Convert.ToDecimal(m["total_revenue"]):N0} ₽</div><div class='lbl'>Общая выручка</div></div>");
                    sb.Append($"<div class='stat'><div class='num'>{m["total_stock"]}</div><div class='lbl'>Остатков на складе</div></div>");
                    sb.Append("</div>");
                }

                // Материалы
                if (dtMat.Rows.Count > 0)
                {
                    int totalDresses = 0;
                    foreach (DataRow r in dtMat.Rows)
                        totalDresses += Convert.ToInt32(r["cnt"]);

                    sb.Append("<div class='section-title'>🧵 Платья по материалу</div>");
                    sb.Append("<table><tr><th>Материал</th><th>Кол-во</th>" +
                              "<th>Средняя цена</th><th>Доля</th></tr>");
                    foreach (DataRow r in dtMat.Rows)
                    {
                        int cnt = Convert.ToInt32(r["cnt"]);
                        double pct = totalDresses > 0 ? cnt * 100.0 / totalDresses : 0;
                        sb.Append($"<tr>" +
                                  $"<td><b>{r["Material"]}</b></td>" +
                                  $"<td>{cnt} шт.</td>" +
                                  $"<td>{Convert.ToDecimal(r["avg_price"]):N0} ₽</td>" +
                                  $"<td><div class='bar-wrap'>" +
                                  $"<div class='bar-fill' style='width:{pct:F0}%'>{pct:F0}%</div>" +
                                  $"</div></td></tr>");
                    }
                    sb.Append("</table>");
                }

                
                sb.Append("<div style='display:flex;gap:16px;margin-bottom:20px'>");

                if (dtTypes.Rows.Count > 0)
                {
                    sb.Append("<div style='flex:1'><div class='section-title'>👗 Платья по типам</div>");
                    sb.Append("<table><tr><th>Тип</th><th>Кол-во</th></tr>");
                    foreach (DataRow r in dtTypes.Rows)
                        sb.Append($"<tr><td>{r["Type_dress"]}</td><td>{r["cnt"]} шт.</td></tr>");
                    sb.Append("</table></div>");
                }

                if (dtOrders.Rows.Count > 0)
                {
                    sb.Append("<div style='flex:1'><div class='section-title'>📦 Заказы по статусам</div>");
                    sb.Append("<table><tr><th>Статус</th><th>Кол-во</th></tr>");
                    foreach (DataRow r in dtOrders.Rows)
                    {
                        string st = r["Status_order"].ToString();
                        string bc = st switch
                        {
                            "Arrived" => "arrived",
                            "On the road" => "road",
                            "In stock" => "stock",
                            _ => ""
                        };
                        sb.Append($"<tr><td><span class='badge {bc}'>{st}</span></td>" +
                                  $"<td>{r["cnt"]}</td></tr>");
                    }
                    sb.Append("</table></div>");
                }

                sb.Append("</div>"); // закрываем flex

                
                if (dtMfr.Rows.Count > 0)
                {
                    sb.Append("<div class='section-title'>🏭 Топ производителей</div>");
                    sb.Append("<table><tr><th>#</th><th>Производитель</th>" +
                              "<th>Платьев</th><th>Средняя цена</th></tr>");
                    int i = 1;
                    foreach (DataRow r in dtMfr.Rows)
                        sb.Append($"<tr><td>{i++}</td><td><b>{r["Manufacturer"]}</b></td>" +
                                  $"<td>{r["cnt"]} шт.</td>" +
                                  $"<td>{Convert.ToDecimal(r["avg_price"]):N0} ₽</td></tr>");
                    sb.Append("</table>");
                }

                
                if (dtStock.Rows.Count > 0)
                {
                    sb.Append("<div class='section-title'>🏪 Остатки на складе</div>");
                    sb.Append("<table><tr><th>Платье</th><th>Остаток (шт.)</th></tr>");
                    foreach (DataRow r in dtStock.Rows)
                    {
                        int stock = Convert.ToInt32(r["stock"]);
                        string color = stock == 0 ? "color:#C04060" :
                                       stock < 5 ? "color:#C08020" : "color:#208040";
                        sb.Append($"<tr><td>{r["Name_dress"]}</td>" +
                                  $"<td style='{color};font-weight:bold'>{stock}</td></tr>");
                    }
                    sb.Append("</table>");
                }

                sb.Append($"<div class='footer'>Сформировано: {DateTime.Now:dd.MM.yyyy HH:mm}</div>");
                sb.Append("</div></body></html>");

                ShowHtml(sb.ToString());
                tbStatus.Text = "✅ Аналитика загружена";
            }
            catch (Exception ex)
            {
                tbStatus.Text = "❌ Ошибка";
                MessageBox.Show(ex.Message, "Ошибка — Аналитика");
            }
        }

        
        private async void BtnExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentHtml) || _currentHtml.Contains("Выберите отчёт"))
            {
                MessageBox.Show("Сначала сформируйте отчёт.", "Экспорт PDF");
                return;
            }

            try
            {
                tbStatus.Text = "⏳ Подготовка PDF...";

                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Сохранить отчёт как PDF",
                    Filter = "PDF файл (*.pdf)|*.pdf",
                    FileName = $"report_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                };

                if (dlg.ShowDialog() != true)
                {
                    tbStatus.Text = "✨ Экспорт отменён";
                    return;
                }

                var ps = webView.CoreWebView2.Environment.CreatePrintSettings();
                ps.ShouldPrintBackgrounds = true;
                ps.ShouldPrintHeaderAndFooter = false;
                ps.PageWidth = 21.59;
                ps.PageHeight = 27.94;
                ps.MarginTop = 1.0;
                ps.MarginBottom = 1.0;
                ps.MarginLeft = 1.0;
                ps.MarginRight = 1.0;

                bool ok = await webView.CoreWebView2.PrintToPdfAsync(dlg.FileName, ps);

                tbStatus.Text = ok
                    ? $"✅ PDF сохранён: {System.IO.Path.GetFileName(dlg.FileName)}"
                    : "❌ Не удалось сохранить PDF";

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
                tbStatus.Text = "❌ Ошибка экспорта";
                MessageBox.Show(ex.Message, "Ошибка PDF");
            }

            await webView.ExecuteScriptAsync("window.print();");
        }

        private void DateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dpReportFrom == null || dpReportTo == null)
                return;

            if (dpReportFrom.SelectedDate == null || dpReportTo.SelectedDate == null)
                return;

            if (dpReportFrom.SelectedDate > dpReportTo.SelectedDate)
                return;

            if (!_webViewReady)
                return;

            BtnReport2_Click(this, new RoutedEventArgs());
        }

        private async void BtnPreview_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_webViewReady || webView.CoreWebView2 == null)
                {
                    MessageBox.Show("WebView2 ещё не загружен.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(_currentHtml) ||
                    _currentHtml.Contains("Выберите отчёт"))
                {
                    MessageBox.Show("Сначала сформируйте отчёт.");
                    return;
                }

                // Обновляем HTML
                ShowHtml(_currentHtml);

                
                await Task.Delay(300);

                // Открываем системный предпросмотр/печать
                await webView.ExecuteScriptAsync("window.print();");

                tbStatus.Text = "👁 Открыт предпросмотр печати";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка предпросмотра");
            }
        }

        private async void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_webViewReady)
                    return;

                await webView.ExecuteScriptAsync("window.print();");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}