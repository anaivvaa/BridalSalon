using Microsoft.Data.SqlClient;
using practica.Services;
using practica.Ui;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace practica
{
    public partial class MainWindow : Window
    {
        private const string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        private string _currentTable = "";
        private DataTable? _currentData = null;

        private readonly Dictionary<string, string> _tableNames = new()
        {
            { "Provider_d",         "Поставщики"         },
            { "Buyer",              "Покупатели"         },
            { "Manufacturer",       "Производители"      },
            { "Dress_Material",     "Материалы"          },
            { "Type_of_dress",      "Типы платьев"       },
            { "Dress",              "Платья"             },
            { "Order_c",            "Заказы"             },
            { "Delivery_document",  "Документы доставки" },
            { "Accounting_journal", "Журнал учёта"       },
            { "Receipt",            "Чеки"               },
            { "Payment",            "Оплаты"             }
        };

        // Соответствие таблицы → имя процедуры для загрузки
        private readonly Dictionary<string, string> _loadProcedures = new()
        {
            { "Dress",              "GetDressView"             },
            { "Order_c",            "GetOrderView"             },
            { "Delivery_document",  "GetDeliveryView"          },
            { "Receipt",            "GetReceiptView"           },
            { "Payment",            "GetPaymentView"           },
        };

        public MainWindow()
        {
            InitializeComponent();
            LoadTableList();
            CreateReportFile();
        }

        private void LoadTableList()
        {
            lbTables.ItemsSource = _tableNames.Values;
        }

        private void LbTables_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbTables.SelectedItem is not string displayName) return;
            foreach (var kv in _tableNames)
            {
                if (kv.Value == displayName)
                {
                    _currentTable = kv.Key;
                    break;
                }
            }
            LoadTable(_currentTable);
        }

        private void LoadTable(string tableName)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionString);
                connection.Open();

                SqlCommand cmd;

                if (_loadProcedures.TryGetValue(tableName, out var procName))
                {
                    // ← вызываем процедуру для сложных таблиц с JOIN
                    cmd = new SqlCommand(procName, connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                }
                else if (tableName == "Accounting_journal")
                {
                    // Нужен ID_dress: без него строку нельзя ни изменить, ни удалить
                    cmd = new SqlCommand(@"
                        SELECT aj.ID_dress, d.Name_dress, aj.month_number, aj.remainings
                        FROM Accounting_journal aj
                        LEFT JOIN Dress d ON aj.ID_dress = d.ID_dress", connection);
                }
                else
                {
                    // ← простые таблицы — обычный SELECT *
                    cmd = new SqlCommand($"SELECT * FROM [{tableName}]", connection);
                }

                var adapter = new SqlDataAdapter(cmd);
                var table = new DataTable();
                adapter.Fill(table);

                _currentData = table;
                tbSearch.Text = "";

                ApplyTableToGrid(table);

                tbTableName.Text = _tableNames[tableName];
                tbSubtitle.Text = "просмотр данных";
                tbTitle.Text = _tableNames[tableName];
                tbCount.Text = $"{table.Rows.Count} записей";
                tbStatus.Text = $"✨ «{_tableNames[tableName]}» — загружено {table.Rows.Count} записей";
            }
            catch (Exception ex)
            {
                tbStatus.Text = $"Ошибка загрузки: {ex.Message}";
                MessageBox.Show($"Ошибка:\n\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyTableToGrid(DataTable table)
        {
            dgData.ItemsSource = null;
            dgData.AutoGenerateColumns = true;
            dgData.ItemsSource = table.DefaultView;

            foreach (DataGridColumn col in dgData.Columns)
            {
                string h = col.Header?.ToString() ?? "";

                // скрытие ID
                if (h.StartsWith("ID_") || h == "ID")
                    col.Visibility = Visibility.Collapsed;

                // русские названия
                col.Header = h switch
                {
                    "provider_name" => "Поставщик",
                    "adress" => "Адрес",
                    "telephone_number" => "Телефон",
                    "current_account" => "Email / счёт",
                    "buyer_name" => "Покупатель",
                    "adress_buyer" => "Адрес",
                    "buyer_telephone_number" => "Телефон",
                    "buyer_current_account" => "Email / счёт",
                    "Manufacturer" => "Производитель",
                    "Dress_Material" => "Материал",
                    "Material" => "Материал",
                    "Type_dress" => "Тип платья",
                    "Name_dress" => "Название",
                    "Price_dress" => "Цена (₽)",
                    "Date_of_manufactured" => "Дата изготовления",
                    "Color_dress" => "Цвет",
                    "Date_order" => "Дата заказа",
                    "Status_order" => "Статус",
                    "ID_document" => "№ документа",
                    "Delivery_date" => "Дата доставки",
                    "product_amount" => "Количество",
                    "month_number" => "Месяц",
                    "remainings" => "Остаток",
                    "ID_number" => "№ чека",
                    "receipt_data" => "Дата",
                    "receipt_time" => "Время",
                    "receipt_product_amount" => "Количество",
                    "register_number" => "Касса",
                    "Amount" => "Сумма (₽)",
                    "Method" => "Способ оплаты",
                    "Status" => "Статус",
                    "Payment_date" => "Дата оплаты",
                    _ => h
                };

                // ─── ФОРМАТЫ ─────────────────────────

                if (col is DataGridTextColumn textCol)
                {
                    // дата
                    if (h == "receipt_data" ||
                        h == "Date_order" ||
                        h == "Delivery_date" ||
                        h == "Payment_date" ||
                        h == "Date_of_manufactured")
                    {
                        textCol.Binding = new System.Windows.Data.Binding(h)
                        {
                            StringFormat = "dd.MM.yyyy"
                        };
                    }

                    // время
                    if (h == "receipt_time")
                    {
                        textCol.Binding = new System.Windows.Data.Binding(h)
                        {
                            StringFormat = @"hh\:mm\:ss"
                        };
                    }

                    // деньги
                    if (h == "Price_dress" || h == "Amount")
                    {
                        textCol.Binding = new System.Windows.Data.Binding(h)
                        {
                            StringFormat = "N2"
                        };
                    }
                }
            }
        }

        private void TbSearch_TextChanged(object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_currentData == null) return;

            var query = tbSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                ApplyTableToGrid(_currentData);
                tbCount.Text = $"{_currentData.Rows.Count} записей";
                return;
            }

            var filtered = _currentData.Clone();
            foreach (DataRow row in _currentData.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    if (item?.ToString()?.ToLower().Contains(query) == true)
                    {
                        filtered.ImportRow(row);
                        break;
                    }
                }
            }

            ApplyTableToGrid(filtered);

            tbCount.Text = $"{filtered.Rows.Count} из {_currentData.Rows.Count}";
            tbStatus.Text = filtered.Rows.Count == 0
                ? "✨ Ничего не найдено"
                : $"✨ Найдено {filtered.Rows.Count} записей";
        }

        private bool IsPaymentTable()
        {
            if (_currentTable != "Payment") return false;

            MessageBox.Show(
                "Оплаты создаются автоматически при оформлении заказа. Добавить или изменить их вручную нельзя.",
                "Оплаты", MessageBoxButton.OK, MessageBoxImage.Information);
            return true;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentTable))
            {
                MessageBox.Show("Сначала выберите таблицу.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (IsPaymentTable()) return;

            var dlg = new AddDialog(
                _currentTable, _tableNames[_currentTable], ConnectionString);
            dlg.Owner = this;
            if (dlg.ShowDialog() == true)
                LoadTable(_currentTable);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentTable))
            {
                MessageBox.Show("Сначала выберите таблицу.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (IsPaymentTable()) return;

            if (dgData.SelectedItem == null)
            {
                MessageBox.Show("Выберите строку для редактирования.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var row = (dgData.SelectedItem as DataRowView)?.Row;
            if (row == null) return;

            var dlg = new AddDialog(
                _currentTable, _tableNames[_currentTable], ConnectionString, row);
            dlg.Owner = this;
            if (dlg.ShowDialog() == true)
                LoadTable(_currentTable);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentTable))
            {
                MessageBox.Show("Сначала выберите таблицу.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (dgData.SelectedItem == null)
            {
                MessageBox.Show("Выберите строку для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var row = (dgData.SelectedItem as DataRowView)?.Row;
            if (row == null) return;

            var (idColumn, nameColumn) = GetIdAndNameColumns(_currentTable);
            var idValue = row[idColumn]?.ToString() ?? "";
            var nameValue = nameColumn != "" ? row[nameColumn]?.ToString() ?? "" : idValue;

            var result = MessageBox.Show(
                $"Удалить запись «{nameValue}»?\n\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var connection = new SqlConnection(ConnectionString);
                connection.Open();

                using var cmd = new SqlCommand(GetDeleteProcedure(_currentTable), connection);
                cmd.CommandType = CommandType.StoredProcedure;

                if (_currentTable == "Accounting_journal")
                {
                    cmd.Parameters.AddWithValue("@ID_dress", row["ID_dress"]);
                    cmd.Parameters.AddWithValue("@month_number", row["month_number"]);
                }
                else if (_currentTable == "Delivery_document" || _currentTable == "Receipt")
                {
                    cmd.Parameters.AddWithValue(GetDeleteParamName(_currentTable), idValue.Trim());
                }
                else
                {
                    cmd.Parameters.AddWithValue(GetDeleteParamName(_currentTable), Convert.ToInt16(idValue));
                }

                if (_currentTable == "Receipt")
                {
                    // Сначала отвязываем чек от заказа, иначе внешний ключ не даст его удалить.
                    // Если возврат не пройдёт, отвязка тоже отменится.
                    using var tx = connection.BeginTransaction();
                    using var unlink = new SqlCommand(
                        "UPDATE Order_c SET ID_receipt = NULL WHERE ID_receipt = @id", connection, tx);
                    unlink.Parameters.AddWithValue("@id", idValue.Trim());
                    unlink.ExecuteNonQuery();

                    cmd.Transaction = tx;
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }
                else
                {
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Запись «{nameValue}» успешно удалена.", "Удалено",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                tbStatus.Text = $"✨ Запись «{nameValue}» удалена.";
                LoadTable(_currentTable);
            }
            catch (SqlException ex)
            {
                var friendlyMsg = _currentTable switch
                {
                    "Dress" =>
                        "Невозможно удалить платье — оно участвует в поставках, " +
                        "продажах или журнале учёта.\n\n" +
                        "Сначала удалите все связанные чеки, документы доставки " +
                        "и записи журнала для этого платья.",
                    "Provider_d" => "Невозможно удалить поставщика — для него есть документы доставки.",
                    "Buyer" => "Невозможно удалить покупателя — для него есть заказы.",
                    "Manufacturer" => "Невозможно удалить производителя — он используется в платьях.",
                    "Dress_Material" => "Невозможно удалить материал — он используется в платьях.",
                    "Type_of_dress" => "Невозможно удалить тип платья — он используется в платьях или заказах.",
                    _ => ex.Number switch
                    {
                        547 => "Невозможно удалить — запись связана с другими данными.",
                        _ => $"Ошибка: {ex.Message}"
                    }
                };

                MessageBox.Show(friendlyMsg, "Удаление невозможно",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                tbStatus.Text = $"⚠ Удаление «{nameValue}» невозможно.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private (string idColumn, string nameColumn)
            GetIdAndNameColumns(string table) => table switch
            {
                "Provider_d" => ("ID_provider", "provider_name"),
                "Buyer" => ("ID_buyer", "buyer_name"),
                "Manufacturer" => ("ID_Manufacturer", "Manufacturer"),
                "Dress_Material" => ("ID_Material", "Material"),
                "Type_of_dress" => ("ID_Type_of_dress", "Type_dress"),
                "Dress" => ("ID_dress", "Name_dress"),
                "Order_c" => ("ID_order", "Status_order"),
                "Delivery_document" => ("ID_document", "ID_document"),
                "Accounting_journal" => ("ID_dress", "month_number"),
                "Receipt" => ("ID_number", "ID_number"),
                "Payment" => ("ID_payment", "ID_payment"),
                _ => ("", "")
            };

        private string GetDeleteProcedure(string table) => table switch
        {
            "Provider_d" => "DeleteProviderSafe",
            "Buyer" => "DeleteBuyerSafe",
            "Manufacturer" => "DeleteManufacturerSafe",
            "Dress_Material" => "DeleteDressMaterialSafe",
            "Type_of_dress" => "DeleteTypeOfDressSafe",
            "Dress" => "DeleteDressSafe",
            "Order_c" => "DeleteOrderSafe",
            "Delivery_document" => "DeleteDeliveryDocumentSafe",
            "Accounting_journal" => "DeleteAccountingJournalSafe",
            "Receipt" => "ReturnDress",
            "Payment" => "DeletePaymentSafe",
            _ => throw new Exception("Процедура удаления не найдена")
        };

        private string GetDeleteParamName(string table) => table switch
        {
            "Provider_d" => "@ID_provider",
            "Buyer" => "@ID_buyer",
            "Manufacturer" => "@ID_Manufacturer",
            "Dress_Material" => "@ID_Material",
            "Type_of_dress" => "@ID_Type_of_dress",
            "Dress" => "@ID_dress",
            "Order_c" => "@ID_order",
            "Delivery_document" => "@ID_document",
            "Receipt" => "@ID_receipt",
            "Payment" => "@ID_payment",
            _ => ""
        };

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new ReportsWindow(ConnectionString);
            dlg.Owner = this;
            dlg.ShowDialog();
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new DashboardWindow(ConnectionString);
            dlg.Owner = this;
            dlg.ShowDialog();
        }

        private void CreateReportFile()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Report");
            Directory.CreateDirectory(dir);

            #region SalesList.frx
            string salesListFrx = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Report xmlns=""http://www.fast-report.com/Report"" ScriptLanguage=""CSharp"">
  <Dictionary>
    <TableDataSource Name=""salesView"" ReferenceName=""salesView""/>
  </Dictionary>
  <ReportPage Name=""Page1"">
    <PageHeader Height=""40"">
      <TextObject Width=""718"" Height=""30"" Top=""5"" Text=""СПИСОК ПРОДАЖ"" HorzAlign=""Center"" Font=""Arial;16b""/>
    </PageHeader>
    <ColumnHeader Height=""25"">
      <TextObject Left=""0"" Width=""80"" Text=""ID""/>
      <TextObject Left=""80"" Width=""200"" Text=""Товар""/>
      <TextObject Left=""280"" Width=""100"" Text=""Кол-во""/>
      <TextObject Left=""380"" Width=""100"" Text=""Цена""/>
      <TextObject Left=""480"" Width=""200"" Text=""Дата""/>
    </ColumnHeader>
    <DataBand Height=""25"" DataSource=""salesView"">
      <TextObject Left=""0"" Width=""80"" Text=""[salesView.Id]""/>
      <TextObject Left=""80"" Width=""200"" Text=""[salesView.Product]""/>
      <TextObject Left=""280"" Width=""100"" Text=""[salesView.Quantity]""/>
      <TextObject Left=""380"" Width=""100"" Text=""[salesView.Price]""/>
      <TextObject Left=""480"" Width=""200"" Text=""[salesView.Date]""/>
    </DataBand>
    <PageFooter Height=""25"">
      <TextObject Width=""200"" Height=""20"" Right=""0"" Text=""Страница [Page#]""/>
    </PageFooter>
  </ReportPage>
</Report>";
            File.WriteAllText(Path.Combine(dir, "SalesList.frx"), salesListFrx, System.Text.Encoding.UTF8);
            #endregion

            #region SalesFilter.frx
            string salesFilterFrx = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Report xmlns=""http://www.fast-report.com/Report"" ScriptLanguage=""CSharp"">
  <Dictionary>
    <Parameter Name=""StartDate"" Type=""DateTime""/>
    <Parameter Name=""EndDate"" Type=""DateTime""/>
    <TableDataSource Name=""salesView"" ReferenceName=""salesView""/>
  </Dictionary>
  <ReportPage Name=""Page1"">
    <PageHeader Height=""50"">
      <TextObject Width=""718"" Height=""20"" Text=""ОТЧЕТ ПО ФИЛЬТРУ"" HorzAlign=""Center"" Font=""Arial;14b""/>
      <TextObject Top=""25"" Width=""718"" Height=""20"" Text=""Период: [StartDate] - [EndDate]"" HorzAlign=""Center""/>
    </PageHeader>
    <DataBand Height=""25"" DataSource=""salesView"" Filter=""[salesView.Date] &gt;= &lt;StartDate&gt; and [salesView.Date] &lt;= &lt;EndDate&gt;"">
      <TextObject Width=""200"" Text=""[salesView.Product]""/>
      <TextObject Left=""200"" Width=""100"" Text=""[salesView.Quantity]""/>
      <TextObject Left=""300"" Width=""100"" Text=""[salesView.Price]""/>
      <TextObject Left=""400"" Width=""200"" Text=""[salesView.Date]""/>
    </DataBand>
    <PageFooter Height=""25"">
      <TextObject Width=""200"" Height=""20"" Right=""0"" Text=""Страница [Page#]""/>
    </PageFooter>
  </ReportPage>
</Report>";
            File.WriteAllText(Path.Combine(dir, "SalesFilter.frx"), salesFilterFrx, System.Text.Encoding.UTF8);
            #endregion

            #region SalesAnalytics.frx
            string salesAnalyticsFrx = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Report xmlns=""http://www.fast-report.com/Report"" ScriptLanguage=""CSharp"">
  <Dictionary>
    <TableDataSource Name=""salesView"" ReferenceName=""salesView""/>
  </Dictionary>
  <ReportPage Name=""Page1"">
    <PageHeader Height=""40"">
      <TextObject Width=""718"" Height=""30"" Top=""5"" Text=""АНАЛИТИКА ПО ТОВАРАМ"" HorzAlign=""Center"" Font=""Arial;16b""/>
    </PageHeader>
    <GroupHeader Height=""25"" Condition=""[salesView.Product]"">
      <TextObject Width=""300"" Text=""[salesView.Product]"" Font=""Arial;12b""/>
    </GroupHeader>
    <DataBand Height=""20"" DataSource=""salesView"">
      <TextObject Left=""0"" Width=""150"" Text=""Кол-во: [salesView.Quantity]""/>
      <TextObject Left=""160"" Width=""150"" Text=""Цена: [salesView.Price]""/>
    </DataBand>
    <GroupFooter Height=""25"">
      <TextObject Width=""300"" Text=""Итого: [Sum(&lt;salesView.Quantity&gt;,GroupHeader1)]"" Font=""Arial;10b""/>
    </GroupFooter>
    <PageFooter Height=""25"">
      <TextObject Width=""200"" Height=""20"" Right=""0"" Text=""Страница [Page#]""/>
    </PageFooter>
  </ReportPage>
</Report>";
            File.WriteAllText(Path.Combine(dir, "SalesAnalytics.frx"), salesAnalyticsFrx, System.Text.Encoding.UTF8);
            #endregion
        }

        private void BtnShop_Click(object sender, RoutedEventArgs e)
        {
            var shop = new ClientShopWindow(0, "");
            shop.Owner = this;
            shop.ShowDialog();
        }

        private void BtnBackup_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Сохранить резервную копию",
                Filter = "Backup files (*.bak)|*.bak",
                FileName = $"WeddingDresses_{DateTime.Now:yyyy-MM-dd_HH-mm}.bak",
                InitialDirectory = @"C:\Backup"
            };

            if (dlg.ShowDialog() != true) return;

            string backupPath = dlg.FileName;

            try
            {
                tbStatus.Text = "⏳ Создание резервной копии...";
                this.IsEnabled = false;

                string masterConn = ConnectionString
                    .Replace("Initial Catalog=Uchet______weddingdresses", "Initial Catalog=master");

                using var connection = new SqlConnection(masterConn);
                connection.Open();

                // Бэкап оставляем как есть — это DDL команда, не бизнес-логика
                string sql = $@"
                    BACKUP DATABASE [Uchet______weddingdresses]
                    TO DISK = N'{backupPath}'
                    WITH FORMAT, STATS = 10;";

                using var cmd = new SqlCommand(sql, connection) { CommandTimeout = 300 };
                cmd.ExecuteNonQuery();

                tbStatus.Text = $"✅ Резервная копия сохранена: {backupPath}";
                MessageBox.Show($"Резервная копия успешно создана!\n\n{backupPath}",
                    "Бэкап выполнен", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                tbStatus.Text = "⚠ Ошибка при создании бэкапа";
                MessageBox.Show($"Ошибка:\n\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { this.IsEnabled = true; }
        }

        private void BtnRestore_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Выбрать файл резервной копии",
                Filter = "Backup files (*.bak)|*.bak|All files (*.*)|*.*",
                InitialDirectory = @"C:\Backup"
            };

            if (dlg.ShowDialog() != true) return;

            string backupPath = dlg.FileName;

            var confirm = MessageBox.Show(
                $"Восстановить базу данных из файла?\n\n{backupPath}\n\n" +
                "⚠ Все текущие данные будут заменены!\n" +
                "Все активные подключения к БД будут принудительно закрыты.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                tbStatus.Text = "⏳ Восстановление базы данных...";
                this.IsEnabled = false;

                string masterConn = ConnectionString
                    .Replace("Initial Catalog=Uchet______weddingdresses", "Initial Catalog=master");

                using var connection = new SqlConnection(masterConn);
                connection.Open();

                using (var v = new SqlCommand(
                    $"RESTORE VERIFYONLY FROM DISK = N'{backupPath}';", connection)
                { CommandTimeout = 120 })
                    v.ExecuteNonQuery();

                void Run(string sql)
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Close();
                        connection.Open();
                    }
                    using var cmd = new SqlCommand(sql, connection) { CommandTimeout = 600 };
                    cmd.ExecuteNonQuery();
                }

                Run("ALTER DATABASE [Uchet______weddingdresses] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;");
                try
                {
                    Run($"RESTORE DATABASE [Uchet______weddingdresses] FROM DISK = N'{backupPath}' WITH REPLACE, RECOVERY, STATS = 10;");
                }
                finally
                {
                    Run("ALTER DATABASE [Uchet______weddingdresses] SET MULTI_USER;");
                }

                tbStatus.Text = "✅ База данных успешно восстановлена";
                MessageBox.Show("База данных успешно восстановлена!",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                if (!string.IsNullOrEmpty(_currentTable))
                    LoadTable(_currentTable);
            }
            catch (Exception ex)
            {
                tbStatus.Text = "⚠ Ошибка при восстановлении";
                MessageBox.Show($"Ошибка:\n\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { this.IsEnabled = true; }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            var about = new AboutWindow { Owner = this };
            about.ShowDialog();
        }
    }
}