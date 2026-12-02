//using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;

namespace studentForm
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            SetupSearchControls();
            dataGridView1.ReadOnly = false;
           
        }
      

        private void SetupSearchControls()
        {

            tableChoice.Items.Add("chairs");
            tableChoice.Items.Add("ed_case_info");
            tableChoice.Items.Add("faculty");
            tableChoice.Items.Add("dean");
            tableChoice.Items.Add("ed_case_comments");
            tableChoice.Items.Add("student");
            tableChoice.Items.Add("user");


            tableChoice.SelectedIndex = 0;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private readonly string connectionString =
    "Server=localhost;Database=campus report form;Uid=temi;Pwd=NewPassword123!;";

        private void searchDB_Click(object sender, EventArgs e)
        {
            
        }


        private void saveButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource == null)
            {
                MessageBox.Show("No records to update.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    MySqlDataAdapter adapter = new MySqlDataAdapter();

                    MySqlCommandBuilder builder =
                    new MySqlCommandBuilder(adapter);

                    adapter.SelectCommand = new MySqlCommand(
                    "SELECT * FROM `" + tableChoice.SelectedItem.ToString() + "`",
                    conn);

                    adapter.UpdateCommand = builder.GetUpdateCommand();

                    DataTable dt = (DataTable)dataGridView1.DataSource;

                    adapter.Update(dt);

                    MessageBox.Show("Record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Record was not updated.\n\n" + ex.Message,
                "Update Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
    }
}
