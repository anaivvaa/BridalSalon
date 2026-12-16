using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Data.SqlClient;

namespace practica
{
    public partial class ProfileWindow : Window
    {
        private const string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        private readonly int _buyerId;
        private readonly string _buyerEmail;

        private List<OrderInfo> _allOrders = new();

        private string _currentPhotoPath = "";

        public ProfileWindow(int buyerId, string buyerEmail)
        {
            InitializeComponent();

            _buyerId = buyerId;
            _buyerEmail = buyerEmail;

            Loaded += async (_, _) => await LoadAll();
        }

        // ─────────────────────────────────────────────────────────────
        // МОДЕЛИ
        // ─────────────────────────────────────────────────────────────

        private class OrderProduct
        {
            public string DressName { get; set; } = "";
            public string TypeName { get; set; } = "";
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        private class OrderInfo
        {
            public int OrderId { get; set; }

            public DateTime Date { get; set; }

            public string Status { get; set; } = "";

            public string Method { get; set; } = "";

            public decimal Amount { get; set; }

            public List<OrderProduct> Products { get; set; } = new();
        }

        // ─────────────────────────────────────────────────────────────
        // ЗАГРУЗКА
        // ─────────────────────────────────────────────────────────────

        private async Task LoadAll()
        {
            pbLoading.Visibility = Visibility.Visible;

            await Task.Run(LoadBuyerInfo);

            await Task.Run(LoadOrders);

            await Dispatcher.InvokeAsync(() =>
            {
                pbLoading.Visibility = Visibility.Collapsed;

                RefreshOrderList();
            });
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => await LoadAll();

        // ─────────────────────────────────────────────────────────────
        // ПРОФИЛЬ
        // ─────────────────────────────────────────────────────────────

        private void LoadBuyerInfo()
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);

                con.Open();

                using var cmd = new SqlCommand("GetBuyerInfo", con);

                cmd.CommandType =
                    System.Data.CommandType.StoredProcedure;

                cmd.Parameters.Add("@id",
                    System.Data.SqlDbType.SmallInt)
                    .Value = (short)_buyerId;

                using var r = cmd.ExecuteReader();

                if (r.Read())
                {
                    string name =
                        r["buyer_name"]?.ToString() ?? "—";

                    string email =
                        r["buyer_current_account"]?.ToString()
                        ?? _buyerEmail;

                    string phone =
                        r["buyer_telephone_number"]?.ToString()
                        ?.Trim() ?? "—";

                    string address =
                        r["adress_buyer"]?.ToString() ?? "—";

                    string photo = "";

                    try
                    {
                        photo =
                            r["PhotoPath"]?.ToString() ?? "";
                    }
                    catch { }

                    Dispatcher.Invoke(() =>
                    {
                        tbName.Text = name;

                        tbEmail.Text = email;

                        tbPhone.Text =
                            phone.Length == 0 ? "—" : phone;

                        tbAddress.Text =
                            address.Length == 0 ? "—" : address;

                        tbWelcome.Text =
                            $"Добро пожаловать, {name}";

                        if (!string.IsNullOrEmpty(photo))
                            LoadProfilePhoto(photo);
                    });
                }
            }
            catch { }
        }

        // ─────────────────────────────────────────────────────────────
        // ФОТО
        // ─────────────────────────────────────────────────────────────

        private void LoadProfilePhoto(string path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            string full =
                Path.IsPathRooted(path)
                    ? path
                    : Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        path);

            if (!File.Exists(full))
                return;

