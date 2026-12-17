namespace ResponsiJunpro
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
            lblJudul = new Label();
            lblNama = new Label();
            txtNama = new TextBox();
            lblProyek = new Label();
            cmbProyek = new ComboBox();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            lblFitur = new Label();
            lblBug = new Label();
            numFitur = new NumericUpDown();
            numBug = new NumericUpDown();
            btnInsert = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            lblJudul2 = new Label();
            dgvDeveloper = new DataGridView();
            JdlApp = new Label();
            subJudul = new Label();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)numFitur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBug).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.Location = new Point(21, 97);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(171, 25);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "DATA DEVELOPER\r\n";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNama.Location = new Point(38, 140);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(95, 15);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama Developer";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(162, 137);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(205, 23);
            txtNama.TabIndex = 2;
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(38, 169);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(69, 15);
            lblProyek.TabIndex = 3;
            lblProyek.Text = "Pilih Proyek";
            // 
            // cmbProyek
            // 
            cmbProyek.FormattingEnabled = true;
            cmbProyek.Location = new Point(162, 166);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(205, 23);
            cmbProyek.TabIndex = 4;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(162, 192);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(205, 23);
            cmbStatus.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(38, 195);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status Kontrak";
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(38, 277);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(69, 15);
            lblFitur.TabIndex = 7;
            lblFitur.Text = "Fitur Selesai";
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Location = new Point(38, 301);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(69, 15);
            lblBug.TabIndex = 8;
            lblBug.Text = "Jumlah Bug";
            // 
            // numFitur
            // 
            numFitur.Location = new Point(162, 270);
            numFitur.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numFitur.Name = "numFitur";
            numFitur.Size = new Size(30, 23);
            numFitur.TabIndex = 9;
            // 
            // numBug
            // 
            numBug.Location = new Point(162, 299);
            numBug.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numBug.Name = "numBug";
            numBug.Size = new Size(30, 23);
            numBug.TabIndex = 10;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(38, 338);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(95, 29);
            btnInsert.TabIndex = 11;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(139, 338);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(95, 29);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(343, 338);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 29);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblJudul2
            // 
            lblJudul2.AutoSize = true;
            lblJudul2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul2.Location = new Point(21, 234);
            lblJudul2.Name = "lblJudul2";
            lblJudul2.Size = new Size(141, 25);
            lblJudul2.TabIndex = 14;
            lblJudul2.Text = "DATA KINERJA";
            // 
            // dgvDeveloper
            // 
            dgvDeveloper.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeveloper.Location = new Point(38, 373);
            dgvDeveloper.Name = "dgvDeveloper";
            dgvDeveloper.Size = new Size(704, 136);
            dgvDeveloper.TabIndex = 15;
            // 
            // JdlApp
            // 
            JdlApp.AutoSize = true;
            JdlApp.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            JdlApp.Location = new Point(343, 23);
            JdlApp.Name = "JdlApp";
            JdlApp.Size = new Size(121, 30);
            JdlApp.TabIndex = 16;
            JdlApp.Text = "DEVTRACK";
            // 
            // subJudul
            // 
            subJudul.AutoSize = true;
            subJudul.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            subJudul.Location = new Point(259, 53);
            subJudul.Name = "subJudul";
            subJudul.Size = new Size(295, 21);
            subJudul.TabIndex = 17;
            subJudul.Text = "Developer Team Performance Tracker";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(242, 338);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 29);
            btnClear.TabIndex = 18;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 521);
            Controls.Add(btnClear);
            Controls.Add(subJudul);
            Controls.Add(JdlApp);
            Controls.Add(dgvDeveloper);
            Controls.Add(lblJudul2);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnInsert);
            Controls.Add(numBug);
            Controls.Add(numFitur);
            Controls.Add(lblBug);
            Controls.Add(lblFitur);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(cmbProyek);
            Controls.Add(lblProyek);
            Controls.Add(txtNama);
            Controls.Add(lblNama);
            Controls.Add(lblJudul);
            Name = "Form1";
            Text = "Manajemen Developer - NIM Nama";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numFitur).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBug).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblProyek;
        private ComboBox cmbProyek;
        private ComboBox cmbStatus;
        private Label lblStatus;
        private Label lblFitur;
        private Label lblBug;
        private NumericUpDown numFitur;
        private NumericUpDown numBug;
        private Button btnInsert;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblJudul2;
        private DataGridView dgvDeveloper;
        private Label JdlApp;
        private Label subJudul;
        private Button btnClear;
    }
}
