using ExcelDataReader;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ExamSchedulerApp
{
    public partial class CoordinatorWindow : Window
    {
        private int _departmentId;
        private string _connectionString = @"Server=localhost;Database=ExamScheduler;Trusted_Connection=True;";

        public CoordinatorWindow(int departmentId)
        {
            InitializeComponent();
            _departmentId = departmentId;
            LoadClassrooms(); // Sayfa açılır açılmaz listeyi getir

        }

        private void BtnAddClassroom_Click(object sender, RoutedEventArgs e)
        {
            string code = txtCode.Text.Trim();
            string name = txtName.Text.Trim();
            int capacity, rowCount, columnCount, seatType;

            if (!int.TryParse(txtCapacity.Text, out capacity) ||
                !int.TryParse(txtRowCount.Text, out rowCount) ||
                !int.TryParse(txtColCount.Text, out columnCount) ||
                cbSeatType.SelectedItem == null)
            {
                MessageBox.Show("Tüm alanları doğru biçimde doldurmalısınız.");
                return;
            }

            seatType = int.Parse(((ComboBoxItem)cbSeatType.SelectedItem).Tag.ToString());

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO Classrooms 
                          (DepartmentID, Code, Name, Capacity, Row_Count, ColumnCount, SeatType)
                           VALUES (@DeptID, @Code, @Name, @Capacity, @Row, @Col, @SeatType)";
    
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DeptID", _departmentId);
                    cmd.Parameters.AddWithValue("@Code", code);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Capacity", capacity);
                    cmd.Parameters.AddWithValue("@Row", rowCount);
                    cmd.Parameters.AddWithValue("@Col", columnCount);
                    cmd.Parameters.AddWithValue("@SeatType", seatType);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblResult.Text = "Derslik başarıyla eklendi.";
                        ClearInputs();
                        LoadClassrooms(); //  Yeni eklenen kayıt hemen görünür - yüklenen/kaydedilen derslikleri görüntülememizi sağlar
                    }

                    else
                    {
                        lblResult.Text = "Kayıt eklenemedi!";
                        lblResult.Foreground = System.Windows.Media.Brushes.Red;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void LoadClassrooms()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT Code AS [Derslik Kodu],
                                   Name AS [Derslik Adı],
                                   Capacity AS [Kapasite],
                                   Row_Count AS [Satır Sayısı],
                                   ColumnCount AS [Sütun Sayısı],
                                   SeatType AS [Sıra Yapısı]
                             FROM Classrooms
                             WHERE DepartmentID = @DeptID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DeptID", _departmentId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgClassrooms.ItemsSource = dt.DefaultView;

                    //  Derslik varsa butonları göster, yoksa gizle
                    if (dt.Rows.Count > 0)
                    {
                        PanelIslemButonlari.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        PanelIslemButonlari.Visibility = Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Derslikler yüklenirken hata oluştu: " + ex.Message);
                }
            }
        }
        private void BtnUpdateClassroom_Click(object sender, RoutedEventArgs e)
        {
            if (dgClassrooms.SelectedItem is DataRowView row)
            {
                string code = txtCode.Text.Trim();
                string name = txtName.Text.Trim();
                int capacity = int.Parse(txtCapacity.Text);
                int rowCount = int.Parse(txtRowCount.Text);
                int colCount = int.Parse(txtColCount.Text);
                int seatType = int.Parse(cbSeatType.Text);

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Classrooms SET Name=@Name, Capacity=@Capacity, RowCount=@RowCount, ColumnCount=@ColumnCount, SeatType=@SeatType WHERE Code=@Code AND DepartmentID=@DepartmentID", conn);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Capacity", capacity);
                    cmd.Parameters.AddWithValue("@RowCount", rowCount);
                    cmd.Parameters.AddWithValue("@ColumnCount", colCount);
                    cmd.Parameters.AddWithValue("@SeatType", seatType);
                    cmd.Parameters.AddWithValue("@Code", code);
                    cmd.Parameters.AddWithValue("@DepartmentID", _departmentId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Derslik güncellendi!");
                LoadClassrooms();
            }
        }
        private void BtnDeleteClassroom_Click(object sender, RoutedEventArgs e)
        {
            if (dgClassrooms.SelectedItem is DataRowView row)
            {
                string code = row["Derslik Kodu"].ToString();

                if (MessageBox.Show("Bu dersliği silmek istediğine emin misin?", "Onay", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Classrooms WHERE Code=@Code AND DepartmentID=@DepartmentID", conn);
                        cmd.Parameters.AddWithValue("@Code", code);
                        cmd.Parameters.AddWithValue("@DepartmentID", _departmentId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Derslik silindi.");
                    LoadClassrooms();
                }
            }
        }

        private void dgClassrooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClassrooms.SelectedItem == null)
                return;

            DataRowView selectedRow = dgClassrooms.SelectedItem as DataRowView;
            if (selectedRow == null) return;

            // 1️⃣ Formu doldur
            txtCode.Text = selectedRow["Derslik Kodu"].ToString();
            txtName.Text = selectedRow["Derslik Adı"].ToString();
            txtCapacity.Text = selectedRow["Kapasite"].ToString();
            txtRowCount.Text = selectedRow["Satır Sayısı"].ToString();
            txtColCount.Text = selectedRow["Sütun Sayısı"].ToString();

            int seatType = Convert.ToInt32(selectedRow["Sıra Yapısı"]);
            foreach (ComboBoxItem item in cbSeatType.Items)
            {
                if (item.Tag.ToString() == seatType.ToString())
                {
                    cbSeatType.SelectedItem = item;
                    break;
                }
            }

            // 2️⃣ Oturma düzenini çiz
            int rowCount = Convert.ToInt32(selectedRow["Satır Sayısı"]);
            int columnCount = Convert.ToInt32(selectedRow["Sütun Sayısı"]);

            seatGrid.Children.Clear();
            seatGrid.Rows = rowCount;
            seatGrid.Columns = columnCount;

            for (int r = 0; r < rowCount; r++)
            {
                for (int c = 0; c < columnCount; c++)
                {
                    Border seat = new Border
                    {
                        Background = seatType == 2 ? Brushes.LightBlue : Brushes.LightGreen,
                        BorderBrush = Brushes.Gray,
                        BorderThickness = new Thickness(0.5),
                        CornerRadius = new CornerRadius(4),
                        Margin = new Thickness(2),
                        Child = new TextBlock
                        {
                            Text = $"{r + 1},{c + 1}",
                            FontSize = 10,
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                            VerticalAlignment = System.Windows.VerticalAlignment.Center
                        }
                    };

                    seatGrid.Children.Add(seat);
                }
            }
        }

        private void BtnLoadCourses_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Ders Listesi Excel'ini Seç"
            };

            if (ofd.ShowDialog() != true)
                return;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            try
            {
                using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet();
                    DataTable dt = result.Tables[0];

                    int currentClassLevel = 0;
                    string courseType = "Zorunlu"; // Varsayılan değer

                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string cell1 = dt.Rows[i][0]?.ToString().Trim() ?? "";
                            string cell2 = dt.Rows[i][1]?.ToString().Trim() ?? "";
                            string cell3 = dt.Rows[i][2]?.ToString().Trim() ?? "";

                            // Boş satırları geç
                            if (string.IsNullOrWhiteSpace(cell1) &&
                                string.IsNullOrWhiteSpace(cell2) &&
                                string.IsNullOrWhiteSpace(cell3))
                                continue;

                            // 🔹 1) "Seçmeli / Seçimlik" kontrolü (önce)
                            string joinedRow = $"{cell1} {cell2} {cell3}".ToLower();
                            if (joinedRow.Contains("seçmeli") || joinedRow.Contains("seçimlik"))
                            {
                                courseType = "Seçmeli";
                                continue;
                            }

                            // 🔹 2) "1. sınıf", "2. sınıf" kontrolü
                            if (Regex.IsMatch(cell1.Replace(" ", "").ToLower(), @"^\d+\.sınıf$"))
                            {
                                int.TryParse(Regex.Match(cell1, @"\d+").Value, out currentClassLevel);
                                courseType = "Zorunlu"; // yeni sınıf başladığında sıfırla
                                continue;
                            }

                            // 🔹 3) Başlık satırlarını en son kontrol et
                            if (cell1.ToUpper().Contains("DERS KODU") ||
                                cell2.ToUpper().Contains("DERSİN ADI") ||
                                cell3.ToUpper().Contains("DERSİ VEREN"))
                                continue;

                            // 🔹 4) Gerçek ders satırı mı
                            if (!string.IsNullOrWhiteSpace(cell1) &&
                                !string.IsNullOrWhiteSpace(cell2) &&
                                !string.IsNullOrWhiteSpace(cell3))
                            {
                                string code = cell1;
                                string name = cell2;
                                string instructor = cell3;

                                // Aynı ders zaten varsa ekleme
                                string checkQuery = @"SELECT COUNT(*) FROM Courses 
                                              WHERE Code = @Code AND DepartmentID = @DeptID";
                                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                                {
                                    checkCmd.Parameters.AddWithValue("@Code", code);
                                    checkCmd.Parameters.AddWithValue("@DeptID", _departmentId);
                                    int exists = (int)checkCmd.ExecuteScalar();
                                    if (exists > 0)
                                        continue;
                                }

                                // Yeni dersi ekle
                                string insertQuery = @"INSERT INTO Courses 
                            (DepartmentID, Code, Name, Instructor, ClassLevel, CourseType)
                            VALUES (@DeptID, @Code, @Name, @Instructor, @Level, @Type)";

                                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("@DeptID", _departmentId);
                                    cmd.Parameters.AddWithValue("@Code", code);
                                    cmd.Parameters.AddWithValue("@Name", name);
                                    cmd.Parameters.AddWithValue("@Instructor", instructor);
                                    cmd.Parameters.AddWithValue("@Level", currentClassLevel);
                                    cmd.Parameters.AddWithValue("@Type", courseType);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        MessageBox.Show("Ders listesi başarıyla yüklendi!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void BtnLoadStudents_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Öğrenci Listesi Excel'ini Seç"
            };

            if (ofd.ShowDialog() != true) return;

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            try
            {
                using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet();
                    DataTable dt = result.Tables[0];

                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();

                        foreach (DataRow row in dt.Rows)
                        {
                            string studentNumber = row[0]?.ToString().Trim();
                            string fullName = row[1]?.ToString().Trim();
                            string classText = row[2]?.ToString().Trim();
                            string courseCode = row[3]?.ToString().Trim();

                            if (string.IsNullOrWhiteSpace(studentNumber) ||
                                string.IsNullOrWhiteSpace(fullName) ||
                                string.IsNullOrWhiteSpace(classText) ||
                                string.IsNullOrWhiteSpace(courseCode))
                                continue;

                            // Sınıf bilgisi: "5. Sınıf" → 5
                            int classLevel = 0;
                            var match = System.Text.RegularExpressions.Regex.Match(classText, @"^(\d+)");
                            if (match.Success)
                                classLevel = int.Parse(match.Groups[1].Value);

                            // 1. Öğrenci daha önce eklenmiş mi?
                            int studentId = -1;
                            string checkStudent = "SELECT StudentID FROM Students WHERE StudentNumber = @StuNum";
                            using (SqlCommand cmd = new SqlCommand(checkStudent, conn))
                            {
                                cmd.Parameters.AddWithValue("@StuNum", studentNumber);
                                var resultId = cmd.ExecuteScalar();
                                if (resultId != null)
                                {
                                    studentId = Convert.ToInt32(resultId);
                                }
                                else
                                {
                                    // Ekle
                                    string insertStudent = @"INSERT INTO Students 
                                (StudentNumber, FullName, ClassLevel, DepartmentID)
                                VALUES (@StuNum, @Name, @ClassLevel, @DeptID);
                                SELECT SCOPE_IDENTITY();";

                                    using (SqlCommand insertCmd = new SqlCommand(insertStudent, conn))
                                    {
                                        insertCmd.Parameters.AddWithValue("@StuNum", studentNumber);
                                        insertCmd.Parameters.AddWithValue("@Name", fullName);
                                        insertCmd.Parameters.AddWithValue("@ClassLevel", classLevel);
                                        insertCmd.Parameters.AddWithValue("@DeptID", _departmentId);

                                        studentId = Convert.ToInt32(insertCmd.ExecuteScalar());
                                    }
                                }
                            }

                            // 2. Dersin ID'sini al
                            int courseId = -1;
                            string getCourse = "SELECT CourseID FROM Courses WHERE Code = @Code AND DepartmentID = @DeptID";
                            using (SqlCommand cmd = new SqlCommand(getCourse, conn))
                            {
                                cmd.Parameters.AddWithValue("@Code", courseCode);
                                cmd.Parameters.AddWithValue("@DeptID", _departmentId);

                                var courseResult = cmd.ExecuteScalar();
                                if (courseResult != null)
                                    courseId = Convert.ToInt32(courseResult);
                                else
                                    continue; // Ders bulunamadıysa geç
                            }

                            // 3. Bu ilişki zaten var mı?
                            string checkRelation = @"SELECT COUNT(*) FROM StudentCourses 
                                             WHERE StudentID = @StuID AND CourseID = @CourseID";
                            using (SqlCommand cmd = new SqlCommand(checkRelation, conn))
                            {
                                cmd.Parameters.AddWithValue("@StuID", studentId);
                                cmd.Parameters.AddWithValue("@CourseID", courseId);
                                int exists = (int)cmd.ExecuteScalar();
                                if (exists > 0) continue;
                            }

                            // 4. Ekle
                            string insertRelation = @"INSERT INTO StudentCourses (StudentID, CourseID)
                                              VALUES (@StuID, @CourseID)";
                            using (SqlCommand cmd = new SqlCommand(insertRelation, conn))
                            {
                                cmd.Parameters.AddWithValue("@StuID", studentId);
                                cmd.Parameters.AddWithValue("@CourseID", courseId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Öğrenci listesi başarıyla yüklendi!");
                        AddSearchTab(); // 📘 Dinamik olarak arama sekmesini ekle
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void AddSearchTab()
        {
            // sekme zaten varsa ekleme
            foreach (TabItem tab in MainTabs.Items)
            {
                if (tab.Header.ToString() == "Arama")
                    return;
            }

            StackPanel stack = new StackPanel { Margin = new Thickness(20) };

            TextBlock title = new TextBlock
            {
                Text = "🔍 Öğrenci / Ders Arama",
                FontWeight = FontWeights.Bold,
                FontSize = 18,
                Margin = new Thickness(0, 0, 0, 10)
            };
            stack.Children.Add(title);

            // Öğrenci arama
            TextBlock lblStu = new TextBlock { Text = "Öğrenci Numarası:", Margin = new Thickness(0, 10, 0, 2) };
            TextBox txtStu = new TextBox { Width = 200, Height = 30 };
            Button btnStuSearch = new Button
            {
                Content = "Öğrenci Ara",
                Width = 120,
                Margin = new Thickness(5)
            };
            btnStuSearch.Click += (s, e) => SearchStudent(txtStu.Text);

            // Ders arama
            TextBlock lblCourse = new TextBlock { Text = "Ders Kodu:", Margin = new Thickness(0, 20, 0, 2) };
            TextBox txtCourse = new TextBox { Width = 200, Height = 30 };
            Button btnCourseSearch = new Button
            {
                Content = "Ders Ara",
                Width = 120,
                Margin = new Thickness(5)
            };
            btnCourseSearch.Click += (s, e) => SearchCourse(txtCourse.Text);

            DataGrid grid = new DataGrid
            {
                Name = "dgSearchResults",
                AutoGenerateColumns = true,
                Margin = new Thickness(0, 20, 0, 0),
                Height = 300,
                IsReadOnly = true
            };

            stack.Children.Add(lblStu);
            stack.Children.Add(txtStu);
            stack.Children.Add(btnStuSearch);
            stack.Children.Add(lblCourse);
            stack.Children.Add(txtCourse);
            stack.Children.Add(btnCourseSearch);
            stack.Children.Add(grid);

            ScrollViewer scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = stack
            };

            TabItem searchTab = new TabItem
            {
                Header = "Arama",
                Content = scrollViewer
            };

            MainTabs.Items.Add(searchTab);
            MainTabs.SelectedItem = searchTab;
        }

        private void SearchStudent(string studentNo)
        {
            if (string.IsNullOrWhiteSpace(studentNo))
            {
                MessageBox.Show("Öğrenci numarası girin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
            SELECT c.Code AS [Ders Kodu], c.Name AS [Ders Adı]
            FROM Students s
            INNER JOIN StudentCourses sc ON s.StudentID = sc.StudentID
            INNER JOIN Courses c ON sc.CourseID = c.CourseID
            WHERE s.StudentNumber = @StuNo AND s.DepartmentID = @DeptID";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@StuNo", studentNo);
                da.SelectCommand.Parameters.AddWithValue("@DeptID", _departmentId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                    MessageBox.Show("Bu numaraya ait öğrenci veya ders bulunamadı.");

                var grid = FindDataGridByName("dgSearchResults");
                if (grid != null)
                    grid.ItemsSource = dt.DefaultView;
            }
        }

        private void SearchCourse(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                MessageBox.Show("Ders kodu girin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
            SELECT s.StudentNumber AS [Öğrenci No], s.FullName AS [Ad Soyad]
            FROM Courses c
            INNER JOIN StudentCourses sc ON c.CourseID = sc.CourseID
            INNER JOIN Students s ON s.StudentID = sc.StudentID
            WHERE c.Code = @Code AND c.DepartmentID = @DeptID";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@Code", courseCode);
                da.SelectCommand.Parameters.AddWithValue("@DeptID", _departmentId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                    MessageBox.Show("Bu ders koduna ait öğrenci bulunamadı.");

                var grid = FindDataGridByName("dgSearchResults");
                if (grid != null)
                    grid.ItemsSource = dt.DefaultView;
            }
        }

        private DataGrid FindDataGridByName(string name)
        {
            foreach (TabItem tab in MainTabs.Items)
            {
                if (tab.Content is DependencyObject root)
                {
                    var grid = FindChildByName<DataGrid>(root, name);
                    if (grid != null)
                        return grid;
                }
            }
            return null;
        }

        private T FindChildByName<T>(DependencyObject parent, string childName) where T : FrameworkElement
        {
            if (parent == null)
                return null;

            int childCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T element && element.Name == childName)
                    return element;

                var result = FindChildByName<T>(child, childName);
                if (result != null)
                    return result;
            }

            return null;
        }

        private void GenerateExamSchedule()
        {
            DateTime startDate = new DateTime(2025, 1, 13);
            DateTime endDate = new DateTime(2025, 1, 20);
            int dailyMax = 3;      // Günlük max sınav
            int examDuration = 75; // Dakika
            int waitTime = 15;     // Dakika (ileride kullanılacak)

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // 1️⃣ Sınavları al
                string examQuery = @"SELECT e.ExamID, c.Name AS CourseName, c.Code
                             FROM Exams e
                             INNER JOIN Courses c ON e.CourseID = c.CourseID
                             WHERE c.DepartmentID = @DeptID";
                SqlCommand examCmd = new SqlCommand(examQuery, conn);
                examCmd.Parameters.AddWithValue("@DeptID", _departmentId);

                List<(int ExamID, string CourseName, string CourseCode)> exams = new List<(int, string, string)>();
                using (SqlDataReader reader = examCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        exams.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
                    }
                }

                if (exams.Count == 0)
                {
                    MessageBox.Show("Bu bölüme ait sınav bulunamadı!");
                    return;
                }

                // 2️⃣ Derslikleri al
                string roomQuery = @"SELECT ClassroomID, Capacity FROM Classrooms WHERE DepartmentID = @DeptID";
                SqlCommand roomCmd = new SqlCommand(roomQuery, conn);
                roomCmd.Parameters.AddWithValue("@DeptID", _departmentId);
                List<(int RoomID, int Capacity)> classrooms = new List<(int, int)>();
               
                using (SqlDataReader reader = roomCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        classrooms.Add((reader.GetInt32(0), reader.GetInt32(1)));
                    }
                }

                // 3️⃣ Gün ve saat slotlarını oluştur
                List<(DateTime Date, TimeSpan Time)> slots = new List<(DateTime, TimeSpan)>();
                for (DateTime d = startDate; d <= endDate; d = d.AddDays(1))
                {
                    if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
                        continue; // Hafta sonlarını atla

                    for (int i = 0; i < dailyMax; i++)
                    {
                        slots.Add((d, new TimeSpan(9 + i * 2, 0, 0))); // 09:00, 11:00, 13:00
                    }
                }

                // 4️⃣ Slotlara sınavları sırayla ata
                int slotIndex = 0;
                int roomIndex = 0;
               
                List<(int ExamID, DateTime Date, TimeSpan Time, int RoomID)> schedule = new List<(int, DateTime, TimeSpan, int)>();


                foreach (var exam in exams)
                {
                    if (slotIndex >= slots.Count)
                    {
                        MessageBox.Show("Tarih aralığı yeterli değil, tüm sınavlar yerleştirilemedi!");
                        break;
                    }

                    // Dersliği sırayla seç
                    int selectedRoom = classrooms[roomIndex].RoomID;
                    schedule.Add((exam.ExamID, slots[slotIndex].Date, slots[slotIndex].Time, selectedRoom));

                    slotIndex++;
                    roomIndex = (roomIndex + 1) % classrooms.Count;
                }

                // 5️⃣ Veritabanına kaydet
                foreach (var item in schedule)
                {
                    string insertQuery = @"INSERT INTO ExamSchedule (ExamID, ExamDate, StartTime, ClassroomID)
                                   VALUES (@ExamID, @Date, @Time, @Room)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@ExamID", item.ExamID);
                    insertCmd.Parameters.AddWithValue("@Date", item.Date);
                    insertCmd.Parameters.AddWithValue("@Time", item.Time);
                    insertCmd.Parameters.AddWithValue("@Room", item.RoomID);
                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Toplam {schedule.Count} sınav planlandı ve ExamSchedule tablosuna eklendi!");
            }
        }
        private void BtnGenerateSchedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GenerateExamSchedule();

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string q = @"SELECT e.ExamID, c.Name AS [Ders Adı], 
                                es.ExamDate AS [Tarih], 
                                es.StartTime AS [Saat], 
                                cr.Name AS [Derslik]
                         FROM ExamSchedule es
                         INNER JOIN Exams e ON es.ExamID = e.ExamID
                         INNER JOIN Courses c ON e.CourseID = c.CourseID
                         INNER JOIN Classrooms cr ON es.ClassroomID = cr.ClassroomID
                         WHERE c.DepartmentID = @DeptID
                         ORDER BY es.ExamDate, es.StartTime";
                    SqlCommand cmd = new SqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@DeptID", _departmentId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgExamSchedule.ItemsSource = dt.DefaultView;
                }

                MessageBox.Show("Sınav programı başarıyla oluşturuldu ve tabloya eklendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtCode.Text = "";
            txtName.Text = "";
            txtCapacity.Text = "";
            txtRowCount.Text = "";
            txtColCount.Text = "";
            cbSeatType.SelectedIndex = -1;
        }
    }
}
