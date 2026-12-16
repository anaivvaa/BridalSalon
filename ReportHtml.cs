using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;

namespace practica
{
    // Разметка отчётов: цифры, диаграммы и таблицы. Без обращений к базе и окнам.
    internal static class ReportHtml
    {
        private const string Accent = "#5B4B7A";
        private const string Low = "#B7791F";
        private const string Empty = "#B3403A";
        private static readonly string[] Palette =
            { Accent, "#B08D57", "#A698BF", "#6B8F8A", "#C4868F", "#9AA0A6" };

        private sealed record Item(string Label, double Value, string Text, string Color = Accent);

        // ── Каталог ─────────────────────────────────────────
        public static string Catalog(DataTable stats, DataTable dresses, DateTime now)
        {
            var page = Begin("Каталог платьев", $"На {now:dd.MM.yyyy}");
            var rows = Rows(dresses);

            if (stats.Rows.Count > 0 && rows.Count > 0)
            {
                var s = stats.Rows[0];
                Figures(page,
                    ("Платьев в каталоге", $"{s["total"]}"),
                    ("Минимальная цена", Money(Num(s["min_price"]))),
                    ("Средняя цена", Money(Num(s["avg_price"]))),
                    ("Максимальная цена", Money(Num(s["max_price"]))));

                var byType = rows.GroupBy(r => r["Type_dress"].ToString()!).ToList();

                page.Append("<div class='grid'>");
                Section(page, "Количество по типам", Bars(byType
                    .OrderByDescending(g => g.Count())
                    .Select(g => new Item(g.Key, g.Count(), $"{g.Count()} шт."))));
                Section(page, "Средняя цена по типам", Bars(byType
                    .Select(g => (g.Key, Avg: g.Average(r => Num(r["Price_dress"]))))
                    .OrderByDescending(x => x.Avg)
                    .Select(x => new Item(x.Key, x.Avg, Money(x.Avg)))));
                page.Append("</div>");
            }

            Table(page, "Все платья",
                new[] { "Название", "Тип", "Цвет", "Материал", "Производитель", "Дата пошива", "Цена" },
                rows.Select(r => new[]
                {
                    Text(r["Name_dress"]), Text(r["Type_dress"]), Text(r["Color_dress"]),
                    Text(r["Material"]), Text(r["Manufacturer"]),
                    r["Date_of_manufactured"] is DBNull
                        ? "—"
                        : Convert.ToDateTime(r["Date_of_manufactured"]).ToString("dd.MM.yyyy"),
                    Money(Num(r["Price_dress"]))
                }),
                rightFrom: 6);

            return End(page, now);
        }

        // ── Продажи за период ───────────────────────────────
        public static string Sales(DateTime from, DateTime to,
            DataTable totals, DataTable detail, DataTable top, DateTime now)
        {
            var page = Begin("Продажи за период", $"{from:dd.MM.yyyy} — {to:dd.MM.yyyy}");
            var rows = Rows(detail);

            if (totals.Rows.Count > 0)
            {
                var s = totals.Rows[0];
                double revenue = Num(s["total_revenue"]);
                int receipts = Convert.ToInt32(s["cnt_receipts"]);
                Figures(page,
                    ("Выручка", Money(revenue)),
                    ("Чеков", $"{receipts}"),
                    ("Продано платьев", $"{s["total_qty"]}"),
                    ("Средний чек", receipts == 0 ? "—" : Money(revenue / receipts)));
            }

            if (rows.Count == 0)
            {
                page.Append("<p class='empty'>За выбранный период продаж нет.</p>");
                return End(page, now);
            }

            var (step, points) = ByPeriod(rows, from, to);
            Section(page, "Выручка " + step, Columns(points));

            page.Append("<div class='grid'>");
            Section(page, "Пять платьев с наибольшей выручкой", Bars(Rows(top)
                .Select(r => new Item(r["Name_dress"].ToString()!,
                    Num(r["revenue"]), Money(Num(r["revenue"]))))));
            Section(page, "Выручка по типам платьев", Donut(rows
                .GroupBy(r => r["Type_dress"].ToString()!)
                .Select(g => (g.Key, Sum: g.Sum(r => Num(r["line_total"]))))
                .OrderByDescending(x => x.Sum)
                .Select(x => new Item(x.Key, x.Sum, Money(x.Sum)))));
            page.Append("</div>");

            Table(page, "Все продажи",
                new[] { "Чек", "Дата", "Время", "Платье", "Тип", "Касса", "Кол-во", "Цена", "Сумма" },
                rows.Select(r => new[]
                {
                    Text(r["ID_number"]),
                    Convert.ToDateTime(r["receipt_data"]).ToString("dd.MM.yyyy"),
                    Text(r["receipt_time"]), Text(r["Name_dress"]), Text(r["Type_dress"]),
                    Text(r["register_number"]), Text(r["qty"]),
                    Money(Num(r["Price_dress"])), Money(Num(r["line_total"]))
                }),
                rightFrom: 6);

            return End(page, now);
        }

