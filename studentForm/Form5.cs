using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace studentForm
{
    public partial class Form5 : Form
    {
        private readonly string connectionString =
        "Server=localhost;Database=campus report form;Uid=temi;Pwd=NewPassword123!;";

        private DataTable dt;
        private string currentTable = "";

        public Form5()
        {
            InitializeComponent();
            SetupSearchControls();

            searchDB.Click += searchDB_Click;
            saveButton.Click += saveButton_Click;
            deleteButton.Click += deleteButton_Click;

            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        }

        // SETUP TABLE CHOICES
        private void SetupSearchControls()
        {
            tableChoice.Items.Clear();

            tableChoice.Items.Add("chairs");
            tableChoice.Items.Add("ed_case_info");
            tableChoice.Items.Add("faculty");
            tableChoice.Items.Add("dean");
            tableChoice.Items.Add("ed_case_comments");
            tableChoice.Items.Add("student");
            tableChoice.Items.Add("user");

            tableChoice.SelectedIndex = 0;
        }

        private void dataGridView1_CellContentClick(
        object sender, DataGridViewCellEventArgs e)
        {
        }

        // SEARCH DATABASE
        private void searchDB_Click(object sender, EventArgs e)
        {

            if (tableChoice.SelectedItem == null)
            {
                MessageBox.Show("Please select a table.");
                return;
            }

            if (dt != null && dt.GetChanges() != null)
            {
                DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Continue without saving?",
                "Unsaved Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes)
                    return;
            }

            string table = tableChoice.SelectedItem.ToString();

            try
            {
                using (MySqlConnection conn =
                new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT * FROM `" + table + "`";

                    using (MySqlDataAdapter adapter =
                    new MySqlDataAdapter(sql, conn))
                    {
                        DataTable newTable = new DataTable();

                        adapter.Fill(newTable);

                        dt = newTable;
                        currentTable = table;

                        dataGridView1.DataSource = dt;
                    }
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                    "No records found in this table.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                    "Records loaded successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Error loading records:\n" + ex.Message,
                "Search Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        // SAVE / UPDATE RECORDS
        private void saveButton_Click(object sender, EventArgs e)
        {
            if (dt == null || currentTable == "")
            {
                MessageBox.Show(
                "No records found to save.",
                "Not Found",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dataGridView1.EndEdit();

                DataTable changes = dt.GetChanges();

                if (changes == null)
                {
                    MessageBox.Show(
                    "No changes found to save.",
                    "No Changes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                    return;
                }

                using (MySqlConnection conn =
                new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string sql =
                    "SELECT * FROM `" + currentTable + "`";

                    using (MySqlDataAdapter adapter =
                    new MySqlDataAdapter(sql, conn))
                    {
                        using (MySqlCommandBuilder builder =
                        new MySqlCommandBuilder(adapter))
                        {
                            adapter.Update(dt);
                        }
                    }
                }

                dt.AcceptChanges();

                MessageBox.Show(
                "Records saved successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Record was not saved.\n\n" + ex.Message,
                "Save Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        // DELETE SELECTED RECORD
        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (dt == null || currentTable == "")
            {
                MessageBox.Show(
                "No records found to delete.",
                "Not Found",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.CurrentRow == null ||
            dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            dataGridView1.EndEdit();

            DataRowView selectedRow =
            dataGridView1.CurrentRow.DataBoundItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Please select a valid record.");
                return;
            }

            DataRow row = selectedRow.Row;

            DialogResult answer = MessageBox.Show(
            "Are you sure you want to delete this record?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn =
                new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string primaryKey = "";

                    // FIND PRIMARY KEY
                    string schemaQuery =
                    @"SELECT COLUMN_NAME
                    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
                    WHERE TABLE_SCHEMA = DATABASE()
                    AND TABLE_NAME = @table
                    AND CONSTRAINT_NAME = 'PRIMARY'
                    ORDER BY ORDINAL_POSITION";

                    using (MySqlCommand schemaCmd =
                    new MySqlCommand(schemaQuery, conn))
                    {
                        schemaCmd.Parameters.AddWithValue(
                        "@table", currentTable);

                        using (MySqlDataReader reader =
                        schemaCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                primaryKey = reader.GetString(0);
                            }
                        }
                    }

                    if (primaryKey == "")
                    {
                        MessageBox.Show(
                        "This table has no primary key. " +
                        "The record cannot be safely deleted.");
                        return;
                    }

                    if (!dt.Columns.Contains(primaryKey))
                    {
                        MessageBox.Show(
                        "Primary key column was not found.");
                        return;
                    }

                    object keyValue = row[primaryKey];

                    if (keyValue == DBNull.Value)
                    {
                        MessageBox.Show("Invalid primary key value.");
                        return;
                    }

                    string deleteQuery =
                    "DELETE FROM `" + currentTable +
                    "` WHERE `" + primaryKey + "` = @id";

                    using (MySqlCommand cmd =
                    new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", keyValue);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            dt.Rows.Remove(row);

                            MessageBox.Show(
                            "Record deleted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(
                            "Record was not found or was already deleted.",
                            "Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Delete failed:\n" + ex.Message,
                "Delete Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
    }
}