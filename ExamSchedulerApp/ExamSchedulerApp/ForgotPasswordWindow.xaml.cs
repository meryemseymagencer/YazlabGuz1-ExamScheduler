using System;
using System.Data.SqlClient;
using System.Windows;

namespace ExamSchedulerApp
{
    public partial class ForgotPasswordWindow : Window
    {
        private string connectionString = @"Server=localhost;Database=ExamScheduler;Trusted_Connection=True;";

        public ForgotPasswordWindow()
        {
            InitializeComponent();
        }

        private void BtnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmailReset.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Lütfen e-posta adresinizi girin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    reader.Close();

                    // 🔹 Rastgele yeni şifre üret
                    string newPassword = Guid.NewGuid().ToString().Substring(0, 8);

                    // 🔹 Şifreyi güncelle
                    SqlCommand updateCmd = new SqlCommand(
                        "UPDATE Users SET Password = @Password WHERE Email = @Email", conn);
                    updateCmd.Parameters.AddWithValue("@Password", newPassword);
                    updateCmd.Parameters.AddWithValue("@Email", email);
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show($"Yeni şifreniz: {newPassword}");
                }
                else
                {
                    MessageBox.Show("Bu e-posta sistemde kayıtlı değil!");
                }
            }
        }
    }
}
