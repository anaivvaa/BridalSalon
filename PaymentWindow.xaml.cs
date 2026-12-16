using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Data.SqlClient;

namespace practica
{
    public partial class PaymentWindow : Window
    {
        private const string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        private readonly List<CartEntry> _cart;
        private readonly int _buyerId;
        private readonly decimal _total;

        private bool _updatingCard = false;
        private bool _updatingExpiry = false;

        public PaymentWindow(List<CartEntry> cart, int buyerId)
        {
            InitializeComponent();

            _cart = cart;
            _buyerId = buyerId;
            _total = cart.Sum(c => c.Subtotal);

            Loaded += (_, _) => FillData();

            
            tbCardNumber.TextChanged += (_, _) =>
            {
                if (_updatingCard) return;

                _updatingCard = true;

                string digits =
                    new string(tbCardNumber.Text
                        .Where(char.IsDigit)
                        .ToArray());

                if (digits.Length > 16)
                    digits = digits.Substring(0, 16);

                string formatted = string.Join(" ",
                    Enumerable.Range(0, (digits.Length + 3) / 4)
                    .Select(i =>
                        digits.Substring(
                            i * 4,
                            Math.Min(4, digits.Length - i * 4))));

                tbCardNumber.Text = formatted;
                tbCardNumber.CaretIndex = formatted.Length;

                _updatingCard = false;
            };

            // Формат MM/YY
            tbCardExpiry.TextChanged += (_, _) =>
            {
                if (_updatingExpiry) return;

                _updatingExpiry = true;

                string digits =
                    new string(tbCardExpiry.Text
                        .Where(char.IsDigit)
                        .ToArray());

                if (digits.Length > 4)
                    digits = digits.Substring(0, 4);

                string formatted =
                    digits.Length >= 3
                    ? digits.Substring(0, 2) + "/" + digits.Substring(2)
                    : digits;

                tbCardExpiry.Text = formatted;
                tbCardExpiry.CaretIndex = formatted.Length;

                _updatingExpiry = false;
            };
        }

        private void FillData()
        {
            tbAmount.Text = $"Итого: {_total:N0} ₽";

            foreach (var entry in _cart)
            {
                pnlItems.Children.Add(new TextBlock
                {
                    Text =
                        $"• {entry.Dress.Name}" +
                        (entry.Size > 0
                            ? $" (р.{entry.Size})"
                            : "") +
                        $" × {entry.Quantity} = {entry.Subtotal:N0} ₽",

                    FontSize = 12,
                    FontFamily = new FontFamily("Georgia"),
                    Foreground =
                        new SolidColorBrush(
                            Color.FromRgb(90, 48, 96)),

                    Margin = new Thickness(0, 0, 0, 4)
                });
            }
        }

        private async void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            tbError.Visibility = Visibility.Collapsed;

            string method = "Online Card";

            // Проверка номера карты
            if (tbCardNumber.Text.Replace(" ", "").Length < 16)
            {
                ShowError("Введите номер карты (16 цифр).");
                return;
            }

            // Проверка срока действия
            if (tbCardExpiry.Text.Length < 5)
            {
                ShowError("Введите срок действия (MM/YY).");
                return;
            }

            var parts = tbCardExpiry.Text.Split('/');

            if (parts.Length == 2 &&
                int.TryParse(parts[0], out int expMonth) &&
                int.TryParse(parts[1], out int expYear))
            {
                if (expMonth < 1 || expMonth > 12)
                {
                    ShowError("Неверный месяц.");
                    return;
                }

                int fullYear = 2000 + expYear;

                var expDate =
                    new DateTime(fullYear, expMonth, 1)
                    .AddMonths(1)
                    .AddDays(-1);

                if (expDate < DateTime.Today)
                {
                    ShowError("Срок действия карты истёк.");
                    return;
                }
            }
            else
            {
                ShowError("Введите срок действия в формате MM/YY.");
                return;
            }

            // CVV
            if (pbCvv.Password.Length < 3)
            {
                ShowError("Введите CVV.");
                return;
            }

            // Имя владельца
            if (string.IsNullOrWhiteSpace(tbCardName.Text))
            {
                ShowError("Введите имя владельца.");
                return;
            }

            btnPay.IsEnabled = false;
            pbLoading.Visibility = Visibility.Visible;

            await Task.Delay(100);

