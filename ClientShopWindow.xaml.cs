using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using Microsoft.Data.SqlClient;
using Border = System.Windows.Controls.Border;
using Style = System.Windows.Style;

namespace practica
{
    public class DressItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Color { get; set; } = "";
        public string Manufacturer { get; set; } = "";
        public string Material { get; set; } = "";
        public string TypeDress { get; set; } = "";
        public DateTime DateMade { get; set; }
        public string ImagePath { get; set; } = "";
        public int Stock { get; set; }
    }

    public class CartEntry
    {
        public DressItem Dress { get; set; } = null!;
        public int Quantity { get; set; } = 1;
        public int Size { get; set; } = 0;
        public decimal Subtotal => Dress.Price * Quantity;
    }

    public partial class ClientShopWindow : Window
    {
        private const string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        private readonly int _buyerId;
        private readonly string _buyerEmail;

        private List<DressItem> _allDresses = new();
        private List<DressItem> _filtered = new();
        private List<CartEntry> _cart = new();
        private bool _cartVisible = false;

        public ClientShopWindow(int buyerId, string buyerEmail)
        {
            InitializeComponent();
            _buyerId = buyerId;
            _buyerEmail = buyerEmail;
            Loaded += (_, _) =>
            {
                LoadDresses();
                BuildTypeFilters();
                RenderCards(_filtered);
            };
        }

        private void LoadDresses()
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();
                using var cmd = new SqlCommand("GetAllDressesWithStock", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                    _allDresses.Add(new DressItem
                    {
                        Id = rdr.GetInt16(0),
                        Name = rdr.IsDBNull(1) ? "Без названия" : rdr.GetString(1),
                        Price = rdr.IsDBNull(2) ? 0 : rdr.GetDecimal(2),
                        DateMade = rdr.IsDBNull(3) ? DateTime.MinValue : rdr.GetDateTime(3),
                        Color = rdr.IsDBNull(4) ? "—" : rdr.GetString(4),
                        Manufacturer = rdr.IsDBNull(5) ? "—" : rdr.GetString(5),
                        Material = rdr.IsDBNull(6) ? "—" : rdr.GetString(6),
                        TypeDress = rdr.IsDBNull(7) ? "Прочее" : rdr.GetString(7),
                        ImagePath = rdr.IsDBNull(8) ? "" : rdr.GetString(8),
                        Stock = rdr.IsDBNull(9) ? 0 : rdr.GetInt32(9),
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки БД: " + ex.Message);
            }
            _allDresses = _allDresses
                .Where(d => d.Stock > 0)
                .ToList();

            _filtered = new List<DressItem>(_allDresses);
        }

        private void BuildTypeFilters()
        {
            pnlFilters.Children.Clear();
            var rbAll = CreateFilterChip("Все", true);
            rbAll.Checked += (_, _) => ApplyFilter();
            pnlFilters.Children.Add(rbAll);
            foreach (var t in _allDresses.Select(d => d.TypeDress).Distinct().OrderBy(x => x))
            {
                var chip = CreateFilterChip(t, false);
                chip.Checked += (_, _) => ApplyFilter();
                pnlFilters.Children.Add(chip);
            }
        }

        private RadioButton CreateFilterChip(string label, bool isChecked) => new()
        {
            Content = label,
            IsChecked = isChecked,
            GroupName = "TypeFilter",
            Style = (Style)FindResource("FilterChipStyle"),
        };

        private void ApplyFilter()
        {
            string type = GetSelectedType();
            string search = tbSearch.Text.Trim().ToLower();

            _filtered = _allDresses
                .Where(d => type == "Все" || d.TypeDress == type)
                .Where(d => string.IsNullOrEmpty(search)
                            || d.Name.ToLower().Contains(search)
                            || d.Color.ToLower().Contains(search)
                            || d.Manufacturer.ToLower().Contains(search)
                            || d.Material.ToLower().Contains(search))
                .ToList();

            _filtered = (cbSort?.SelectedIndex ?? 0) switch
            {
                1 => _filtered.OrderBy(d => d.Price).ToList(),
                2 => _filtered.OrderByDescending(d => d.Price).ToList(),
                3 => _filtered.OrderBy(d => d.Name).ToList(),
                _ => _filtered
            };

            RenderCards(_filtered);
        }

        private string GetSelectedType()
        {
            foreach (UIElement el in pnlFilters.Children)
                if (el is RadioButton { IsChecked: true } rb)
                    return rb.Content?.ToString() ?? "Все";
            return "Все";
        }

        private void RenderCards(List<DressItem> dresses)
        {
            if (pnlCards == null) return;
            pnlCards.Children.Clear();
            tbResultCount.Text = $"Найдено платьев: {dresses.Count}";

            foreach (var dress in dresses)
            {
                bool inStock = dress.Stock > 0;

                var card = new Border
                {
                    Width = 260,
                    Height = 380,
                    CornerRadius = new CornerRadius(16),
                    Margin = new Thickness(10),
                    Cursor = Cursors.Hand,
                    ClipToBounds = true,
                    Effect = Shadow(false),
                    Tag = dress,
                };
                card.MouseLeftButtonUp += CardClick;
                card.MouseEnter += (_, _) => card.Effect = Shadow(true);
                card.MouseLeave += (_, _) => card.Effect = Shadow(false);

                var grid = new Grid();
                var imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dress.ImagePath);

                if (!string.IsNullOrEmpty(dress.ImagePath) && File.Exists(imgPath))
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new Uri(imgPath, UriKind.Absolute);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    grid.Children.Add(new Image
                    {
                        Source = bmp,
                        Stretch = Stretch.UniformToFill,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Opacity = inStock ? 1.0 : 0.5,
                    });
                }
                else
                {
                    grid.Children.Add(new Border
                    {
                        Background = new LinearGradientBrush(
                            Color.FromRgb(212, 160, 181),
                            Color.FromRgb(184, 160, 200), 45),
                        Opacity = inStock ? 1.0 : 0.5,
                        Child = new TextBlock
                        {
                            Text = "👗",
                            FontSize = 72,
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                        }
                    });
                }

                var overlay = new Border { VerticalAlignment = VerticalAlignment.Bottom, Height = 140 };
                overlay.Background = new LinearGradientBrush(
                    new GradientStopCollection
                    {
                        new GradientStop(Color.FromArgb(0,   0, 0, 0),   0),
                        new GradientStop(Color.FromArgb(210, 20, 10, 30), 1),
                    }, 90);
                grid.Children.Add(overlay);

                grid.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(10, 4, 10, 4),
                    Margin = new Thickness(10, 10, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Child = new TextBlock
                    {
                        Text = dress.TypeDress,
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Color.FromRgb(90, 48, 96)),
                        FontFamily = new FontFamily("Georgia"),
                    }
                });

                grid.Children.Add(new Border
                {
                    Background = new SolidColorBrush(inStock
                        ? Color.FromArgb(200, 80, 160, 80)
                        : Color.FromArgb(200, 180, 60, 60)),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(10, 4, 10, 4),
                    Margin = new Thickness(0, 10, 10, 0),
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Child = new TextBlock
                    {
                        Text = inStock ? $"В наличии: {dress.Stock}" : "Нет в наличии",
                        FontSize = 10,
                        Foreground = Brushes.White,
                        FontFamily = new FontFamily("Georgia"),
                    }
                });

                var info = new StackPanel
                { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(14, 0, 14, 14) };

                info.Children.Add(new TextBlock
                {
                    Text = dress.Name,
                    FontSize = 15,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    FontFamily = new FontFamily("Georgia"),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 4),
                });
                info.Children.Add(new TextBlock
                {
                    Text = $"{dress.Price:N0} ₽",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(255, 220, 140)),
                    FontFamily = new FontFamily("Georgia"),
                    Margin = new Thickness(0, 0, 0, 10),
                });

                var btnAdd = new Button
                {
                    Content = inStock ? "🛒  В корзину" : "Нет в наличии",
                    Tag = dress,
                    Style = (Style)FindResource("CartButtonStyle"),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    IsEnabled = inStock,
                    Opacity = inStock ? 1.0 : 0.6,
                    Background = inStock
                        ? new LinearGradientBrush(
                            Color.FromRgb(212, 160, 181),
                            Color.FromRgb(201, 169, 110), 0)
                        : new LinearGradientBrush(
                            Color.FromRgb(160, 160, 160),
                            Color.FromRgb(130, 130, 130), 0),
                };
                btnAdd.Click += BtnAddToCart_Click;
                info.Children.Add(btnAdd);

                grid.Children.Add(info);
                card.Child = grid;
                pnlCards.Children.Add(card);
            }
        }

        private void CardClick(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is Button) return;
            if (sender is not Border border) return;
            if (border.Tag is not DressItem dress) return;

            var detail = new DressDetailWindow(dress) { Owner = this };
            detail.AddToCartRequested += (d, size) =>
            {
                var inCart = _cart.Where(c => c.Dress.Id == d.Id).Sum(c => c.Quantity);
                if (inCart >= d.Stock)
                {
                    MessageBox.Show("Этого платья больше нет на складе.", "Нет в наличии",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                var entry = _cart.FirstOrDefault(c => c.Dress.Id == d.Id && c.Size == size);
                if (entry != null) entry.Quantity++;
                else _cart.Add(new CartEntry { Dress = d, Size = size });
                UpdateCartUI();
                return true;
            };
            detail.ShowDialog();
        }

        private static DropShadowEffect Shadow(bool hover) => new()
        {
            BlurRadius = hover ? 24 : 12,
            ShadowDepth = hover ? 6 : 3,
            Opacity = hover ? 0.22 : 0.10,
            Direction = 270,
            Color = Colors.Purple,
        };

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not DressItem dress) return;

            var inCart = _cart.Where(c => c.Dress.Id == dress.Id).Sum(c => c.Quantity);
            if (inCart >= dress.Stock)
            {
                btn.Content = "⛔ Нет больше";
                var t = new System.Windows.Threading.DispatcherTimer
                { Interval = TimeSpan.FromSeconds(1.5) };
                t.Tick += (_, _) => { btn.Content = "🛒  В корзину"; t.Stop(); };
                t.Start();
                return;
            }

            var entry = _cart.FirstOrDefault(c => c.Dress.Id == dress.Id && c.Size == 0);
            if (entry != null) entry.Quantity++;
            else _cart.Add(new CartEntry { Dress = dress, Size = 0 });
            UpdateCartUI();

            btn.Content = "✔ Добавлено!";
            var timer = new System.Windows.Threading.DispatcherTimer
            { Interval = TimeSpan.FromSeconds(1.2) };
            timer.Tick += (_, _) => { btn.Content = "🛒  В корзину"; timer.Stop(); };
            timer.Start();
        }

        private void UpdateCartUI()
        {
            int total = _cart.Sum(c => c.Quantity);
            tbCartCount.Text = total.ToString();
            cartBadge.Background = total > 0
                ? new SolidColorBrush(Color.FromRgb(224, 80, 112))
                : new SolidColorBrush(Color.FromRgb(180, 180, 180));

            tbTotal.Text = $"{_cart.Sum(c => c.Subtotal):N0} ₽";
            pnlCartItems.Children.Clear();

            if (_cart.Count == 0)
            {
                pnlCartItems.Children.Add(new TextBlock
                {
                    Text = "Корзина пуста",
                    FontSize = 13,
                    FontStyle = FontStyles.Italic,
                    Foreground = new SolidColorBrush(Color.FromRgb(180, 150, 180)),
                    FontFamily = new FontFamily("Georgia"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 30, 0, 0),
                });
                return;
            }

            foreach (var entry in _cart)
            {
                var row = new Border
                {
                    Style = (Style)FindResource("CartItemStyle"),
                    Effect = new DropShadowEffect
                    { BlurRadius = 6, ShadowDepth = 1, Opacity = 0.06, Direction = 270 },
                };
                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition
                { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var left = new StackPanel();
                left.Children.Add(new TextBlock
                {
                    Text = entry.Dress.Name + (entry.Size > 0 ? $" (р. {entry.Size})" : ""),
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(90, 48, 96)),
                    FontFamily = new FontFamily("Georgia"),
                    TextWrapping = TextWrapping.Wrap,
                });
                left.Children.Add(new TextBlock
                {
                    Text = $"{entry.Dress.Price:N0} ₽  ×  {entry.Quantity}",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(154, 112, 160)),
                    FontFamily = new FontFamily("Georgia"),
                    Margin = new Thickness(0, 2, 0, 0),
                });
                Grid.SetColumn(left, 0);
                g.Children.Add(left);

                var right = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                right.Children.Add(new TextBlock
                {
                    Text = $"{entry.Subtotal:N0} ₽",
                    FontSize = 13,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(201, 169, 110)),
                    FontFamily = new FontFamily("Georgia"),
                    HorizontalAlignment = HorizontalAlignment.Right,
                });

                var qtyRow = new StackPanel
                { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 0) };
                var btnMinus = QtyBtn("−", Color.FromRgb(237, 213, 232), Color.FromRgb(90, 48, 96));
                btnMinus.Click += (_, _) =>
                {
                    entry.Quantity--;
                    if (entry.Quantity <= 0) _cart.Remove(entry);
                    UpdateCartUI();
                };
                var qtyLabel = new TextBlock
                {
                    Text = entry.Quantity.ToString(),
                    Width = 28,
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 13,
                    FontFamily = new FontFamily("Georgia"),
                    Foreground = new SolidColorBrush(Color.FromRgb(90, 48, 96)),
                };
                var btnPlus = QtyBtn("+", Color.FromRgb(212, 160, 181), Colors.White);
                btnPlus.Click += (_, _) =>
                {
                    var inCart = _cart.Where(c => c.Dress.Id == entry.Dress.Id).Sum(c => c.Quantity);
                    if (inCart >= entry.Dress.Stock) return;
                    entry.Quantity++;
                    UpdateCartUI();
                };
                qtyRow.Children.Add(btnMinus);
                qtyRow.Children.Add(qtyLabel);
                qtyRow.Children.Add(btnPlus);
                right.Children.Add(qtyRow);

                Grid.SetColumn(right, 1);
                g.Children.Add(right);
                row.Child = g;
                pnlCartItems.Children.Add(row);
            }
        }

        private static Button QtyBtn(string text, Color bg, Color fg) => new()
        {
            Content = text,
            Width = 24,
            Height = 24,
            FontSize = 14,
            Cursor = Cursors.Hand,
            Background = new SolidColorBrush(bg),
            BorderThickness = new Thickness(0),
            Foreground = new SolidColorBrush(fg),
        };

        private void ToggleCart(bool show)
        {
            _cartVisible = show;
            cartColumn.Width = show ? new GridLength(320) : new GridLength(0);
        }

        private void BtnOpenCart_Click(object sender, RoutedEventArgs e) => ToggleCart(!_cartVisible);
        private void BtnCloseCart_Click(object sender, RoutedEventArgs e) => ToggleCart(false);
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();
        private void BtnClearCart_Click(object sender, RoutedEventArgs e) { _cart.Clear(); UpdateCartUI(); }

        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Корзина пуста",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (_buyerId == 0)
            {
                MessageBox.Show("Не удалось определить покупателя.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var pay = new PaymentWindow(_cart, _buyerId) { Owner = this };
            if (pay.ShowDialog() == true)
            {
                _cart.Clear();
                UpdateCartUI();
                ToggleCart(false);

                _allDresses.Clear();

                LoadDresses();
                ApplyFilter();
            }
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            var profile = new ProfileWindow(_buyerId, _buyerEmail) { Owner = this };
            profile.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // Каталог открыт из панели администратора: просто возвращаемся в неё
            if (Owner != null)
            {
                Close();
                return;
            }

            new LoginWindow().Show();
            Close();
        }
    }
}