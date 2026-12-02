using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace studentForm
{
    public partial class Form4 : Form
    {
        private readonly string connectionString =
            "Server=localhost;Database=campus report form;Uid=temi;Pwd=NewPassword123!;";

        public Form4()
        {
            InitializeComponent();

            SetupSearchControls();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        private void SetupSearchControls()
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Student ID");
            comboBox1.Items.Add("Student Name");
            comboBox1.Items.Add("Faculty Name");
            comboBox1.Items.Add("Department Name");
            comboBox1.Items.Add("Term ID");

            comboBox1.SelectedIndex = 0;

            searchTxt.Clear();
        }



        private void searchButton_Click(object sender, EventArgs e)
        {
            SearchRecords();
        }

        private void SearchRecords()
        {
            string searchValue = searchTxt.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a search value.");
                return;
            }

            switch (comboBox1.SelectedItem.ToString())
            {
                case "Student ID":
                    searchbyStudentID(searchValue);
                    break;

                case "Student Name":
                    searchbyStudentName(searchValue);
                    break;

                case "Faculty Name":
                    searchbyFacultyName(searchValue);
                    break;

                case "Department Name":
                    searchbyDeptName(searchValue);
                    break;

                case "Term ID":
                    searchbyTermtID(searchValue);
                    break;

                default:
                    MessageBox.Show("Invalid search criteria.");
                    break;
            }
        }

        private void searchbyStudentID(string value)
        {
            ExecuteSearch(
                "SELECT * FROM Student WHERE student_id LIKE @value",
                value);
        }

        private void searchbyStudentName(string value)
        {
            ExecuteSearch(
                "SELECT * FROM Student WHERE student_name LIKE @value",
                value);
        }

        private void searchbyFacultyName(string value)
        {
            ExecuteSearch(
                "SELECT * FROM Faculty WHERE faculty_name LIKE @value",
                value);
        }

        private void searchbyDeptName(string value)
        {
            ExecuteSearch(
                "SELECT * FROM Faculty WHERE department_name LIKE @value",
                value);
        }

        private void searchbyTermtID(string value)
        {
            ExecuteSearch(
                "SELECT * FROM ed_case_info WHERE term LIKE @value",
                value);
        }

        private void ExecuteSearch(string query, string value)
        {
            try
            {
                using (MySqlConnection conn =
                       new MySqlConnection(connectionString))
                {
                    using (MySqlCommand cmd =
                           new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@value",
                            "%" + value + "%");

                        DataTable dt = new DataTable();

                        MySqlDataAdapter adapter =
                            new MySqlDataAdapter(cmd);

                        adapter.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No records found.");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Form5 updateForm = new Form5();

            updateForm.ShowDialog();
        }


        private void comboBox1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
            "Are you sure you want to delete this record?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string studentID = dataGridView1.SelectedRows[0]
                .Cells["student_id"].Value.ToString();

                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();

                        string query = "DELETE FROM Student WHERE student_id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", studentID);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Record deleted successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                                SearchRecords();
                            }
                            else
                            {
                                MessageBox.Show("Record was not deleted.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete failed:\n" + ex.Message);
                }
            }
        }





















    }
}