            try
            {
                await Task.Run(() =>
                {
                    using var con =
                        new SqlConnection(ConnectionString);

                    con.Open();

                    using var tx = con.BeginTransaction();

                    try
                    {
                        // Тип платья
                        int firstDressId = _cart[0].Dress.Id;

                        using var cmdType = new SqlCommand(
                            @"SELECT ID_type_dress
                              FROM Dress
                              WHERE ID_dress = @id",
                            con,
                            tx);

                        cmdType.Parameters.AddWithValue(
                            "@id",
                            firstDressId);

                        int typeId =
                            Convert.ToInt32(
                                cmdType.ExecuteScalar());

                        // Новый ID заказа
                        using var cmdMaxOrder = new SqlCommand(
                            @"SELECT ISNULL(MAX(ID_order), 0) + 1
                              FROM Order_c",
                            con,
                            tx);

                        int orderId =
                            (int)cmdMaxOrder.ExecuteScalar();

                        // Создание заказа
                        using var cmdOrder = new SqlCommand(@"
INSERT INTO Order_c
(
    ID_order,
    ID_type_dress,
    ID_buyer,
    Date_order,
    Status_order
)
VALUES
(
    @id,
    @type,
    @buyer,
    @date,
    'On the road'
)", con, tx);

                        cmdOrder.Parameters.Add(
                            "@id",
                            System.Data.SqlDbType.SmallInt)
                            .Value = (short)orderId;

                        cmdOrder.Parameters.AddWithValue(
                            "@type",
                            typeId);

                        cmdOrder.Parameters.AddWithValue(
                            "@buyer",
                            _buyerId);

                        cmdOrder.Parameters.AddWithValue(
                            "@date",
                            DateTime.Today);

                        cmdOrder.ExecuteNonQuery();

                        // Платёж
                        using var cmdPay = new SqlCommand(@"
INSERT INTO Payment
(
    ID_order,
    Amount,
    Method,
    Status
)
VALUES
(
    @order,
    @amount,
    @method,
    'Paid'
)", con, tx);

                        cmdPay.Parameters.AddWithValue(
                            "@order",
                            orderId);

                        cmdPay.Parameters.AddWithValue(
                            "@amount",
                            _total);

                        cmdPay.Parameters.AddWithValue(
                            "@method",
                            method);

                        cmdPay.ExecuteNonQuery();

                        // Заказ связывается с чеком первой позиции
                        bool orderLinked = false;

                        // Все товары
                        foreach (var entry in _cart)
                        {
                            // Позиция заказа
                            using var cmdItem = new SqlCommand(@"
INSERT INTO Order_Item
(
    ID_order,
    ID_dress,
    Quantity,
    Price
)
VALUES
(
    @order,
    @dress,
    @qty,
    @price
)", con, tx);

                            cmdItem.Parameters.AddWithValue(
                                "@order",
                                orderId);

                            cmdItem.Parameters.Add(
                                "@dress",
                                System.Data.SqlDbType.SmallInt)
                                .Value = (short)entry.Dress.Id;

                            cmdItem.Parameters.Add(
                                "@qty",
                                System.Data.SqlDbType.SmallInt)
                                .Value = (short)entry.Quantity;

                            cmdItem.Parameters.AddWithValue(
                                "@price",
                                entry.Dress.Price);

                            cmdItem.ExecuteNonQuery();

                            // Продажа: у каждой позиции свой чек
                            string receiptId = TextIdGenerator.Next(
                                con, tx, "Receipt", "ID_number", "R");

                            using var cmdSell =
                                new SqlCommand(
                                    "SellDress",
                                    con,
                                    tx);

                            cmdSell.CommandType =
                                System.Data.CommandType.StoredProcedure;

                            cmdSell.Parameters.AddWithValue(
                                "@ID_number",
                                receiptId);

                            cmdSell.Parameters.AddWithValue(
                                "@receipt_date",
                                DateTime.Today);

                            cmdSell.Parameters.AddWithValue(
                                "@receipt_time",
                                DateTime.Now.ToString("HH:mm:ss"));

                            cmdSell.Parameters.Add(
                                "@ID_dress",
                                System.Data.SqlDbType.SmallInt)
                                .Value = (short)entry.Dress.Id;

                            cmdSell.Parameters.Add(
                                "@amount",
                                System.Data.SqlDbType.SmallInt)
                                .Value = (short)entry.Quantity;

                            cmdSell.Parameters.Add(
                                "@register",
                                System.Data.SqlDbType.TinyInt)
                                .Value = (byte)1;

                            cmdSell.Parameters.Add(
                                "@ID_order",
                                System.Data.SqlDbType.SmallInt)
                                .Value = orderLinked
                                    ? (object)DBNull.Value
                                    : (short)orderId;

                            cmdSell.ExecuteNonQuery();
                            orderLinked = true;
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        // Триггер мог уже отменить транзакцию: не заменяем его сообщение
                        try { tx.Rollback(); } catch (InvalidOperationException) { }
                        throw;
                    }
                });

                pbLoading.Visibility = Visibility.Collapsed;
                pnlSuccess.Visibility = Visibility.Visible;

                await Task.Delay(1800);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                pbLoading.Visibility = Visibility.Collapsed;
                btnPay.IsEnabled = true;

                ShowError("Ошибка: " + ex.Message);
            }
        }

        private void ShowError(string msg)
        {
            tbError.Text = msg;
            tbError.Visibility = Visibility.Visible;
        }
    }
}