using System;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace practica
{
    public partial class LoginWindow : Window
    {
        private const string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Uchet______weddingdresses;Integrated Security=True;Encrypt=False";

        public LoginWindow() => InitializeComponent();

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

               
                using var cmd = new SqlCommand("LoginUser", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                using var rdr = cmd.ExecuteReader();
                if (!rdr.Read())
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string role = rdr.GetString(0);
                rdr.Close();

                if (role == "admin")
                {
                    new MainWindow().Show();
                }
                else
                {
                    
                    using var cmdBuyer = new SqlCommand("GetBuyerIdByEmail", con);
                    cmdBuyer.CommandType = System.Data.CommandType.StoredProcedure;
                    cmdBuyer.Parameters.AddWithValue("@email", login);

                    int buyerId = 0;
                    var result = cmdBuyer.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        buyerId = Convert.ToInt32(result);

                    new ClientShopWindow(buyerId, login).Show();
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var reg = new RegisterWindow { Owner = this };
            reg.ShowDialog();
        }
    }
}