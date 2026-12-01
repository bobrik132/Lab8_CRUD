using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab8_CRUD
{
    public partial class Form1 : Form
    {
        private string connectionString =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;";

        private DataTable currentTable = new DataTable();
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            currentTable.Clear();
            using (var connection = new SqlConnection(connectionString))
            {
                var adapter = new SqlDataAdapter("SELECT * FROM Students ORDER BY Id", connection);
                adapter.Fill(currentTable);
            }
            dataGridViewStudents.DataSource = currentTable;
            labelStatus.Text = $"Студентов: {currentTable.Rows.Count}";
        }

        private void dataGridViewStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewStudents.SelectedRows.Count == 0) return;

            var row = ((DataRowView)dataGridViewStudents.SelectedRows[0].DataBoundItem).Row;
            selectedId = Convert.ToInt32(row["Id"]);
            textBoxName.Text = row["FullName"].ToString();
            textBoxGroup.Text = row["GroupName"].ToString();
            numericAge.Value = Convert.ToInt32(row["Age"]);
            numericGrade.Value = Convert.ToDecimal(row["AverageGrade"]);
        }

        private void ClearFields()
        {
            selectedId = -1;
            textBoxName.Text = "";
            textBoxGroup.Text = "";
            numericAge.Value = 18;
            numericGrade.Value = 4;
        }

        private void AddParameters(SqlCommand command)
        {
            command.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
            command.Parameters.AddWithValue("@age", (int)numericAge.Value);
            command.Parameters.AddWithValue("@grp", textBoxGroup.Text.Trim());
            command.Parameters.AddWithValue("@grade", (double)numericGrade.Value);
        }

        private bool ValidateFields()
        {
            if (textBoxName.Text.Trim().Length == 0)
            {
                MessageBox.Show("Введите ФИО студента.");
                return false;
            }
            return true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (var check = new SqlCommand(
                        "SELECT COUNT(*) FROM Students WHERE FullName = @name", connection))
                    {
                        check.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Студент с таким ФИО уже есть в базе.");
                            return;
                        }
                    }

                    using (var command = new SqlCommand(
                        "INSERT INTO Students (FullName, Age, GroupName, AverageGrade) " +
                        "VALUES (@name, @age, @grp, @grade)", connection))
                    {
                        AddParameters(command);
                        command.ExecuteNonQuery();
                    }
                }

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении:\n" + ex.Message);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId < 0)
            {
                MessageBox.Show("Сначала выберите студента в таблице.");
                return;
            }
            if (!ValidateFields()) return;

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "UPDATE Students SET FullName = @name, Age = @age, " +
                    "GroupName = @grp, AverageGrade = @grade WHERE Id = @id", connection))
                {
                    AddParameters(command);
                    command.Parameters.AddWithValue("@id", selectedId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении:\n" + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedId < 0)
            {
                MessageBox.Show("Сначала выберите студента в таблице.");
                return;
            }

            if (MessageBox.Show($"Удалить студента «{textBoxName.Text}»?", "Подтверждение",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(
                    "DELETE FROM Students WHERE Id = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", selectedId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении:\n" + ex.Message);
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadStudents();
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV файлы (*.csv)|*.csv";
                dialog.FileName = "students.csv";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder();
                sb.AppendLine("Id;FullName;Age;GroupName;AverageGrade");
                foreach (DataRow row in currentTable.Rows)
                    sb.AppendLine(string.Join(";",
                        row["Id"], row["FullName"], row["Age"],
                        row["GroupName"], row["AverageGrade"]));

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Файл сохранён:\n" + dialog.FileName);
            }
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }
    }
}
