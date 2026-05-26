using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;

namespace practica
{
    public partial class RegisterWindow : Window
    {
        private const string AdminCs =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        public RegisterWindow() => InitializeComponent();

        private void TbPhone_PreviewTextInput(object sender, TextCompositionEventArgs e)
            => e.Handled = !char.IsDigit(e.Text, 0);

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            tbRegError.Visibility = Visibility.Collapsed;

            var name = tbName.Text.Trim();
            var address = tbAddress.Text.Trim();
            var phone = tbPhone.Text.Trim();
            var email = tbEmail.Text.Trim();
            var username = tbUsername.Text.Trim();
            var password = pbPassword.Password;
            var confirm = pbConfirm.Password;

            if (string.IsNullOrEmpty(name)) { ShowError("Введите имя."); return; }
            if (string.IsNullOrEmpty(address)) { ShowError("Введите адрес."); return; }
            if (phone.Length != 9) { ShowError("Телефон — ровно 9 цифр."); return; }
            if (string.IsNullOrEmpty(email)) { ShowError("Введите email."); return; }
            if (string.IsNullOrEmpty(username)) { ShowError("Введите логин."); return; }
            if (username.Length < 3) { ShowError("Логин — минимум 3 символа."); return; }
            if (string.IsNullOrEmpty(password)) { ShowError("Введите пароль."); return; }
            if (password.Length < 4) { ShowError("Пароль — минимум 4 символа."); return; }
            if (password != confirm) { ShowError("Пароли не совпадают."); return; }

            try
            {
                using var conn = new SqlConnection(AdminCs);
                conn.Open();

                using var cmdCheck = new SqlCommand(
                    "SELECT COUNT(*) FROM users WHERE username = @u", conn);
                cmdCheck.Parameters.AddWithValue("@u", username);
                if ((int)cmdCheck.ExecuteScalar() > 0)
                {
                    ShowError("Этот логин уже занят.");
                    return;
                }

                using var cmdId = new SqlCommand(
                    "SELECT ISNULL(MAX(ID_buyer), 0) + 1 FROM Buyer", conn);
                int newId = (int)cmdId.ExecuteScalar();

                using var tx = conn.BeginTransaction();
                try
                {
                    using var cmdBuyer = new SqlCommand("AddBuyerSafe", conn, tx);
                    cmdBuyer.CommandType = System.Data.CommandType.StoredProcedure;
                    cmdBuyer.Parameters.AddWithValue("@ID_buyer", newId);
                    cmdBuyer.Parameters.AddWithValue("@buyer_name", name);
                    cmdBuyer.Parameters.AddWithValue("@adress_buyer", address);
                    cmdBuyer.Parameters.AddWithValue("@buyer_telephone_number", phone);
                    cmdBuyer.Parameters.AddWithValue("@buyer_current_account", email);
                    cmdBuyer.ExecuteNonQuery();

                    using var cmdUser = new SqlCommand(
                        "INSERT INTO users (username, password, id_role, ID_buyer) VALUES (@u, @p, 2, @b)",
                        conn, tx);
                    cmdUser.Parameters.AddWithValue("@u", username);
                    cmdUser.Parameters.AddWithValue("@p", password);
                    cmdUser.Parameters.AddWithValue("@b", (short)newId);
                    cmdUser.ExecuteNonQuery();

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }

                MessageBox.Show(
                    $"Аккаунт «{name}» успешно создан!\n\nЛогин: {username}\n\nТеперь войдите.",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (SqlException ex)
            {
                ShowError(ex.Number is 2627 or 2601
                    ? "Такой пользователь уже существует."
                    : $"Ошибка БД: {ex.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        private void ShowError(string msg)
        {
            tbRegError.Text = msg;
            tbRegError.Visibility = Visibility.Visible;
        }
    }
}