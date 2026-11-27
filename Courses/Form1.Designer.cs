namespace Courses
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtTitle = new TextBox();
            txtCredits = new TextBox();
            btnCourseAdd = new Button();
            btnCourseUpdate = new Button();
            bnCourseDelete = new Button();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            lblCourseCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(155, 12);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(533, 23);
            txtTitle.TabIndex = 0;
            // 
            // txtCredits
            // 
            txtCredits.Location = new Point(155, 50);
            txtCredits.Name = "txtCredits";
            txtCredits.Size = new Size(533, 23);
            txtCredits.TabIndex = 1;
            // 
            // btnCourseAdd
            // 
            btnCourseAdd.Location = new Point(12, 137);
            btnCourseAdd.Name = "btnCourseAdd";
            btnCourseAdd.Size = new Size(75, 23);
            btnCourseAdd.TabIndex = 2;
            btnCourseAdd.Text = "Elave et";
            btnCourseAdd.UseVisualStyleBackColor = true;
            // 
            // btnCourseUpdate
            // 
            btnCourseUpdate.Location = new Point(12, 166);
            btnCourseUpdate.Name = "btnCourseUpdate";
            btnCourseUpdate.Size = new Size(75, 23);
            btnCourseUpdate.TabIndex = 3;
            btnCourseUpdate.Text = "Duzelis et";
            btnCourseUpdate.UseVisualStyleBackColor = true;
            // 
            // bnCourseDelete
            // 
            bnCourseDelete.Location = new Point(12, 198);
            bnCourseDelete.Name = "bnCourseDelete";
            bnCourseDelete.Size = new Size(75, 23);
            bnCourseDelete.TabIndex = 4;
            bnCourseDelete.Text = "Sil";
            bnCourseDelete.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 6;
            label1.Text = "Fennin adi:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 273);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(757, 150);
            dataGridView1.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 53);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 8;
            label2.Text = "Kredit faizi(1-10)";
            // 
            // lblCourseCount
            // 
            lblCourseCount.AutoSize = true;
            lblCourseCount.Location = new Point(355, 137);
            lblCourseCount.Name = "lblCourseCount";
            lblCourseCount.Size = new Size(91, 15);
            lblCourseCount.TabIndex = 9;
            lblCourseCount.Text = "Cemi Fenn Sayi:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCourseCount);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(bnCourseDelete);
            Controls.Add(btnCourseUpdate);
            Controls.Add(btnCourseAdd);
            Controls.Add(txtCredits);
            Controls.Add(txtTitle);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtCredits;
        private Button btnCourseAdd;
        private Button btnCourseUpdate;
        private Button bnCourseDelete;
        private Label label1;
        private DataGridView dataGridView1;
        private Label label2;
        private Label lblCourseCount;
    }
}