            try
            {
                var bmp = new BitmapImage();

                bmp.BeginInit();

                bmp.UriSource =
                    new Uri(full, UriKind.Absolute);

                bmp.CacheOption =
                    BitmapCacheOption.OnLoad;

                bmp.CreateOptions =
                    BitmapCreateOptions.IgnoreImageCache;

                bmp.EndInit();

                imgProfileBrush.ImageSource = bmp;

                tbPhotoIcon.Visibility =
                    Visibility.Collapsed;

                _currentPhotoPath = path;
            }
            catch { }
        }

        private void AvatarClick(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
            => PickPhoto();

        private void BtnChangePhoto_Click(
            object sender,
            RoutedEventArgs e)
            => PickPhoto();

        private void PickPhoto()
        {
            var dlg =
                new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Выберите фото профиля",

                    Filter =
                        "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
                };

            if (dlg.ShowDialog() != true)
                return;

            try
            {
                string folder =
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "ProfilePhotos");

                Directory.CreateDirectory(folder);

                string ext =
                    Path.GetExtension(dlg.FileName);

                string dest =
                    Path.Combine(
                        folder,
                        $"buyer_{_buyerId}{ext}");

                File.Copy(
                    dlg.FileName,
                    dest,
                    overwrite: true);

                string relativePath =
                    Path.Combine(
                        "ProfilePhotos",
                        $"buyer_{_buyerId}{ext}");

                using var con =
                    new SqlConnection(ConnectionString);

                con.Open();

                using var cmd = new SqlCommand(
                    "UPDATE Buyer SET PhotoPath = @p WHERE ID_buyer = @id",
                    con);

                cmd.Parameters.AddWithValue(
                    "@p",
                    relativePath);

                cmd.Parameters.Add(
                    "@id",
                    System.Data.SqlDbType.SmallInt)
                    .Value = (short)_buyerId;

                cmd.ExecuteNonQuery();

                LoadProfilePhoto(relativePath);

                MessageBox.Show(
                    "Фото профиля обновлено!",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения фото: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // ─────────────────────────────────────────────────────────────
        // ЗАКАЗЫ
        // ─────────────────────────────────────────────────────────────

        private void LoadOrders()
        {
            try
            {
                using var con =
                    new SqlConnection(ConnectionString);

                con.Open();

                var orders = new List<OrderInfo>();

                // Заголовки заказов
                using (var cmd =
                    new SqlCommand("GetBuyerOrders", con))
                {
                    cmd.CommandType =
                        System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        "@id",
                        System.Data.SqlDbType.SmallInt)
                        .Value = (short)_buyerId;

                    using var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        orders.Add(new OrderInfo
                        {
                            OrderId =
                                Convert.ToInt32(
                                    r["ID_order"]),

                            Date =
                                r["Date_order"] ==
                                DBNull.Value
                                    ? DateTime.MinValue
                                    : Convert.ToDateTime(
                                        r["Date_order"]),

                            Status =
                                r["Status_order"]
                                ?.ToString() ?? "—",

                            Method =
                                r["Method"]
                                ?.ToString() ?? "—",

                            Amount =
                                r["Amount"] ==
                                DBNull.Value
                                    ? 0
                                    : Convert.ToDecimal(
                                        r["Amount"])
                        });
                    }
                }

                // Товары заказа
                // Товары заказа
                foreach (var order in orders)
                {
                    using var cmdItems =
                        new SqlCommand(
                            "GetOrderItems",
                            con);

                    cmdItems.CommandType =
                        System.Data.CommandType.StoredProcedure;

                    cmdItems.Parameters.Add(
                        "@id_order",
                        System.Data.SqlDbType.SmallInt)
                        .Value = order.OrderId;

                    using var ri =
                        cmdItems.ExecuteReader();

                    while (ri.Read())
                    {
                        order.Products.Add(
                            new OrderProduct
                            {
                                DressName =
                                    ri["DressName"]
                                    ?.ToString() ?? "—",

                                TypeName =
                                    ri["TypeName"]
                                    ?.ToString() ?? "—",

                                Quantity =
                                    Convert.ToInt32(
                                        ri["Quantity"]),

                                Price =
                                    ri["Price"] ==
                                    DBNull.Value
                                        ? 0
                                        : Convert.ToDecimal(
                                            ri["Price"])
                            });
                    }
                }

                _allOrders = orders
                    .OrderByDescending(o => o.Date)
                    .ThenByDescending(o => o.OrderId)
                    .ToList();
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                    MessageBox.Show(
                        "Ошибка загрузки заказов: "
                        + ex.Message,
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning));
            }
        }

        private void RefreshOrderList()
        {
            if (pnlOrders == null)
                return;

            var toRemove =
                pnlOrders.Children
                    .OfType<Border>()
                    .ToList();

            foreach (var b in toRemove)
                pnlOrders.Children.Remove(b);

            string filter =
                (cbFilter.SelectedItem as ComboBoxItem)
                ?.Content?.ToString()
                ?? "Все статусы";

            var orders =
                filter == "Все статусы"
                    ? _allOrders
                    : _allOrders
                        .Where(o => o.Status == filter)
                        .ToList();

            tbEmpty.Visibility =
                orders.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            tbTotalOrders.Text =
                _allOrders.Count.ToString();

            tbTotalSpent.Text =
                $"{_allOrders.Sum(o => o.Amount):N0} ₽";

            foreach (var order in orders)
                pnlOrders.Children.Add(
                    BuildOrderCard(order));
        }

        private Border BuildOrderCard(OrderInfo order)
        {
            var (badgeColor, statusText) =
                order.Status switch
                {
                    "On the road" =>
                        ("#C9A96E", "В пути 🚚"),

                    "Arrived" =>
                        ("#50A050", "Получен ✅"),

                    "In stock" =>
                        ("#5080C0", "На складе 📦"),

                    "Cancelled" =>
                        ("#C05070", "Отменён ✕"),

                    _ =>
                        ("#9A70A0", order.Status)
                };

            string methodIcon =
                order.Method switch
                {
                    "Card" => "💳 Карта",
                    "Cash" => "💵 Наличные",
                    _ => "—"
                };

            var card = new Border
            {
                Background = Brushes.White,

                BorderBrush =
                    new SolidColorBrush(
                        (Color)ColorConverter.ConvertFromString(
                            "#EDD8E8")),

                BorderThickness = new Thickness(1),

                CornerRadius = new CornerRadius(10),

                Padding = new Thickness(16, 14, 16, 14),

                Margin = new Thickness(0, 0, 0, 10),

                Effect =
                    new System.Windows.Media.Effects
                        .DropShadowEffect
                    {
                        Color =
                            (Color)ColorConverter
                                .ConvertFromString(
                                    "#D4A0B5"),

                        BlurRadius = 8,

                        ShadowDepth = 1,

                        Opacity = 0.12
                    }
            };

            var grid = new Grid();

            grid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width =
                        new GridLength(
                            1,
                            GridUnitType.Star)
                });

            grid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = GridLength.Auto
                });

            // ЛЕВАЯ ЧАСТЬ
            var left = new StackPanel();

            var headerPanel = new StackPanel
            {
                Orientation =
                    Orientation.Horizontal,

                Margin =
                    new Thickness(0, 0, 0, 6)
            };

            headerPanel.Children.Add(
                new TextBlock
                {
                    Text =
                        $"Заказ №{order.OrderId}",

                    FontSize = 13,

                    FontWeight = FontWeights.Bold,

                    Foreground =
                        new SolidColorBrush(
                            (Color)ColorConverter
                                .ConvertFromString(
                                    "#3D2050")),

                    Margin =
                        new Thickness(0, 0, 12, 0)
                });

            headerPanel.Children.Add(
                new TextBlock
                {
                    Text =
                        order.Date ==
                        DateTime.MinValue
                            ? ""
                            : order.Date
                                .ToString("dd.MM.yyyy"),

                    FontSize = 11,

                    Foreground =
                        new SolidColorBrush(
                            (Color)ColorConverter
                                .ConvertFromString(
                                    "#9A70A0")),

                    VerticalAlignment =
                        VerticalAlignment.Center
                });

            left.Children.Add(headerPanel);

            // ТОВАРЫ
            foreach (var product in order.Products)
            {
                left.Children.Add(
                    new TextBlock
                    {
                        Text =
                            $"👗 {product.DressName}",

                        FontSize = 12,

                        FontWeight =
                            FontWeights.SemiBold,

                        Foreground =
                            new SolidColorBrush(
                                (Color)ColorConverter
                                    .ConvertFromString(
                                        "#5A3060")),

                        Margin =
                            new Thickness(0, 0, 0, 2)
                    });

                left.Children.Add(
                    new TextBlock
                    {
                        Text =
                            $"Тип: {product.TypeName} | Кол-во: {product.Quantity}",

                        FontSize = 11,

                        Foreground =
                            new SolidColorBrush(
                                (Color)ColorConverter
                                    .ConvertFromString(
                                        "#9A70A0")),

                        Margin =
                            new Thickness(0, 0, 0, 6)
                    });
            }

            left.Children.Add(
                new TextBlock
                {
                    Text = methodIcon,

                    FontSize = 11,

                    Foreground =
                        new SolidColorBrush(
                            (Color)ColorConverter
                                .ConvertFromString(
                                    "#9A70A0"))
                });

            Grid.SetColumn(left, 0);

            grid.Children.Add(left);

            // ПРАВАЯ ЧАСТЬ
            var right = new StackPanel
            {
                HorizontalAlignment =
                    HorizontalAlignment.Right
            };

            right.Children.Add(
                new TextBlock
                {
                    Text =
                        $"{order.Amount:N0} ₽",

                    FontSize = 16,

                    FontWeight = FontWeights.Bold,

                    Foreground =
                        new SolidColorBrush(
                            (Color)ColorConverter
                                .ConvertFromString(
                                    "#C9A96E")),

                    HorizontalAlignment =
                        HorizontalAlignment.Right,

                    Margin =
                        new Thickness(0, 0, 0, 8)
                });

            var badge = new Border
            {
                Background =
                    new SolidColorBrush(
                        (Color)ColorConverter
                            .ConvertFromString(
                                badgeColor)),

                CornerRadius =
                    new CornerRadius(10),

                Padding =
                    new Thickness(10, 4, 10, 4)
            };

            badge.Child = new TextBlock
            {
                Text = statusText,

                FontSize = 10,

                Foreground = Brushes.White,

                FontFamily =
                    new FontFamily("Georgia")
            };

            right.Children.Add(badge);

            Grid.SetColumn(right, 1);

            grid.Children.Add(right);

            card.Child = grid;

            return card;
        }

        // ─────────────────────────────────────────────────────────────
        // UI
        // ─────────────────────────────────────────────────────────────

        private void CbFilter_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (pnlOrders == null)
                return;

            Dispatcher.Invoke(RefreshOrderList);
        }

        private void BtnClose_Click(
            object sender,
            RoutedEventArgs e)
            => Close();

        // ─────────────────────────────────────────────────────────────
        // РЕДАКТИРОВАНИЕ ПРОФИЛЯ
        // ─────────────────────────────────────────────────────────────

        private void BtnEditProfile_Click(
            object sender,
            RoutedEventArgs e)
        {
            tbEditName.Text = tbName.Text;

            tbEditPhone.Text = tbPhone.Text.Trim();

            tbEditAddress.Text = tbAddress.Text;

            tbEditError.Visibility =
                Visibility.Collapsed;

            pnlView.Visibility =
                Visibility.Collapsed;

            pnlEdit.Visibility =
                Visibility.Visible;

            btnEdit.Visibility =
                Visibility.Collapsed;
        }

        private void BtnCancelEdit_Click(
            object sender,
            RoutedEventArgs e)
        {
            pnlEdit.Visibility =
                Visibility.Collapsed;

            pnlView.Visibility =
                Visibility.Visible;

            btnEdit.Visibility =
                Visibility.Visible;
        }

        private void TbEditPhone_PreviewTextInput(
            object sender,
            System.Windows.Input.TextCompositionEventArgs e)
            => e.Handled =
                !char.IsDigit(e.Text, 0);

        private void BtnSaveProfile_Click(
            object sender,
            RoutedEventArgs e)
        {
            tbEditError.Visibility =
                Visibility.Collapsed;

            var name =
                tbEditName.Text.Trim();

            var phone =
                tbEditPhone.Text.Trim();

            var address =
                tbEditAddress.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                tbEditError.Text =
                    "Введите имя.";

                tbEditError.Visibility =
                    Visibility.Visible;

                return;
            }

            if (phone.Length != 9)
            {
                tbEditError.Text =
                    "Телефон — ровно 9 цифр.";

                tbEditError.Visibility =
                    Visibility.Visible;

                return;
            }

            if (string.IsNullOrEmpty(address))
            {
                tbEditError.Text =
                    "Введите адрес.";

                tbEditError.Visibility =
                    Visibility.Visible;

                return;
            }

            try
            {
                using var con =
                    new SqlConnection(ConnectionString);

                con.Open();

                using var cmd =
                    new SqlCommand(
                        "UpdateBuyerProfile",
                        con);

                cmd.CommandType =
                    System.Data.CommandType
                        .StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@name",
                    name);

                cmd.Parameters.AddWithValue(
                    "@phone",
                    phone);

                cmd.Parameters.AddWithValue(
                    "@address",
                    address);

                cmd.Parameters.Add(
                    "@id",
                    System.Data.SqlDbType.SmallInt)
                    .Value = (short)_buyerId;

                cmd.ExecuteNonQuery();

                tbName.Text = name;

                tbPhone.Text = phone;

                tbAddress.Text = address;

                tbWelcome.Text =
                    $"Добро пожаловать, {name}";

                pnlEdit.Visibility =
                    Visibility.Collapsed;

                pnlView.Visibility =
                    Visibility.Visible;

                btnEdit.Visibility =
                    Visibility.Visible;
            }
            catch (Exception ex)
            {
                tbEditError.Text =
                    "Ошибка: " + ex.Message;

                tbEditError.Visibility =
                    Visibility.Visible;
            }
        }
    }
}