        // ── Аналитика ───────────────────────────────────────
        public static string Analytics(DataTable main, DataTable materials, DataTable types,
            DataTable orders, DataTable makers, DataTable stock, DateTime now)
        {
            var page = Begin("Аналитика", $"Данные на {now:dd.MM.yyyy}");

            if (main.Rows.Count > 0)
            {
                var m = main.Rows[0];
                Figures(page,
                    ("Общая выручка", Money(Num(m["total_revenue"]))),
                    ("Чеков", $"{m["receipts"]}"),
                    ("Заказов", $"{m["orders"]}"),
                    ("Покупателей", $"{m["buyers"]}"),
                    ("Платьев в каталоге", $"{m["dresses"]}"),
                    ("Остаток на складе", $"{m["total_stock"]}"));
            }

            page.Append("<div class='grid'>");

            Section(page, "Заказы по статусам", Donut(Rows(orders)
                .Select(r => new Item(StatusName(r["Status_order"].ToString()!),
                    Num(r["cnt"]), $"{r["cnt"]}"))));

            Section(page, "Платья по типам", Donut(Rows(types)
                .Select(r => new Item(r["Type_dress"].ToString()!,
                    Num(r["cnt"]), $"{r["cnt"]}"))));

            Section(page, "Платья по материалам", Bars(Rows(materials)
                .Select(r => new Item(r["Material"].ToString()!, Num(r["cnt"]),
                    $"{r["cnt"]} шт., в среднем {Money(Num(r["avg_price"]))}"))));

            Section(page, "Пять крупнейших производителей", Bars(Rows(makers)
                .Select(r => new Item(r["Manufacturer"].ToString()!, Num(r["cnt"]),
                    $"{r["cnt"]} шт., в среднем {Money(Num(r["avg_price"]))}"))));

            page.Append("</div>");

            Section(page, "Остатки на складе", Bars(Rows(stock).Select(r =>
            {
                double left = Num(r["stock"]);
                var color = left <= 0 ? Empty : left < 5 ? Low : Accent;
                var text = left <= 0 ? "нет в наличии" : $"{left:N0} шт.";
                return new Item(r["Name_dress"].ToString()!, left, text, color);
            })) + "<p class='note'>Жёлтым отмечено меньше 5 штук, красным — ноль.</p>");

            return End(page, now);
        }

        // ── Диаграммы ───────────────────────────────────────
        private static string Bars(IEnumerable<Item> source)
        {
            var items = source.ToList();
            if (items.Count == 0) return "<p class='empty'>Нет данных.</p>";

            double max = Math.Max(items.Max(i => i.Value), 1);
            var sb = new StringBuilder("<div class='bars'>");
            foreach (var i in items)
            {
                var width = Inv(Math.Max(i.Value, 0) * 100 / max);
                sb.Append($"<div class='bar'><div class='bar-head'><span>{Text(i.Label)}</span>" +
                          $"<span style='color:{(i.Color == Accent ? "#555" : i.Color)}'>{Text(i.Text)}</span></div>" +
                          $"<div class='track'><div style='width:{width}%;background:{i.Color}'></div></div></div>");
            }
            return sb.Append("</div>").ToString();
        }

        private static string Donut(IEnumerable<Item> source)
        {
            var items = source.Where(i => i.Value > 0).ToList();
            if (items.Count == 0) return "<p class='empty'>Нет данных.</p>";

            // Мелкие доли объединяются, чтобы цвета не повторялись
            if (items.Count > Palette.Length)
            {
                var rest = items.Skip(Palette.Length - 1).ToList();
                double sum = rest.Sum(i => i.Value);
                items = items.Take(Palette.Length - 1).ToList();
                bool money = rest[0].Text.EndsWith("₽");
                items.Add(new Item("Остальные", sum, money ? Money(sum) : $"{sum:N0}"));
            }

            double total = items.Sum(i => i.Value);
            double start = 0;
            var ring = new StringBuilder("<svg viewBox='0 0 42 42' class='donut'>");
            var legend = new StringBuilder("<div class='legend'>");

            for (int n = 0; n < items.Count; n++)
            {
                // Длина окружности радиуса 15.915 равна 100, поэтому доли идут в процентах
                double share = items[n].Value * 100 / total;
                ring.Append($"<circle cx='21' cy='21' r='15.915' fill='none' stroke='{Palette[n]}' " +
                            $"stroke-width='7' stroke-dasharray='{Inv(share)} {Inv(100 - share)}' " +
                            $"stroke-dashoffset='{Inv(25 - start)}'/>");
                legend.Append($"<div><i style='background:{Palette[n]}'></i>" +
                              $"<span>{Text(items[n].Label)}</span>" +
                              $"<b>{Text(items[n].Text)}</b><em>{share:F0}%</em></div>");
                start += share;
            }

            return "<div class='ring'>" + ring.Append("</svg>") + legend.Append("</div>") + "</div>";
        }

