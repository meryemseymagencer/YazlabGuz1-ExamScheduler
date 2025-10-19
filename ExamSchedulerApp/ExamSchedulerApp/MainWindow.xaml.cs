using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace ExamSchedulerApp
{
    public partial class MainWindow : Window
    {
        // SQL bağlantı cümlesi
        private string connectionString = @"Server=localhost;Database=ExamScheduler;Trusted_Connection=True;";
        public MainWindow()
        {
            InitializeComponent();

            // Eğer "beni hatırla" aktifse alanları doldur
            if (Properties.Settings.Default.RememberMe)
            {
                txtEmail.Text = Properties.Settings.Default.SavedEmail;
                txtPassword.Password = Properties.Settings.Default.SavedPassword;
                chkRemember.IsChecked = true;
            }
        }
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Kayıt işlemi henüz eklenmedi.");
        }

        private void BtnForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            ForgotPasswordWindow forgot = new ForgotPasswordWindow();
            forgot.ShowDialog();
        }


      

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (email == "" || password == "")
            {
                MessageBox.Show("Lütfen email ve şifre giriniz.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // 🔹 Giriş başarılı → bilgileri kaydet
                        if (chkRemember.IsChecked == true)
                        {
                            Properties.Settings.Default.SavedEmail = email;
                            Properties.Settings.Default.SavedPassword = password;
                            Properties.Settings.Default.RememberMe = true;
                        }
                        else
                        {
                            Properties.Settings.Default.SavedEmail = "";
                            Properties.Settings.Default.SavedPassword = "";
                            Properties.Settings.Default.RememberMe = false;
                        }
                        Properties.Settings.Default.Save();

                        string role = reader["Role"].ToString();
                        int departmentId = Convert.ToInt32(reader["DepartmentID"]);

                        MessageBox.Show($"Giriş başarılı! Rol: {role}");

                        if (role == "admin")
                        {
                            AdminWindow admin = new AdminWindow();
                            admin.Show();
                        }
                        else if (role == "coordinator")
                        {
                            CoordinatorWindow coord = new CoordinatorWindow(departmentId);
                            coord.Show();
                        }

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Hatalı email veya şifre!");
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

    }
}
