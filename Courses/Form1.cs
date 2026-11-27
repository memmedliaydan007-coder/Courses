using Microsoft.Data.SqlClient;

namespace Courses;

public partial class Form1 : Form
{
    private const string ConnectionString =
        "Server=.;Database=StudentGradesDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public Form1()
    {
        InitializeComponent();

        btnCourseAdd.Click += btnCourseAdd_Click;
        btnCourseUpdate.Click += btnCourseUpdate_Click;
        bnCourseDelete.Click += bnCourseDelete_Click;
        dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        LoadCourses();
    }

    private void LoadCourses()
    {
        try
        {
            var courses = new List<Course>();

            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(
                """
                SELECT Id, Title, Credits
                FROM Courses
                ORDER BY Id
                """,
                connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                courses.Add(new Course
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    Credits = reader.GetInt32(reader.GetOrdinal("Credits"))
                });
            }

            // Form1.Designer.cs-də mövcud olan DataGridView.
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = courses;

            if (dataGridView1.Columns[nameof(Course.Id)] != null)
                dataGridView1.Columns[nameof(Course.Id)].HeaderText = "ID";

            if (dataGridView1.Columns[nameof(Course.Title)] != null)
                dataGridView1.Columns[nameof(Course.Title)].HeaderText = "Fənnin adı";

            if (dataGridView1.Columns[nameof(Course.Credits)] != null)
                dataGridView1.Columns[nameof(Course.Credits)].HeaderText = "Kredit";

            lblCourseCount.Text = $"Cəmi fənn sayı: {courses.Count}";
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Fənlər yüklənərkən SQL xətası baş verdi:\n{ex.Message}",
                "SQL xətası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private bool TryGetCourseValues(out string title, out int credits)
    {
        title = txtTitle.Text.Trim();
        credits = 0;

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Fənnin adını yazın.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitle.Focus();
            return false;
        }

        if (!int.TryParse(txtCredits.Text.Trim(), out credits) || credits < 1 || credits > 10)
        {
            MessageBox.Show("Kredit 1 ilə 10 arasında tam ədəd olmalıdır.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCredits.Focus();
            return false;
        }

        return true;
    }

    private Course? GetSelectedCourse()
    {
        return dataGridView1.CurrentRow?.DataBoundItem as Course;
    }

    private void btnCourseAdd_Click(object? sender, EventArgs e)
    {
        if (!TryGetCourseValues(out string title, out int credits))
            return;

        try
        {
            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(
                "INSERT INTO Courses (Title, Credits) VALUES (@Title, @Credits)",
                connection);
            command.Parameters.AddWithValue("@Title", title);
            command.Parameters.AddWithValue("@Credits", credits);

            connection.Open();
            command.ExecuteNonQuery();

            ClearInputs();
            LoadCourses();
        }
        catch (SqlException ex)
        {
            ShowSqlError(ex);
        }
    }

    private void btnCourseUpdate_Click(object? sender, EventArgs e)
    {
        Course? selectedCourse = GetSelectedCourse();
        if (selectedCourse is null)
        {
            MessageBox.Show("Əvvəlcə cədvəldən fənn seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryGetCourseValues(out string title, out int credits))
            return;

        try
        {
            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(
                "UPDATE Courses SET Title = @Title, Credits = @Credits WHERE Id = @Id",
                connection);
            command.Parameters.AddWithValue("@Title", title);
            command.Parameters.AddWithValue("@Credits", credits);
            command.Parameters.AddWithValue("@Id", selectedCourse.Id);

            connection.Open();
            command.ExecuteNonQuery();

            ClearInputs();
            LoadCourses();
        }
        catch (SqlException ex)
        {
            ShowSqlError(ex);
        }
    }

    private void bnCourseDelete_Click(object? sender, EventArgs e)
    {
        Course? selectedCourse = GetSelectedCourse();
        if (selectedCourse is null)
        {
            MessageBox.Show("Əvvəlcə cədvəldən fənn seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show(
            $"'{selectedCourse.Title}' fənni silinsin?",
            "Silmə təsdiqi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        try
        {
            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand("DELETE FROM Courses WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", selectedCourse.Id);

            connection.Open();
            command.ExecuteNonQuery();

            ClearInputs();
            LoadCourses();
        }
        catch (SqlException ex)
        {
            ShowSqlError(ex);
        }
    }

    private void dataGridView1_SelectionChanged(object? sender, EventArgs e)
    {
        Course? selectedCourse = GetSelectedCourse();
        if (selectedCourse is null)
            return;

        txtTitle.Text = selectedCourse.Title;
        txtCredits.Text = selectedCourse.Credits.ToString();
    }

    private void ClearInputs()
    {
        txtTitle.Clear();
        txtCredits.Clear();
        txtTitle.Focus();
    }

    private static void ShowSqlError(SqlException ex)
    {
        MessageBox.Show(
            $"SQL xətası baş verdi:\n{ex.Message}",
            "SQL xətası",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

}