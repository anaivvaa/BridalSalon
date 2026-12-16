using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Data.SqlClient;

namespace practica
{
    public partial class DressDetailWindow : Window
    {
        private const string ConnectionString =
        @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        private readonly DressItem _dress;
        public event Func<DressItem, int, bool>? AddToCartRequested;

        public DressDetailWindow(DressItem dress)
        {
            InitializeComponent();
            _dress = dress;
            Loaded += (_, _) => FillData();
        }

        private void FillData()
        {
            Title = _dress.Name;

            var imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _dress.ImagePath);
            if (!string.IsNullOrEmpty(_dress.ImagePath) && File.Exists(imgPath))
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(imgPath, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                imgDress.Source = bmp;
            }
            else
            {
                tbNoPhoto.Visibility = Visibility.Visible;
            }

            tbType.Text = _dress.TypeDress;
            tbName.Text = _dress.Name;
            tbPrice.Text = $"{_dress.Price:N0} ₽";

            AddDetail("🎨 Цвет", _dress.Color);
            AddDetail("🧵 Материал", _dress.Material);
            AddDetail("🏭 Производитель", _dress.Manufacturer);
            AddDetail("📅 Дата изготовления",
                _dress.DateMade == DateTime.MinValue ? "—" : _dress.DateMade.ToString("dd.MM.yyyy"));

            tbStock.Text = GetStock() + " шт.";
        }

        private void AddDetail(string label, string value)
        {
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 8),
            };
            row.Children.Add(new TextBlock
            {
                Text = label + ":  ",
                FontSize = 13,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(154, 112, 160)),
                Width = 170,
            });
            row.Children.Add(new TextBlock
            {
                Text = value,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(60, 30, 70)),
            });
            pnlDetails.Children.Add(row);
        }

        private int GetStock()
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();
                using var cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(remainings), 0) FROM Accounting_journal WHERE ID_dress = @id", con);
                cmd.Parameters.AddWithValue("@id", _dress.Id);
                return (int)cmd.ExecuteScalar();
            }
            catch { return 0; }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            int size = 0;
            if (cbSize.SelectedItem is ComboBoxItem item &&
                int.TryParse(item.Content?.ToString(), out int s))
                size = s;

            if (AddToCartRequested?.Invoke(_dress, size) == false) return;
            btnAddToCart.Content = "✔  Добавлено в корзину!";
            btnAddToCart.IsEnabled = false;

            var timer = new System.Windows.Threading.DispatcherTimer
            { Interval = TimeSpan.FromSeconds(1.5) };
            timer.Tick += (_, _) =>
            {
                btnAddToCart.Content = "🛒  Добавить в корзину";
                btnAddToCart.IsEnabled = true;
                timer.Stop();
            };
            timer.Start();
        }
    }
}