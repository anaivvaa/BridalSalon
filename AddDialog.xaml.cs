using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace practica
{
    public partial class AddDialog : Window
    {
        private readonly string _tableName;
        private readonly string _connectionString;
        private readonly bool _isEdit;
        private readonly DataRow? _editRow;

        private readonly List<(string ParamName, string Label, Control Input, bool IsNumeric)> _fields = new();
        private ComboBox? _statusCombo;

        private ComboBox? _orderCombo;
        private ComboBox? _dressCombo;
        private StackPanel? _orderPanel;
        private StackPanel? _dressPanel;
        private RadioButton? _rbHasOrder;
        private RadioButton? _rbNoOrder;

        public AddDialog(string tableName, string displayName, string connectionString)
        {
            InitializeComponent();
            _tableName = tableName;
            _connectionString = connectionString;
            _isEdit = false;
            tbDialogTitle.Text = $"Добавить: {displayName}";
            tbDialogSubtitle.Text = "заполните все поля";
            BuildForm();
        }

        public AddDialog(string tableName, string displayName,
            string connectionString, DataRow editRow)
        {
            InitializeComponent();
            _tableName = tableName;
            _connectionString = connectionString;
            _isEdit = true;
            _editRow = editRow;
            tbDialogTitle.Text = $"Редактировать: {displayName}";
            tbDialogSubtitle.Text = "измените нужные поля";
            BuildForm();
            FillFormWithExistingData();
        }

        private void BuildForm()
        {
            fieldsPanel.Children.Clear();
            _fields.Clear();
            _statusCombo = null;
            _orderCombo = null;
            _dressCombo = null;
            _orderPanel = null;
            _dressPanel = null;
            _rbHasOrder = null;
            _rbNoOrder = null;

            switch (_tableName)
            {
                case "Provider_d":
                    AddField("@provider_name", "Название поставщика");
                    AddField("@adress", "Адрес");
                    AddField("@telephone_number", "Телефон (9 цифр)", mask: true);
                    AddField("@current_account", "Email / счёт");
                    break;

                case "Buyer":
                    AddField("@buyer_name", "Имя покупателя");
                    AddField("@adress_buyer", "Адрес");
                    AddField("@buyer_telephone_number", "Телефон (9 цифр)", mask: true);
                    AddField("@buyer_current_account", "Email / счёт");
                    break;

                case "Manufacturer":
                    AddField("@Manufacturer", "Название производителя");
                    break;

                case "Dress_Material":
                    AddField("@Material", "Название материала");
                    break;

                case "Type_of_dress":
                    AddField("@Type_dress", "Название типа платья");
                    break;

                case "Dress":
                    AddField("@Name_dress", "Название платья");
                    AddField("@Price_dress", "Цена (₽)", numeric: true);
                    AddCombo("@ID_type_dress", "Тип платья",
                        "Type_of_dress", "ID_Type_of_dress", "Type_dress");
                    AddField("@Date_of_manufactured", "Дата изготовления", date: true);
                    AddCombo("@ID_Material", "Материал",
                        "Dress_Material", "ID_Material", "Material");
                    AddCombo("@ID_Manufacturer", "Производитель",
                        "Manufacturer", "ID_Manufacturer", "Manufacturer");
                    AddField("@Color_dress", "Цвет");
                    break;

                case "Order_c":
                    AddCombo("@ID_type_dress", "Тип платья",
                        "Type_of_dress", "ID_Type_of_dress", "Type_dress");

                    AddCombo("@ID_buyer", "Покупатель",
                        "Buyer", "ID_buyer", "buyer_name");

                    // Состав заказа задаётся при создании: UpdateOrderSafe его не меняет
                    if (!_isEdit)
                    {
                        AddCombo("@ID_dress", "Платье",
                            "Dress", "ID_dress", "Name_dress");

                        AddField("@Quantity", "Количество", numeric: true);
                    }

                    AddField("@Date_order", "Дата заказа", date: true);

                    AddStatusCombo();
                    break;

                case "Delivery_document":
                    AddField("@Delivery_date", "Дата доставки", date: true);
                    AddCombo("@ID_dress", "Платье",
                        "Dress", "ID_dress", "Name_dress");
                    AddField("@product_amount", "Количество", numeric: true);
                    AddCombo("@ID_provider", "Поставщик",
                        "Provider_d", "ID_provider", "provider_name");
                    break;

                case "Accounting_journal":
                    AddCombo("@ID_dress", "Платье",
                        "Dress", "ID_dress", "Name_dress");
                    AddMonthCombo();
                    AddField("@remainings", "Начальный остаток", numeric: true);
                    break;

                case "Receipt":
                    AddField("@receipt_data", "Дата", date: true);
                    AddField("@receipt_time", "Время", time: true);
                    AddHasOrderQuestion();
                    AddField("@receipt_product_amount", "Количество", numeric: true);
                    AddRegisterCombo();
                    break;
            }
        }

        private void FillFormWithExistingData()
        {
            if (_editRow == null) return;

            // В таблице на экране названия, а спискам нужны настоящие ID из базы
            Dictionary<string, string> realIds = new(StringComparer.OrdinalIgnoreCase);
            var (query, key) = _tableName switch
            {
                "Order_c" => ("SELECT ID_buyer, ID_type_dress FROM Order_c WHERE ID_order = @id", "ID_order"),
                "Dress" => ("SELECT ID_type_dress, ID_Material, ID_Manufacturer FROM Dress WHERE ID_dress = @id", "ID_dress"),
                "Delivery_document" => ("SELECT ID_dress, ID_provider FROM Delivery_document WHERE ID_document = @id", "ID_document"),
                "Receipt" => ("SELECT ID_dress FROM Receipt WHERE ID_number = @id", "ID_number"),
                _ => ("", "")
            };

            if (query != "" && _editRow.Table.Columns.Contains(key))
            {
                try
                {
                    using var con = new SqlConnection(_connectionString);
                    con.Open();
                    using var cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", _editRow[key].ToString()!.Trim());
                    using var r = cmd.ExecuteReader();
                    if (r.Read())
                        for (int i = 0; i < r.FieldCount; i++)
                            realIds[r.GetName(i)] = r[i].ToString()!;
                }
                catch (Exception ex)
                {
                    tbError.Text = "Не удалось прочитать запись: " + ex.Message;
                }
            }

            foreach (var (paramName, _, control, _) in _fields)
            {
                var colName = paramName.TrimStart('@');

                string value;
                if (realIds.TryGetValue(colName, out var realVal))
                    value = realVal;
                else if (_editRow.Table.Columns.Contains(colName))
                    value = _editRow[colName]?.ToString() ?? "";
                else
                {
                    // Значение неизвестно: пусть пользователь выберет сам
                    if (control is ComboBox unknown) unknown.SelectedItem = null;
                    continue;
                }

                // Платье и месяц — ключ строки журнала, при изменении они не меняются
                if (_tableName == "Accounting_journal" && colName != "remainings")
                    control.IsEnabled = false;

                if (control is TextBox tb)
                    tb.Text = value;
                else if (control is DatePicker dp)
                {
                    if (DateTime.TryParse(value, out var date))
                        dp.SelectedDate = date;
                }
                else if (control is ComboBox cb && cb.ItemsSource != null)
                {
                    foreach (ComboItem item in cb.Items)
                    {
                        if (item.Id == value) { cb.SelectedItem = item; break; }
                    }
                }
            }

            if (_tableName == "Order_c" && _statusCombo != null &&
                _editRow.Table.Columns.Contains("Status_order"))
            {
                _statusCombo.SelectedItem = _editRow["Status_order"]?.ToString();
            }
        }

 

        private void AddField(string paramName, string label,
            bool numeric = false, bool date = false,
            bool time = false, bool mask = false)
        {
            if (date) { AddDatePicker(paramName, label); return; }

            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(MakeLabel(label));

            var tb = new TextBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                BorderBrush = new SolidColorBrush(Color.FromRgb(212, 184, 212)),
                BorderThickness = new Thickness(1),
                FontFamily = new FontFamily("Georgia"),
                Background = new SolidColorBrush(Color.FromRgb(255, 252, 255))
            };

            if (numeric)
            {
                tb.PreviewTextInput += (s, e) => e.Handled = !IsNumericChar(e.Text);
                tb.ToolTip = "Только цифры";
            }
            if (mask)
            {
                tb.MaxLength = 9;
                tb.PreviewTextInput += (s, e) => e.Handled = !char.IsDigit(e.Text, 0);
                tb.ToolTip = "Ровно 9 цифр";
            }
            if (time) tb.Text = DateTime.Now.ToString("HH:mm:ss");

            panel.Children.Add(tb);
            fieldsPanel.Children.Add(panel);
            _fields.Add((paramName, label, tb, numeric));
        }

        private void AddDatePicker(string paramName, string label)
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(MakeLabel(label));

            var dp = new DatePicker
            {
                FontSize = 13,
                FontFamily = new FontFamily("Georgia"),
                SelectedDate = DateTime.Today,
                DisplayDateEnd = DateTime.Today,
                BorderBrush = new SolidColorBrush(Color.FromRgb(212, 184, 212)),
                BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Color.FromRgb(255, 252, 255))
            };

            panel.Children.Add(dp);
            fieldsPanel.Children.Add(panel);
            _fields.Add((paramName, label, dp, false));
        }

        private void AddCombo(string paramName, string label,
            string table, string idColumn, string displayColumn)
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(MakeLabel(label));

            var combo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                DisplayMemberPath = "Display",
                SelectedValuePath = "Id"
            };

            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();
                var cmd = new SqlCommand(
                    $"SELECT [{idColumn}], [{displayColumn}] FROM [{table}]", connection);
                var reader = cmd.ExecuteReader();
                var items = new List<ComboItem>();
                while (reader.Read())
                    items.Add(new ComboItem
                    {
                        Id = reader[idColumn].ToString()!,
                        Display = reader[displayColumn].ToString()!
                    });
                combo.ItemsSource = items;
                if (items.Count > 0) combo.SelectedIndex = 0;
            }
            catch { combo.ItemsSource = new List<ComboItem>(); }

            panel.Children.Add(combo);
            fieldsPanel.Children.Add(panel);
            _fields.Add((paramName, label, combo, false));
        }

        // ── Вопрос: есть ли заказ? (только для Receipt) ─────────────

        private void AddHasOrderQuestion()
        {
            var questionPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            questionPanel.Children.Add(MakeLabel("Продажа привязана к заказу?"));

            var radioPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 4, 0, 0)
            };

            _rbHasOrder = new RadioButton
            {
                Content = "  Да, есть заказ",
                FontSize = 13,
                FontFamily = new FontFamily("Georgia"),
                Foreground = new SolidColorBrush(Color.FromRgb(90, 48, 96)),
                Margin = new Thickness(0, 0, 20, 0),
                IsChecked = false
            };
            _rbNoOrder = new RadioButton
            {
                Content = "  Нет, разовая продажа",
                FontSize = 13,
                FontFamily = new FontFamily("Georgia"),
                Foreground = new SolidColorBrush(Color.FromRgb(90, 48, 96)),
                IsChecked = true
            };

            _rbHasOrder.Checked += OnOrderChoiceChanged;
            _rbNoOrder.Checked += OnOrderChoiceChanged;

            radioPanel.Children.Add(_rbHasOrder);
            radioPanel.Children.Add(_rbNoOrder);
            questionPanel.Children.Add(radioPanel);
            fieldsPanel.Children.Add(questionPanel);

            // ── Панель «С заказом» ───────────────────────────────────
            _orderPanel = new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 0),
                Visibility = Visibility.Collapsed
            };

            var orderLabelPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            orderLabelPanel.Children.Add(MakeLabel("Выберите заказ"));
            _orderCombo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                DisplayMemberPath = "Display",
                SelectedValuePath = "Id"
            };
            LoadOpenOrders();
            _orderCombo.SelectionChanged += OrderCombo_SelectionChanged;
            orderLabelPanel.Children.Add(_orderCombo);
            _orderPanel.Children.Add(orderLabelPanel);

            var dressLabelPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            dressLabelPanel.Children.Add(MakeLabel("Платье (доступные по типу заказа)"));
            _dressCombo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                DisplayMemberPath = "Display",
                SelectedValuePath = "Id"
            };
            dressLabelPanel.Children.Add(_dressCombo);
            _orderPanel.Children.Add(dressLabelPanel);
            fieldsPanel.Children.Add(_orderPanel);

            // ── Панель «Без заказа» ──────────────────────────────────
            _dressPanel = new StackPanel
            {
                Margin = new Thickness(0, 0, 0, 10),
                Visibility = Visibility.Visible
            };
            _dressPanel.Children.Add(MakeLabel("Платье"));

            var freeDressCombo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                DisplayMemberPath = "Display",
                SelectedValuePath = "Id"
            };
            LoadDressesForCombo(null, freeDressCombo);
            _dressPanel.Children.Add(freeDressCombo);
            fieldsPanel.Children.Add(_dressPanel);

            _fields.Add(("@ID_dress", "Платье", freeDressCombo, false));

            if (_orderCombo.Items.Count > 0 &&
                _orderCombo.SelectedItem is ComboItem firstOrder &&
                _dressCombo != null)
            {
                LoadDressesByOrder(firstOrder.Id, _dressCombo);
            }
        }

        private void OnOrderChoiceChanged(object sender, RoutedEventArgs e)
        {
            if (_rbHasOrder == null || _rbNoOrder == null) return;
            bool hasOrder = _rbHasOrder.IsChecked == true;
            if (_orderPanel != null)
                _orderPanel.Visibility = hasOrder ? Visibility.Visible : Visibility.Collapsed;
            if (_dressPanel != null)
                _dressPanel.Visibility = hasOrder ? Visibility.Collapsed : Visibility.Visible;
        }

        private void OrderCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_orderCombo == null || _dressCombo == null) return;
            var selected = _orderCombo.SelectedItem as ComboItem;
            if (selected == null || string.IsNullOrEmpty(selected.Id))
            {
                LoadDressesForCombo(null, _dressCombo);
                return;
            }
            LoadDressesByOrder(selected.Id, _dressCombo);
        }

        private void LoadDressesByOrder(string orderId, ComboBox target)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();
                using var cmd = new SqlCommand(
                    "SELECT ID_type_dress FROM Order_c WHERE ID_order = @id", connection);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(orderId));
                var result = cmd.ExecuteScalar();
                LoadDressesForCombo(
                    result != null && result != DBNull.Value ? Convert.ToInt32(result) : (int?)null,
                    target);
            }
            catch
            {
                LoadDressesForCombo(null, target);
            }
        }

        private void LoadDressesForCombo(int? typeId, ComboBox target)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                SqlCommand cmd;
                if (typeId.HasValue)
                {
                    cmd = new SqlCommand(@"
                        SELECT d.ID_dress, d.Name_dress, d.Color_dress,
                               d.Price_dress, t.Type_dress
                        FROM Dress d
                        JOIN Type_of_dress t ON t.ID_Type_of_dress = d.ID_type_dress
                        WHERE d.ID_type_dress = @typeId
                        ORDER BY d.Name_dress", connection);
                    cmd.Parameters.AddWithValue("@typeId", typeId.Value);
                }
                else
                {
                    cmd = new SqlCommand(@"
                        SELECT d.ID_dress, d.Name_dress, d.Color_dress,
                               d.Price_dress, t.Type_dress
                        FROM Dress d
                        JOIN Type_of_dress t ON t.ID_Type_of_dress = d.ID_type_dress
                        ORDER BY d.Name_dress", connection);
                }

                var items = new List<ComboItem>();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    items.Add(new ComboItem
                    {
                        Id = reader["ID_dress"].ToString()!,
                        Display = $"{reader["Name_dress"]} — {reader["Color_dress"]} " +
                                  $"({reader["Type_dress"]}) {reader["Price_dress"]} ₽"
                    });

                if (items.Count > 0)
                {
                    target.ItemsSource = items;
                    target.SelectedIndex = 0;
                }
                else
                {
                    target.ItemsSource = new List<ComboItem>
                    {
                        new() { Id = "0", Display = "— нет платьев этого типа —" }
                    };
                    target.SelectedIndex = 0;
                }
            }
            catch
            {
                target.ItemsSource = new List<ComboItem>();
            }
        }

        private void LoadOpenOrders()
        {
            if (_orderCombo == null) return;
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();
                using var cmd = new SqlCommand(@"
                    SELECT o.ID_order,
                           b.buyer_name + ' — ' + t.Type_dress
                               + ' (' + o.Status_order + ')' AS display
                    FROM Order_c o
                    JOIN Buyer         b ON b.ID_buyer         = o.ID_buyer
                    JOIN Type_of_dress t ON t.ID_Type_of_dress = o.ID_type_dress
                    WHERE o.ID_receipt IS NULL
                    ORDER BY o.ID_order DESC", connection);

                var items = new List<ComboItem>();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    items.Add(new ComboItem
                    {
                        Id = reader["ID_order"].ToString()!,
                        Display = reader["display"].ToString()!
                    });

                _orderCombo.ItemsSource = items;
                if (items.Count > 0) _orderCombo.SelectedIndex = 0;
            }
            catch
            {
                _orderCombo.ItemsSource = new List<ComboItem>();
            }
        }

        // ── Остальные вспомогательные поля ──────────────────────────

        private void AddMonthCombo()
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(MakeLabel("Месяц"));

            var combo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                DisplayMemberPath = "Display",
                SelectedValuePath = "Id",
                ItemsSource = new List<ComboItem>
                {
                    new() { Id = "1",  Display = "Январь"   },
                    new() { Id = "2",  Display = "Февраль"  },
                    new() { Id = "3",  Display = "Март"     },
                    new() { Id = "4",  Display = "Апрель"   },
                    new() { Id = "5",  Display = "Май"      },
                    new() { Id = "6",  Display = "Июнь"     },
                    new() { Id = "7",  Display = "Июль"     },
                    new() { Id = "8",  Display = "Август"   },
                    new() { Id = "9",  Display = "Сентябрь" },
                    new() { Id = "10", Display = "Октябрь"  },
                    new() { Id = "11", Display = "Ноябрь"   },
                    new() { Id = "12", Display = "Декабрь"  }
                },
                SelectedIndex = DateTime.Today.Month - 1
            };

            panel.Children.Add(combo);
            fieldsPanel.Children.Add(panel);
            _fields.Add(("@month_number", "Месяц", combo, false));
        }

        private void AddRegisterCombo()
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(MakeLabel("Номер кассы"));

            var combo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                DisplayMemberPath = "Display",
                SelectedValuePath = "Id",
                ItemsSource = new List<ComboItem>
                {
                    new() { Id = "1", Display = "Касса №1" },
                    new() { Id = "2", Display = "Касса №2" },
                    new() { Id = "3", Display = "Касса №3" },
                    new() { Id = "4", Display = "Касса №4" },
                    new() { Id = "5", Display = "Касса №5" }
                },
                SelectedIndex = 0
            };

            panel.Children.Add(combo);
            fieldsPanel.Children.Add(panel);
            _fields.Add(("@register_number", "Номер кассы", combo, false));
        }

        private void AddStatusCombo()
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(MakeLabel("Статус заказа"));

            _statusCombo = new ComboBox
            {
                FontSize = 13,
                Padding = new Thickness(8, 6, 8, 6),
                FontFamily = new FontFamily("Georgia"),
                ItemsSource = new[] { "Arrived", "On the road", "In stock" },
                SelectedIndex = 0
            };

            panel.Children.Add(_statusCombo);
            fieldsPanel.Children.Add(panel);
        }

        private TextBlock MakeLabel(string text) => new()
        {
            Text = text,
            FontSize = 12,
            Foreground = new SolidColorBrush(Color.FromRgb(90, 48, 96)),
            Margin = new Thickness(0, 0, 0, 3),
            FontFamily = new FontFamily("Georgia")
        };

        private bool IsNumericChar(string text)
        {
            foreach (char c in text)
                if (!char.IsDigit(c) && c != '.' && c != ',') return false;
            return true;
        }

        // ── Генерация ID ─────────────────────────────────────────────

        private int GetNextId(SqlConnection connection, string table, string idColumn)
        {
            var limitedTables = new HashSet<string>
                { "Provider_d", "Manufacturer", "Dress_Material", "Type_of_dress" };

            if (limitedTables.Contains(table))
            {
                using var cmd = new SqlCommand($@"
                    SELECT TOP 1 n FROM (
                        SELECT TOP 90 10 + ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n
                        FROM master..spt_values
                    ) nums
                    WHERE n NOT IN (SELECT [{idColumn}] FROM [{table}])
                    ORDER BY n", connection);

                var result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    throw new Exception($"Диапазон ID (10–99) для таблицы «{table}» исчерпан.");
                return Convert.ToInt32(result);
            }

            using var cmd2 = new SqlCommand(
                $"SELECT ISNULL(MAX([{idColumn}]), 0) + 1 FROM [{table}]", connection);
            return Convert.ToInt32(cmd2.ExecuteScalar());
        }

        private string GenerateNextTextId(SqlConnection connection,
            string table, string idColumn, string prefix)
            => TextIdGenerator.Next(connection, null, table, idColumn, prefix);

        // ── Сохранение ───────────────────────────────────────────────

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            tbError.Text = "";

            foreach (var (pName, label, control, _) in _fields)
            {
                if (pName == "@ID_dress" && _rbHasOrder?.IsChecked == true) continue;

                if (control is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
                {
                    tbError.Text = $"Пожалуйста, заполните поле «{label}».";
                    tb.Focus();
                    return;
                }
                if (control is ComboBox cb && cb.SelectedItem == null)
                {
                    tbError.Text = $"Пожалуйста, выберите «{label}».";
                    return;
                }
                if (control is DatePicker dp && dp.SelectedDate == null)
                {
                    tbError.Text = $"Пожалуйста, выберите дату «{label}».";
                    return;
                }
            }

            foreach (var (paramName, label, control, _) in _fields)
            {
                if (control is TextBox tb &&
                    (paramName == "@current_account" || paramName == "@buyer_current_account") &&
                    !tb.Text.Contains("@"))
                {
                    tbError.Text = $"Поле «{label}»: введите корректный email (должен содержать @).";
                    tb.Focus();
                    return;
                }
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                if (_tableName == "Receipt" && !_isEdit)
                {
                    SaveNewReceipt(connection);
                    return;
                }

                using var cmd = new SqlCommand(GetProcedureName(), connection);
                cmd.CommandType = CommandType.StoredProcedure;

                if (_isEdit && _editRow != null)
                {
                    var (idCol, idParam) = GetIdColumnAndParam();
                    if (idCol != "")
                        cmd.Parameters.AddWithValue(idParam,
                            Convert.ToInt16(_editRow[idCol]));
                    else if (_tableName == "Delivery_document")
                        cmd.Parameters.AddWithValue("@ID_document",
                            _editRow["ID_document"].ToString()!.Trim());
                    else if (_tableName == "Receipt")
                        cmd.Parameters.AddWithValue("@ID_number",
                            _editRow["ID_number"].ToString()!.Trim());
                }
                else
                {
                    var (idTable, idColumn) = GetIdInfo();
                    if (idTable != "")
                    {
                        int nextId = GetNextId(connection, idTable, idColumn);
                        cmd.Parameters.AddWithValue(GetIdParamName(), nextId);
                    }

                    if (_tableName == "Delivery_document")
                        cmd.Parameters.AddWithValue("@ID_document",
                            GenerateNextTextId(connection, "Delivery_document", "ID_document", "D"));
                }

                foreach (var (paramName, label, control, isNumeric) in _fields)
                {
                    if (control is TextBox tb)
                    {
                        if (isNumeric)
                        {
                            if (!decimal.TryParse(tb.Text.Replace(',', '.'),
                                    System.Globalization.NumberStyles.Any,
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    out decimal numVal))
                            {
                                tbError.Text = $"Поле «{label}»: введите корректное число.";
                                return;
                            }
                            cmd.Parameters.AddWithValue(paramName, numVal);
                        }
                        else
                            cmd.Parameters.AddWithValue(paramName, tb.Text.Trim());
                    }
                    else if (control is DatePicker dp)
                    {
                        cmd.Parameters.AddWithValue(paramName,
                            dp.SelectedDate!.Value.ToString("yyyy-MM-dd"));
                    }
                    else if (control is ComboBox cb)
                    {
                        var selected = cb.SelectedItem as ComboItem;
                        cmd.Parameters.AddWithValue(paramName, selected?.Id ?? "0");
                    }
                }

                if (_tableName == "Order_c" && _statusCombo != null)
                    cmd.Parameters.AddWithValue("@Status_order",
                        _statusCombo.SelectedItem?.ToString() ?? "In stock");

                cmd.ExecuteNonQuery();

                if (_isEdit)
                    MessageBox.Show($"Запись успешно обновлена.", "Редактирование",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                else
                    MessageBox.Show($"Запись успешно добавлена.", "Добавление",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (SqlException ex)
            {
                tbError.Text = ex.Number switch
                {
                    2627 or 2601 => "Такая запись уже существует.",
                    547 => "Выбранная связанная запись не найдена в базе.",
                    515 => "Одно из обязательных полей не заполнено.",
                    8115 => "Введённое число слишком большое.",
                    50000 => ex.Message,
                    _ => $"Ошибка БД ({ex.Number}): {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                tbError.Text = $"Неожиданная ошибка: {ex.Message}";
            }
        }

        // ── Создание чека через SellDress ────────────────────────────

        private void SaveNewReceipt(SqlConnection connection)
        {
            string receiptDate = "";
            string receiptTime = "";
            string amount = "";
            string register = "";

            foreach (var (paramName, _, control, _) in _fields)
            {
                if (paramName == "@ID_dress") continue;

                string val = control switch
                {
                    TextBox tb => tb.Text.Trim(),
                    DatePicker dp => dp.SelectedDate?.ToString("yyyy-MM-dd") ?? "",
                    ComboBox cb => (cb.SelectedItem as ComboItem)?.Id ?? "",
                    _ => ""
                };

                switch (paramName)
                {
                    case "@receipt_data": receiptDate = val; break;
                    case "@receipt_time": receiptTime = val; break;
                    case "@receipt_product_amount": amount = val; break;
                    case "@register_number": register = val; break;
                }
            }

            bool hasOrder = _rbHasOrder?.IsChecked == true;
            string idDress = "";
            string idOrderStr = "";

            if (hasOrder)
            {
                if (_dressCombo?.SelectedItem is ComboItem dressItem && dressItem.Id != "0")
                    idDress = dressItem.Id;
                else { tbError.Text = "Пожалуйста, выберите платье из списка."; return; }

                if (_orderCombo?.SelectedItem is ComboItem orderItem)
                    idOrderStr = orderItem.Id;
                else { tbError.Text = "Пожалуйста, выберите заказ."; return; }
            }
            else
            {
                foreach (var (paramName, _, control, _) in _fields)
                {
                    if (paramName == "@ID_dress" && control is ComboBox cb)
                    {
                        idDress = (cb.SelectedItem as ComboItem)?.Id ?? "";
                        break;
                    }
                }
            }

            if (!short.TryParse(amount, out short amountVal) || amountVal <= 0)
            { tbError.Text = "Количество должно быть целым числом больше 0."; return; }

            if (!byte.TryParse(register, out byte registerVal) || registerVal <= 0)
            { tbError.Text = "Выберите номер кассы."; return; }

            if (!short.TryParse(idDress, out short idDressVal))
            { tbError.Text = "Выберите платье."; return; }

            var idNumber = GenerateNextTextId(connection, "Receipt", "ID_number", "R");

            using var cmd = new SqlCommand("SellDress", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_number", idNumber);
            cmd.Parameters.AddWithValue("@receipt_date", receiptDate);
            cmd.Parameters.AddWithValue("@receipt_time", receiptTime);
            cmd.Parameters.AddWithValue("@ID_dress", idDressVal);
            cmd.Parameters.AddWithValue("@amount", amountVal);
            cmd.Parameters.AddWithValue("@register", registerVal);

            if (!string.IsNullOrEmpty(idOrderStr) &&
                short.TryParse(idOrderStr, out short idOrderVal))
                cmd.Parameters.AddWithValue("@ID_order", idOrderVal);
            else
                cmd.Parameters.AddWithValue("@ID_order", DBNull.Value);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Продажа оформлена успешно.", "Чек создан",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (SqlException ex)
            {
                tbError.Text = ex.Number == 50000
                    ? ex.Message
                    : $"Ошибка БД ({ex.Number}): {ex.Message}";
            }
        }

        // ── Вспомогательные ──────────────────────────────────────────

        private (string idColumn, string idParam) GetIdColumnAndParam() => _tableName switch
        {
            "Provider_d" => ("ID_provider", "@ID_provider"),
            "Buyer" => ("ID_buyer", "@ID_buyer"),
            "Manufacturer" => ("ID_Manufacturer", "@ID_Manufacturer"),
            "Dress_Material" => ("ID_Material", "@ID_Material"),
            "Type_of_dress" => ("ID_Type_of_dress", "@ID_Type_of_dress"),
            "Dress" => ("ID_dress", "@ID_dress"),
            "Order_c" => ("ID_order", "@ID_order"),
            _ => ("", "")
        };

        private (string table, string column) GetIdInfo() => _tableName switch
        {
            "Provider_d" => ("Provider_d", "ID_provider"),
            "Buyer" => ("Buyer", "ID_buyer"),
            "Manufacturer" => ("Manufacturer", "ID_Manufacturer"),
            "Dress_Material" => ("Dress_Material", "ID_Material"),
            "Type_of_dress" => ("Type_of_dress", "ID_Type_of_dress"),
            "Dress" => ("Dress", "ID_dress"),
            "Order_c" => ("Order_c", "ID_order"),
            _ => ("", "")
        };

        private string GetIdParamName() => _tableName switch
        {
            "Provider_d" => "@ID_provider",
            "Buyer" => "@ID_buyer",
            "Manufacturer" => "@ID_Manufacturer",
            "Dress_Material" => "@ID_Material",
            "Type_of_dress" => "@ID_Type_of_dress",
            "Dress" => "@ID_dress",
            "Order_c" => "@ID_order",
            _ => ""
        };

        private string GetProcedureName() => _tableName switch
        {
            "Provider_d" => _isEdit ? "UpdateProviderSafe" : "AddProviderSafe",
            "Buyer" => _isEdit ? "UpdateBuyerSafe" : "AddBuyerSafe",
            "Manufacturer" => _isEdit ? "UpdateManufacturerSafe" : "AddManufacturerSafe",
            "Dress_Material" => _isEdit ? "UpdateDressMaterialSafe" : "AddDressMaterialSafe",
            "Type_of_dress" => _isEdit ? "UpdateTypeOfDressSafe" : "AddTypeOfDressSafe",
            "Dress" => _isEdit ? "UpdateDressSafe" : "AddDressSafe",
            "Order_c" => _isEdit ? "UpdateOrderSafe" : "AddOrderSafe",
            "Delivery_document" => _isEdit ? "UpdateDeliveryDocumentSafe" : "AddDeliveryDocumentSafe",
            "Accounting_journal" => _isEdit ? "UpdateAccountingJournalSafe" : "AddAccountingJournalSafe",
            "Receipt" => "UpdateReceiptSafe",
            _ => throw new Exception("Процедура не найдена")
        };

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }

    public class ComboItem
    {
        public string Id { get; set; } = "";
        public string Display { get; set; } = "";
    }
}