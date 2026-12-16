using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace practica
{
    public class OrderFilter
    {
        public int? TypeId { get; set; }
        public string? Status { get; set; }
        public int? BuyerId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
    }

    public class AggregateStats
    {
        public int CountOrders { get; set; }
        public decimal SumRevenue { get; set; }
        public decimal AvgPrice { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public int TotalStock { get; set; }
    }

    public class MonthPoint
    {
        public string Label { get; set; } = "";
        public double Value { get; set; }
    }

    public class NameValue
    {
        public string Name { get; set; } = "";
        public double Value { get; set; }
    }

    public class DashboardRepository
    {
        private readonly string _conn;
        public DashboardRepository(string connectionString) => _conn = connectionString;

       
        private (string whereStr, List<(string, object)> parms) BuildWhere(OrderFilter f)
        {
            var where = new List<string>();
            var parms = new List<(string, object)>();

            if (f.TypeId.HasValue && f.TypeId != 0)
            {
                where.Add("o.ID_type_dress = @typeId");
                parms.Add(("@typeId", f.TypeId.Value));
            }
            if (!string.IsNullOrEmpty(f.Status) && f.Status != "Все")
            {
                where.Add("o.Status_order = @status");
                parms.Add(("@status", f.Status));
            }
            if (f.BuyerId.HasValue && f.BuyerId != 0)
            {
                where.Add("o.ID_buyer = @buyerId");
                parms.Add(("@buyerId", f.BuyerId.Value));
            }
            if (f.DateFrom.HasValue)
            {
                where.Add("o.Date_order >= @dateFrom");
                parms.Add(("@dateFrom", f.DateFrom.Value));
            }
            if (f.DateTo.HasValue)
            {
                where.Add("o.Date_order <= @dateTo");
                parms.Add(("@dateTo", f.DateTo.Value));
            }

            
            if (f.PriceFrom.HasValue)
            {
                where.Add(@"EXISTS (
                    SELECT 1 FROM Dress d
                    WHERE d.ID_type_dress = o.ID_type_dress
                      AND d.Price_dress >= @pFrom)");
                parms.Add(("@pFrom", f.PriceFrom.Value));
            }
            if (f.PriceTo.HasValue)
            {
                where.Add(@"EXISTS (
                    SELECT 1 FROM Dress d
                    WHERE d.ID_type_dress = o.ID_type_dress
                      AND d.Price_dress <= @pTo)");
                parms.Add(("@pTo", f.PriceTo.Value));
            }

            var whereStr = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";
            return (whereStr, parms);
        }

        private SqlCommand MakeCmd(SqlConnection cn, string sql,
            List<(string name, object val)> parms)
        {
            var cmd = new SqlCommand(sql, cn);
            foreach (var (n, v) in parms) cmd.Parameters.AddWithValue(n, v);
            return cmd;
        }

        public DataTable GetOrders(OrderFilter f)
        {
            var (whereStr, parms) = BuildWhere(f);
            var sql = $@"
    SELECT
        o.ID_order                                          AS [№ заказа],
        b.buyer_name                                        AS [Покупатель],
        t.Type_dress                                        AS [Тип платья],
        CONVERT(varchar(10), o.Date_order, 104)             AS [Дата],
        o.Status_order                                      AS [Статус],
        ISNULL(
            (SELECT CAST(AVG(d.Price_dress) AS DECIMAL(10,2))
             FROM Dress d WHERE d.ID_type_dress = o.ID_type_dress),
            0)                                              AS [Средняя цена]
    FROM Order_c o
    JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
    JOIN Buyer b         ON b.ID_buyer          = o.ID_buyer
    {whereStr}
    ORDER BY o.Date_order DESC";

            using var cn = new SqlConnection(_conn);
            cn.Open();
            var dt = new DataTable();
            new SqlDataAdapter(MakeCmd(cn, sql, parms)).Fill(dt);
            return dt;
        }

        
        public AggregateStats GetStats(OrderFilter f)
        {
            var (whereStr, parms) = BuildWhere(f);

            
            var sql = $@"
                SELECT
                    COUNT(*)  AS cnt,
                    (SELECT ISNULL(MIN(d2.Price_dress), 0)
                     FROM Dress d2
                     WHERE d2.ID_type_dress IN
                           (SELECT o2.ID_type_dress FROM Order_c o2
                            JOIN Type_of_dress t2 ON t2.ID_Type_of_dress = o2.ID_type_dress
                            JOIN Buyer b2         ON b2.ID_buyer          = o2.ID_buyer
                            {whereStr.Replace("o.", "o2.").Replace("t.", "t2.").Replace("b.", "b2.")})) AS min_p,
                    (SELECT ISNULL(MAX(d2.Price_dress), 0)
                     FROM Dress d2
                     WHERE d2.ID_type_dress IN
                           (SELECT o2.ID_type_dress FROM Order_c o2
                            JOIN Type_of_dress t2 ON t2.ID_Type_of_dress = o2.ID_type_dress
                            JOIN Buyer b2         ON b2.ID_buyer          = o2.ID_buyer
                            {whereStr.Replace("o.", "o2.").Replace("t.", "t2.").Replace("b.", "b2.")})) AS max_p,
                    (SELECT ISNULL(AVG(d2.Price_dress), 0)
                     FROM Dress d2
                     WHERE d2.ID_type_dress IN
                           (SELECT o2.ID_type_dress FROM Order_c o2
                            JOIN Type_of_dress t2 ON t2.ID_Type_of_dress = o2.ID_type_dress
                            JOIN Buyer b2         ON b2.ID_buyer          = o2.ID_buyer
                            {whereStr.Replace("o.", "o2.").Replace("t.", "t2.").Replace("b.", "b2.")})) AS avg_p
                FROM Order_c o
                JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
                JOIN Buyer b         ON b.ID_buyer          = o.ID_buyer
                {whereStr}";

            var revSql = @"
                SELECT ISNULL(SUM(r.receipt_product_amount * d.Price_dress), 0)
                FROM Receipt r
                JOIN Dress d ON d.ID_dress = r.ID_dress";

            // С фильтрами: сумма проданных заказов, подходящих под них
            if (whereStr.Length > 0)
                revSql = $@"
                SELECT ISNULL(SUM(x.amount), 0)
                FROM (
                    SELECT CASE WHEN o.ID_receipt IS NOT NULL THEN COALESCE(
                        (SELECT SUM(oi.Quantity * oi.Price)
                         FROM Order_Item oi WHERE oi.ID_order = o.ID_order),
                        (SELECT r.receipt_product_amount * rd.Price_dress
                         FROM Receipt r JOIN Dress rd ON rd.ID_dress = r.ID_dress
                         WHERE r.ID_number = o.ID_receipt)) END AS amount
                    FROM Order_c o
                    JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
                    JOIN Buyer b         ON b.ID_buyer          = o.ID_buyer
                    {whereStr}
                ) x";

            var stockSql = "SELECT ISNULL(SUM(remainings), 0) FROM Accounting_journal";

            using var cn = new SqlConnection(_conn);
            cn.Open();

            var stats = new AggregateStats();
            using (var reader = MakeCmd(cn, sql, parms).ExecuteReader())
            {
                if (reader.Read())
                {
                    stats.CountOrders = Convert.ToInt32(reader["cnt"]);
                    stats.MinPrice = Convert.ToDecimal(reader["min_p"]);
                    stats.MaxPrice = Convert.ToDecimal(reader["max_p"]);
                    stats.AvgPrice = Convert.ToDecimal(reader["avg_p"]);
                }
            }
            stats.SumRevenue = Convert.ToDecimal(
                MakeCmd(cn, revSql, parms).ExecuteScalar());
            stats.TotalStock = Convert.ToInt32(
                new SqlCommand(stockSql, cn).ExecuteScalar());
            return stats;
        }

        
        public List<NameValue> GetOrdersByStatus(OrderFilter f)
        {
            var (whereStr, parms) = BuildWhere(f);
            var sql = $@"
                SELECT o.Status_order AS nm, COUNT(*) AS cnt
                FROM Order_c o
                JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
                JOIN Buyer b         ON b.ID_buyer          = o.ID_buyer
                {whereStr}
                GROUP BY o.Status_order";

            using var cn = new SqlConnection(_conn);
            cn.Open();
            var list = new List<NameValue>();
            using var reader = MakeCmd(cn, sql, parms).ExecuteReader();
            while (reader.Read())
                list.Add(new NameValue
                {
                    Name = reader["nm"].ToString()!,
                    Value = Convert.ToDouble(reader["cnt"])
                });
            return list;
        }

        
        public List<NameValue> GetTopDressSales()
        {
            var sql = @"
                SELECT TOP 6
                    d.Name_dress AS nm,
                    SUM(r.receipt_product_amount) AS total
                FROM Receipt r
                JOIN Dress d ON d.ID_dress = r.ID_dress
                GROUP BY d.Name_dress
                ORDER BY total DESC";

            using var cn = new SqlConnection(_conn);
            cn.Open();
            var list = new List<NameValue>();
            using var reader = new SqlCommand(sql, cn).ExecuteReader();
            while (reader.Read())
                list.Add(new NameValue
                {
                    Name = reader["nm"].ToString()!,
                    Value = Convert.ToDouble(reader["total"])
                });
            return list;
        }

        
        public List<MonthPoint> GetOrdersByMonth(OrderFilter f)
        {
            var (whereStr, parms) = BuildWhere(f);
            var sql = $@"
                SELECT
                    YEAR(o.Date_order)  AS yr,
                    MONTH(o.Date_order) AS mn,
                    COUNT(*)            AS cnt
                FROM Order_c o
                JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
                JOIN Buyer b         ON b.ID_buyer          = o.ID_buyer
                {whereStr}
                GROUP BY YEAR(o.Date_order), MONTH(o.Date_order)
                ORDER BY yr, mn";

            using var cn = new SqlConnection(_conn);
            cn.Open();
            var list = new List<MonthPoint>();
            using var reader = MakeCmd(cn, sql, parms).ExecuteReader();
            while (reader.Read())
                list.Add(new MonthPoint
                {
                    Label = $"{Convert.ToInt32(reader["mn"]):D2}.{Convert.ToInt32(reader["yr"])}",
                    Value = Convert.ToDouble(reader["cnt"])
                });
            return list;
        }

        
        public DataTable GetDressTypes()
        {
            using var cn = new SqlConnection(_conn);
            cn.Open();
            var dt = new DataTable();
            new SqlDataAdapter(
                "SELECT ID_Type_of_dress, Type_dress FROM Type_of_dress ORDER BY Type_dress", cn)
                .Fill(dt);
            return dt;
        }

        public DataTable GetBuyers()
        {
            using var cn = new SqlConnection(_conn);
            cn.Open();
            var dt = new DataTable();
            new SqlDataAdapter(
                "SELECT ID_buyer, buyer_name FROM Buyer ORDER BY buyer_name", cn)
                .Fill(dt);
            return dt;
        }
    }
}