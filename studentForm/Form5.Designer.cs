namespace studentForm
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.recordId = new TextBox();
            dataGridView1 = new DataGridView();
            this.searchDB = new Button();
            saveButton = new Button();
            tableChoice = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // recordId
            // 
            this.recordId.Location = new Point(55, 66);
            this.recordId.Name = "recordId";
            this.recordId.Size = new Size(121, 23);
            this.recordId.TabIndex = 2;
            this.recordId.Text = "Enter ID";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(59, 130);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(645, 241);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // searchDB
            // 
            this.searchDB.Location = new Point(239, 65);
            this.searchDB.Name = "searchDB";
            this.searchDB.Size = new Size(75, 23);
            this.searchDB.TabIndex = 4;
            this.searchDB.Text = "Search";
            this.searchDB.UseVisualStyleBackColor = true;
            //this.searchDB.Click += searchDB_Click;

            // 
            // saveButton
            // 
            saveButton.Location = new Point(614, 398);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(75, 23);
            saveButton.TabIndex = 5;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            // 
            // tableChoice
            // 
            tableChoice.FormattingEnabled = true;
            tableChoice.Location = new Point(55, 27);
            tableChoice.Name = "tableChoice";
            tableChoice.Size = new Size(121, 23);
            tableChoice.TabIndex = 6;
            tableChoice.Text = "Choose Table";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableChoice);
            Controls.Add(saveButton);
            Controls.Add(this.searchDB);
            Controls.Add(dataGridView1);
            Controls.Add(this.recordId);
            Name = "Form5";
            Text = "Form5";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        
        private TextBox recordId;
        private DataGridView dataGridView1;
        private Button searchDB;
        private Button saveButton;
        private ComboBox tableChoice;
    }
}