        private static string Columns(List<(string Label, double Value)> points)
        {
            const double width = 900, height = 260, left = 80, top = 20, bottom = 30;
            double plot = height - top - bottom;
            double limit = NiceLimit(points.Max(p => p.Value));
            double slot = (width - left) / points.Count;
            double bar = Math.Min(slot * 0.6, 48);

            var sb = new StringBuilder($"<svg viewBox='0 0 {Inv(width)} {Inv(height)}' class='columns'>");

            for (int n = 0; n <= 4; n++)
            {
                double y = top + plot - plot * n / 4;
                sb.Append($"<line x1='{Inv(left)}' x2='{Inv(width)}' y1='{Inv(y)}' y2='{Inv(y)}' stroke='#E6E6E6'/>" +
                          $"<text x='{Inv(left - 8)}' y='{Inv(y + 4)}' text-anchor='end'>{limit * n / 4:N0}</text>");
            }

            int every = (int)Math.Ceiling(points.Count / 12.0); // подписи не наезжают друг на друга
            for (int n = 0; n < points.Count; n++)
            {
                var (label, value) = points[n];
                double h = plot * value / limit;
                double x = left + slot * n + (slot - bar) / 2;
                sb.Append($"<rect x='{Inv(x)}' y='{Inv(top + plot - h)}' width='{Inv(bar)}' height='{Inv(h)}' fill='{Accent}'>" +
                          $"<title>{Text(label)}: {Money(value)}</title></rect>");
                if (n % every == 0)
                    sb.Append($"<text x='{Inv(x + bar / 2)}' y='{Inv(height - 8)}' text-anchor='middle'>{Text(label)}</text>");
            }

            return sb.Append("</svg>").ToString();
        }

        // Выручка по дням, месяцам или годам — в зависимости от длины периода
        private static (string, List<(string, double)>) ByPeriod(List<DataRow> rows, DateTime from, DateTime to)
        {
            int months = (to.Year - from.Year) * 12 + to.Month - from.Month + 1;

            (string step, Func<DateTime, DateTime> start, Func<DateTime, DateTime> next, string format) =
                (to - from).TotalDays <= 31
                    ? ("по дням", d => d.Date, d => d.AddDays(1), "dd.MM")
                    : months <= 36
                        ? ("по месяцам",
                           (Func<DateTime, DateTime>)(d => new DateTime(d.Year, d.Month, 1)),
                           (Func<DateTime, DateTime>)(d => d.AddMonths(1)), "MM.yy")
                        : ("по годам",
                           (Func<DateTime, DateTime>)(d => new DateTime(d.Year, 1, 1)),
                           (Func<DateTime, DateTime>)(d => d.AddYears(1)), "yyyy");

            var sums = rows
                .GroupBy(r => start(Convert.ToDateTime(r["receipt_data"])))
                .ToDictionary(g => g.Key, g => g.Sum(r => Num(r["line_total"])));

            var points = new List<(string, double)>();
            for (var d = start(from); d <= to; d = next(d))
                points.Add((d.ToString(format, CultureInfo.InvariantCulture),
                            sums.TryGetValue(d, out var v) ? v : 0));

            return (step, points);
        }

        // Ближайшее «круглое» значение сверху, чтобы деления шкалы были ровными
        private static double NiceLimit(double max)
        {
            if (max <= 0) return 4;
            double unit = Math.Pow(10, Math.Floor(Math.Log10(max)));
            foreach (var k in new[] { 1.0, 2, 4, 6, 8, 10 })
                if (max <= unit * k) return unit * k;
            return unit * 10;
        }

        // ── Общие части страницы ────────────────────────────
        private static StringBuilder Begin(string title, string subtitle) =>
            new StringBuilder("<!DOCTYPE html><html><head><meta charset='utf-8'>")
                .Append(Css)
                .Append("</head><body><main>")
                .Append($"<header><h1>{title}</h1><div>Свадебный салон · {subtitle}</div></header>");

