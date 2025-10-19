using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ExamSchedulerApp
{
    public partial class AdminWindow : Window
    {
        private string _connectionString = @"Server=localhost;Database=ExamScheduler;Trusted_Connection=True;";

        public AdminWindow()
        {
            InitializeComponent();
            LoadDepartments();
            LoadUsers();
        }

        // Bölümleri combobox ve tabloya yükle
        private void LoadDepartments()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Departments", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDepartment.ItemsSource = dt.DefaultView;
                cmbDepartment.DisplayMemberPath = "DepartmentName";
                cmbDepartment.SelectedValuePath = "DepartmentID";

                dgDepartments.ItemsSource = dt.DefaultView;
            }
        }

        // Kullanıcıları listele
        private void LoadUsers()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT u.UserID, u.Email, u.Password, u.Role, d.DepartmentName 
                    FROM Users u
                    LEFT JOIN Departments d ON u.DepartmentID = d.DepartmentID";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgUsers.ItemsSource = dt.DefaultView;
            }
        }

        // Yeni kullanıcı ekleme
        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Password) || cmbDepartment.SelectedValue == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string insertQuery = "INSERT INTO Users (Email, Password, Role, DepartmentID) VALUES (@Email, @Password, 'coordinator', @DepartmentID)";
                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Password.Trim());
                cmd.Parameters.AddWithValue("@DepartmentID", cmbDepartment.SelectedValue);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Yeni kullanıcı eklendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadUsers();
                    txtEmail.Clear();
                    txtPassword.Clear();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
        // Kullanıcı silme işlemi
        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silinecek kullanıcıyı seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView selectedRow = (DataRowView)dgUsers.SelectedItem;
            int userId = Convert.ToInt32(selectedRow["UserID"]);

            if (selectedRow["Role"].ToString() == "admin")
            {
                MessageBox.Show("Admin kullanıcı silinemez.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Bu kullanıcıyı silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID = @UserID", conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kullanıcı silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadUsers();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Kullanıcı güncelleme işlemi
        private void BtnUpdateUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem == null)
            {
                MessageBox.Show("Lütfen güncellenecek kullanıcıyı seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView selectedRow = (DataRowView)dgUsers.SelectedItem;
            int userId = Convert.ToInt32(selectedRow["UserID"]);

            string newEmail = txtEmail.Text.Trim();
            string newPassword = txtPassword.Password.Trim();
            object selectedDepartment = cmbDepartment.SelectedValue;

            if (string.IsNullOrWhiteSpace(newEmail) || string.IsNullOrWhiteSpace(newPassword) || selectedDepartment == null)
            {
                MessageBox.Show("Lütfen e-posta, şifre ve bölümü girin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string updateQuery = @"
            UPDATE Users 
            SET Email = @Email, Password = @Password, DepartmentID = @DepartmentID 
            WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@Email", newEmail);
                cmd.Parameters.AddWithValue("@Password", newPassword);
                cmd.Parameters.AddWithValue("@DepartmentID", selectedDepartment);
                cmd.Parameters.AddWithValue("@UserID", userId);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kullanıcı bilgileri güncellendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadUsers();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        // Seçilen kullanıcı bilgilerini forma yükle
        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is DataRowView row)
            {
                txtEmail.Text = row["Email"].ToString();
                txtPassword.Password = row["Password"].ToString();
                cmbDepartment.Text = row["DepartmentName"].ToString();
            }
        }
        // Yeni bölüm ekleme
        private void BtnAddDepartment_Click(object sender, RoutedEventArgs e)
        {
            string newDept = txtNewDepartment.Text.Trim();

            if (string.IsNullOrWhiteSpace(newDept))
            {
                MessageBox.Show("Lütfen bölüm adını giriniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Departments (DepartmentName) VALUES (@Name)", conn);
                cmd.Parameters.AddWithValue("@Name", newDept);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Bölüm eklendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    txtNewDepartment.Clear();
                    LoadDepartments();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Bölüm silme
        private void BtnDeleteDepartment_Click(object sender, RoutedEventArgs e)
        {
            if (dgDepartments.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silinecek bölümü seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgDepartments.SelectedItem;
            int deptId = Convert.ToInt32(row["DepartmentID"]);

            MessageBoxResult result = MessageBox.Show(
                "Bu bölümü silmek istediğinize emin misiniz? \nBu bölümle ilişkili kullanıcılar varsa hata oluşabilir.",
                "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Departments WHERE DepartmentID = @ID", conn);
                    cmd.Parameters.AddWithValue("@ID", deptId);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Bölüm silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadDepartments();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Bölüm güncelleme
        private void BtnUpdateDepartment_Click(object sender, RoutedEventArgs e)
        {
            if (dgDepartments.SelectedItem == null)
            {
                MessageBox.Show("Lütfen güncellenecek bölümü seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgDepartments.SelectedItem;
            int deptId = Convert.ToInt32(row["DepartmentID"]);
            string newName = txtNewDepartment.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Lütfen yeni bölüm adını giriniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Departments SET DepartmentName = @Name WHERE DepartmentID = @ID", conn);
                cmd.Parameters.AddWithValue("@Name", newName);
                cmd.Parameters.AddWithValue("@ID", deptId);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Bölüm adı güncellendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                    txtNewDepartment.Clear();
                    LoadDepartments();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Satır seçilince bölüm adını form alanına getir
        private void dgDepartments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDepartments.SelectedItem is DataRowView row)
            {
                txtNewDepartment.Text = row["DepartmentName"].ToString();
            }
        }

    }
}