        private static string End(StringBuilder page, DateTime now) =>
            page.Append($"<footer>Сформировано {now:dd.MM.yyyy HH:mm}</footer></main></body></html>")
                .ToString();

        private static void Figures(StringBuilder page, params (string Label, string Value)[] figures)
        {
            page.Append("<div class='figures'>");
            foreach (var (label, value) in figures)
                page.Append($"<div><span>{label}</span><b>{Text(value)}</b></div>");
            page.Append("</div>");
        }

        private static void Section(StringBuilder page, string title, string body) =>
            page.Append($"<section><h2>{title}</h2>{body}</section>");

        // Ячейки уже должны быть экранированы
        private static void Table(StringBuilder page, string title, string[] head,
            IEnumerable<string[]> rows, int rightFrom)
        {
            string Cls(int n) => n >= rightFrom ? " class='r'" : "";

            page.Append($"<h2>{title}</h2><table><thead><tr>");
            for (int n = 0; n < head.Length; n++)
                page.Append($"<th{Cls(n)}>{head[n]}</th>");
            page.Append("</tr></thead><tbody>");

            foreach (var row in rows)
            {
                page.Append("<tr>");
                for (int n = 0; n < row.Length; n++)
                    page.Append($"<td{Cls(n)}>{row[n]}</td>");
                page.Append("</tr>");
            }
            page.Append("</tbody></table>");
        }

        private static List<DataRow> Rows(DataTable table) => table.Rows.Cast<DataRow>().ToList();
        private static double Num(object value) => value is DBNull ? 0 : Convert.ToDouble(value);
        private static string Money(double value) => $"{value:N0} ₽";
        private static string Text(object value) => WebUtility.HtmlEncode(value.ToString() ?? "");
        // Для SVG и CSS дробная часть всегда через точку
        private static string Inv(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

        private static string StatusName(string status) => status switch
        {
            "Arrived" => "Прибыл",
            "On the road" => "В пути",
            "In stock" => "На складе",
            _ => status
        };

        private const string Css = @"<style>
            * { box-sizing: border-box; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
            body { margin: 0; padding: 28px 32px; background: #fff; color: #222;
                   font: 13px/1.45 'Segoe UI', Arial, sans-serif; }
            main { max-width: 960px; margin: auto; }
            header { border-bottom: 2px solid #222; padding-bottom: 10px; margin-bottom: 20px; }
            h1 { margin: 0; font-size: 22px; font-weight: 600; }
            header div, footer, .note, .empty { color: #777; font-size: 12px; }
            h2 { font-size: 14px; font-weight: 600; margin: 0 0 12px; }
            .figures { display: flex; flex-wrap: wrap; gap: 14px 0; margin-bottom: 28px; }
            .figures div { flex: 1 0 auto; padding: 0 18px; border-left: 1px solid #ddd; }
            .figures div:first-child { padding-left: 0; border-left: 0; }
            .figures span { display: block; color: #777; font-size: 12px; }
            .figures b { font-size: 20px; font-weight: 600; white-space: nowrap; }
            .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 0 40px; }
            section { margin-bottom: 30px; break-inside: avoid; min-width: 0; }
            .bar { margin-bottom: 9px; break-inside: avoid; }
            .bar-head { display: flex; justify-content: space-between; gap: 12px; margin-bottom: 3px; }
            .track { height: 8px; background: #F0F0F0; }
            .track div { height: 100%; }
            .ring { display: flex; align-items: center; gap: 16px; }
            .donut { width: 112px; height: 112px; flex: none; }
            .legend { flex: 1; min-width: 0; }
            .legend div { display: flex; align-items: center; gap: 8px; padding: 3px 0; }
            .legend i { width: 10px; height: 10px; flex: none; }
            .legend span { flex: 1; }
            .legend b { font-weight: 600; white-space: nowrap; }
            .legend em { font-style: normal; color: #777; width: 34px; text-align: right; }
            .columns { width: 100%; height: auto; }
            .columns text { font-size: 13px; fill: #777; }
            table { width: 100%; border-collapse: collapse; margin-bottom: 24px; font-size: 12px; }
            th { text-align: left; font-weight: 600; border-bottom: 1px solid #222; padding: 6px 8px 6px 0; }
            td { border-bottom: 1px solid #eee; padding: 6px 8px 6px 0; }
            th.r, td.r { text-align: right; white-space: nowrap; }
            tr { break-inside: avoid; }
            footer { border-top: 1px solid #ddd; padding-top: 8px; }
        </style>";
    }
}
