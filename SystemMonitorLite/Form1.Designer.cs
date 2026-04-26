namespace SystemMonitorLite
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
            components = new System.ComponentModel.Container();
            lblBaslik = new Label();
            pnlCpu = new Panel();
            prgCpu = new ProgressBar();
            lblCpuDeger = new Label();
            lblCpuBaslik = new Label();
            pnlRam = new Panel();
            prgRam = new ProgressBar();
            lblRamAltBilgi = new Label();
            lblRamDeger = new Label();
            lblRamBaslik = new Label();
            pnlDisk = new Panel();
            lblDiskAltBilgi = new Label();
            prgDisk = new ProgressBar();
            lblDiskDeger = new Label();
            lblDiskBaslik = new Label();
            pnlAg = new Panel();
            prgAg = new ProgressBar();
            lblAgDeger = new Label();
            lblAgBaslik = new Label();
            pnlUptime = new Panel();
            prgUptime = new ProgressBar();
            lblUptimeDeger = new Label();
            lblUptimeBaslik = new Label();
            btnYenile = new Button();
            chkOtomatikYenile = new CheckBox();
            lblDurum = new Label();
            lblSonGuncelleme = new Label();
            dgvSurecler = new DataGridView();
            timerYenile = new System.Windows.Forms.Timer(components);
            txtSurecAra = new TextBox();
            lblSurecAra = new Label();
            pnlCpu.SuspendLayout();
            pnlRam.SuspendLayout();
            pnlDisk.SuspendLayout();
            pnlAg.SuspendLayout();
            pnlUptime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSurecler).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(-8, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(240, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = " System Monitor Lite";
            // 
            // pnlCpu
            // 
            pnlCpu.BackColor = Color.FromArgb(39, 42, 45);
            pnlCpu.BorderStyle = BorderStyle.FixedSingle;
            pnlCpu.Controls.Add(prgCpu);
            pnlCpu.Controls.Add(lblCpuDeger);
            pnlCpu.Controls.Add(lblCpuBaslik);
            pnlCpu.Location = new Point(8, 48);
            pnlCpu.Name = "pnlCpu";
            pnlCpu.Size = new Size(220, 130);
            pnlCpu.TabIndex = 1;
            // 
            // prgCpu
            // 
            prgCpu.Location = new Point(8, 96);
            prgCpu.Name = "prgCpu";
            prgCpu.Size = new Size(88, 23);
            prgCpu.TabIndex = 2;
            // 
            // lblCpuDeger
            // 
            lblCpuDeger.AutoSize = true;
            lblCpuDeger.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblCpuDeger.Location = new Point(8, 56);
            lblCpuDeger.Name = "lblCpuDeger";
            lblCpuDeger.Size = new Size(32, 21);
            lblCpuDeger.TabIndex = 1;
            lblCpuDeger.Text = "0%";
            // 
            // lblCpuBaslik
            // 
            lblCpuBaslik.AutoSize = true;
            lblCpuBaslik.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCpuBaslik.ForeColor = Color.FromArgb(180, 185, 190);
            lblCpuBaslik.Location = new Point(8, 8);
            lblCpuBaslik.Name = "lblCpuBaslik";
            lblCpuBaslik.Size = new Size(33, 17);
            lblCpuBaslik.TabIndex = 0;
            lblCpuBaslik.Text = "CPU";
            // 
            // pnlRam
            // 
            pnlRam.BackColor = Color.FromArgb(39, 42, 45);
            pnlRam.BorderStyle = BorderStyle.FixedSingle;
            pnlRam.Controls.Add(prgRam);
            pnlRam.Controls.Add(lblRamAltBilgi);
            pnlRam.Controls.Add(lblRamDeger);
            pnlRam.Controls.Add(lblRamBaslik);
            pnlRam.Location = new Point(248, 48);
            pnlRam.Name = "pnlRam";
            pnlRam.Size = new Size(220, 130);
            pnlRam.TabIndex = 2;
            // 
            // prgRam
            // 
            prgRam.Location = new Point(8, 96);
            prgRam.Name = "prgRam";
            prgRam.Size = new Size(88, 23);
            prgRam.TabIndex = 3;
            // 
            // lblRamAltBilgi
            // 
            lblRamAltBilgi.AutoSize = true;
            lblRamAltBilgi.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblRamAltBilgi.ForeColor = Color.FromArgb(180, 185, 190);
            lblRamAltBilgi.Location = new Point(8, 64);
            lblRamAltBilgi.Name = "lblRamAltBilgi";
            lblRamAltBilgi.Size = new Size(66, 15);
            lblRamAltBilgi.TabIndex = 6;
            lblRamAltBilgi.Text = "0 GB / 0 GB";
            // 
            // lblRamDeger
            // 
            lblRamDeger.AutoSize = true;
            lblRamDeger.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRamDeger.Location = new Point(8, 32);
            lblRamDeger.Name = "lblRamDeger";
            lblRamDeger.Size = new Size(32, 21);
            lblRamDeger.TabIndex = 3;
            lblRamDeger.Text = "0%";
            // 
            // lblRamBaslik
            // 
            lblRamBaslik.AutoSize = true;
            lblRamBaslik.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRamBaslik.ForeColor = Color.FromArgb(180, 185, 190);
            lblRamBaslik.Location = new Point(8, 8);
            lblRamBaslik.Name = "lblRamBaslik";
            lblRamBaslik.Size = new Size(37, 17);
            lblRamBaslik.TabIndex = 2;
            lblRamBaslik.Text = "RAM";
            // 
            // pnlDisk
            // 
            pnlDisk.BackColor = Color.FromArgb(39, 42, 45);
            pnlDisk.BorderStyle = BorderStyle.FixedSingle;
            pnlDisk.Controls.Add(lblDiskAltBilgi);
            pnlDisk.Controls.Add(prgDisk);
            pnlDisk.Controls.Add(lblDiskDeger);
            pnlDisk.Controls.Add(lblDiskBaslik);
            pnlDisk.Location = new Point(488, 48);
            pnlDisk.Name = "pnlDisk";
            pnlDisk.Size = new Size(220, 130);
            pnlDisk.TabIndex = 2;
            // 
            // lblDiskAltBilgi
            // 
            lblDiskAltBilgi.AutoSize = true;
            lblDiskAltBilgi.ForeColor = Color.FromArgb(180, 185, 190);
            lblDiskAltBilgi.Location = new Point(8, 64);
            lblDiskAltBilgi.Name = "lblDiskAltBilgi";
            lblDiskAltBilgi.Size = new Size(66, 15);
            lblDiskAltBilgi.TabIndex = 7;
            lblDiskAltBilgi.Text = "0 GB / 0 GB";
            // 
            // prgDisk
            // 
            prgDisk.Location = new Point(8, 96);
            prgDisk.Name = "prgDisk";
            prgDisk.Size = new Size(88, 23);
            prgDisk.TabIndex = 4;
            // 
            // lblDiskDeger
            // 
            lblDiskDeger.AutoSize = true;
            lblDiskDeger.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDiskDeger.Location = new Point(8, 32);
            lblDiskDeger.Name = "lblDiskDeger";
            lblDiskDeger.Size = new Size(32, 21);
            lblDiskDeger.TabIndex = 5;
            lblDiskDeger.Text = "0%";
            // 
            // lblDiskBaslik
            // 
            lblDiskBaslik.AutoSize = true;
            lblDiskBaslik.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDiskBaslik.ForeColor = Color.FromArgb(180, 185, 190);
            lblDiskBaslik.Location = new Point(8, 8);
            lblDiskBaslik.Name = "lblDiskBaslik";
            lblDiskBaslik.Size = new Size(33, 17);
            lblDiskBaslik.TabIndex = 4;
            lblDiskBaslik.Text = "Disk";
            // 
            // pnlAg
            // 
            pnlAg.BackColor = Color.FromArgb(39, 42, 45);
            pnlAg.BorderStyle = BorderStyle.FixedSingle;
            pnlAg.Controls.Add(prgAg);
            pnlAg.Controls.Add(lblAgDeger);
            pnlAg.Controls.Add(lblAgBaslik);
            pnlAg.Location = new Point(728, 48);
            pnlAg.Name = "pnlAg";
            pnlAg.Size = new Size(220, 130);
            pnlAg.TabIndex = 2;
            // 
            // prgAg
            // 
            prgAg.Location = new Point(8, 96);
            prgAg.Name = "prgAg";
            prgAg.Size = new Size(88, 23);
            prgAg.TabIndex = 6;
            // 
            // lblAgDeger
            // 
            lblAgDeger.AutoSize = true;
            lblAgDeger.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAgDeger.Location = new Point(8, 56);
            lblAgDeger.Name = "lblAgDeger";
            lblAgDeger.Size = new Size(99, 21);
            lblAgDeger.TabIndex = 7;
            lblAgDeger.Text = "Bağlantı yok";
            // 
            // lblAgBaslik
            // 
            lblAgBaslik.AutoSize = true;
            lblAgBaslik.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAgBaslik.ForeColor = Color.FromArgb(180, 185, 190);
            lblAgBaslik.Location = new Point(8, 8);
            lblAgBaslik.Name = "lblAgBaslik";
            lblAgBaslik.Size = new Size(25, 17);
            lblAgBaslik.TabIndex = 6;
            lblAgBaslik.Text = "Ağ";
            // 
            // pnlUptime
            // 
            pnlUptime.BackColor = Color.FromArgb(39, 42, 45);
            pnlUptime.BorderStyle = BorderStyle.FixedSingle;
            pnlUptime.Controls.Add(prgUptime);
            pnlUptime.Controls.Add(lblUptimeDeger);
            pnlUptime.Controls.Add(lblUptimeBaslik);
            pnlUptime.Location = new Point(968, 48);
            pnlUptime.Name = "pnlUptime";
            pnlUptime.Size = new Size(220, 130);
            pnlUptime.TabIndex = 2;
            // 
            // prgUptime
            // 
            prgUptime.Location = new Point(8, 96);
            prgUptime.Name = "prgUptime";
            prgUptime.Size = new Size(88, 23);
            prgUptime.TabIndex = 8;
            // 
            // lblUptimeDeger
            // 
            lblUptimeDeger.AutoSize = true;
            lblUptimeDeger.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUptimeDeger.Location = new Point(8, 56);
            lblUptimeDeger.Name = "lblUptimeDeger";
            lblUptimeDeger.Size = new Size(72, 21);
            lblUptimeDeger.TabIndex = 9;
            lblUptimeDeger.Text = "00:00:00";
            // 
            // lblUptimeBaslik
            // 
            lblUptimeBaslik.AutoSize = true;
            lblUptimeBaslik.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUptimeBaslik.ForeColor = Color.FromArgb(180, 185, 190);
            lblUptimeBaslik.Location = new Point(8, 8);
            lblUptimeBaslik.Name = "lblUptimeBaslik";
            lblUptimeBaslik.Size = new Size(52, 17);
            lblUptimeBaslik.TabIndex = 8;
            lblUptimeBaslik.Text = "Uptime";
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.FromArgb(88, 101, 242);
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(8, 200);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(75, 23);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // chkOtomatikYenile
            // 
            chkOtomatikYenile.AutoSize = true;
            chkOtomatikYenile.Location = new Point(248, 200);
            chkOtomatikYenile.Name = "chkOtomatikYenile";
            chkOtomatikYenile.Size = new Size(110, 19);
            chkOtomatikYenile.TabIndex = 4;
            chkOtomatikYenile.Text = "Otomatik Yenile";
            chkOtomatikYenile.UseVisualStyleBackColor = true;
            chkOtomatikYenile.CheckedChanged += chkOtomatikYenile_CheckedChanged;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = SystemColors.ScrollBar;
            lblDurum.Location = new Point(488, 200);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(34, 15);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Hazır";
            // 
            // lblSonGuncelleme
            // 
            lblSonGuncelleme.AutoSize = true;
            lblSonGuncelleme.ForeColor = Color.FromArgb(160, 165, 170);
            lblSonGuncelleme.Location = new Point(728, 200);
            lblSonGuncelleme.Name = "lblSonGuncelleme";
            lblSonGuncelleme.Size = new Size(103, 15);
            lblSonGuncelleme.TabIndex = 6;
            lblSonGuncelleme.Text = "Son guncelleme: -";
            // 
            // dgvSurecler
            // 
            dgvSurecler.AllowUserToAddRows = false;
            dgvSurecler.AllowUserToDeleteRows = false;
            dgvSurecler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSurecler.BackgroundColor = Color.FromArgb(39, 42, 45);
            dgvSurecler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSurecler.EnableHeadersVisualStyles = false;
            dgvSurecler.GridColor = Color.FromArgb(70, 70, 70);
            dgvSurecler.Location = new Point(0, 288);
            dgvSurecler.MultiSelect = false;
            dgvSurecler.Name = "dgvSurecler";
            dgvSurecler.ReadOnly = true;
            dgvSurecler.RowHeadersVisible = false;
            dgvSurecler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSurecler.Size = new Size(1232, 456);
            dgvSurecler.TabIndex = 7;
            dgvSurecler.ColumnHeaderMouseClick += dgvSurecler_ColumnHeaderMouseClick;
            // 
            // timerYenile
            // 
            timerYenile.Interval = 2000;
            timerYenile.Tick += timerYenile_Tick;
            // 
            // txtSurecAra
            // 
            txtSurecAra.BackColor = Color.FromArgb(47, 49, 54);
            txtSurecAra.BorderStyle = BorderStyle.FixedSingle;
            txtSurecAra.Location = new Point(64, 248);
            txtSurecAra.Name = "txtSurecAra";
            txtSurecAra.Size = new Size(100, 23);
            txtSurecAra.TabIndex = 8;
            txtSurecAra.TextChanged += txtSurecAra_TextChanged;
            // 
            // lblSurecAra
            // 
            lblSurecAra.AutoSize = true;
            lblSurecAra.Location = new Point(0, 251);
            lblSurecAra.Name = "lblSurecAra";
            lblSurecAra.Size = new Size(60, 15);
            lblSurecAra.TabIndex = 9;
            lblSurecAra.Text = "Süreç Ara:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 26, 27);
            ClientSize = new Size(1234, 741);
            Controls.Add(lblSurecAra);
            Controls.Add(txtSurecAra);
            Controls.Add(dgvSurecler);
            Controls.Add(lblSonGuncelleme);
            Controls.Add(lblDurum);
            Controls.Add(chkOtomatikYenile);
            Controls.Add(btnYenile);
            Controls.Add(pnlRam);
            Controls.Add(pnlDisk);
            Controls.Add(pnlAg);
            Controls.Add(pnlUptime);
            Controls.Add(pnlCpu);
            Controls.Add(lblBaslik);
            ForeColor = SystemColors.ButtonFace;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "System Monitor Lite";
            Load += Form1_Load;
            Shown += Form1_Shown;
            pnlCpu.ResumeLayout(false);
            pnlCpu.PerformLayout();
            pnlRam.ResumeLayout(false);
            pnlRam.PerformLayout();
            pnlDisk.ResumeLayout(false);
            pnlDisk.PerformLayout();
            pnlAg.ResumeLayout(false);
            pnlAg.PerformLayout();
            pnlUptime.ResumeLayout(false);
            pnlUptime.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSurecler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Panel pnlCpu;
        private Panel pnlRam;
        private Panel pnlDisk;
        private Panel pnlAg;
        private Panel pnlUptime;
        private ProgressBar prgCpu;
        private Label lblCpuDeger;
        private Label lblCpuBaslik;
        private ProgressBar prgRam;
        private Label lblRamDeger;
        private Label lblRamBaslik;
        private ProgressBar prgDisk;
        private Label lblDiskDeger;
        private Label lblDiskBaslik;
        private ProgressBar prgAg;
        private Label lblAgDeger;
        private Label lblAgBaslik;
        private ProgressBar prgUptime;
        private Label lblUptimeDeger;
        private Label lblUptimeBaslik;
        private Button btnYenile;
        private CheckBox chkOtomatikYenile;
        private Label lblDurum;
        private Label lblSonGuncelleme;
        private DataGridView dgvSurecler;
        private System.Windows.Forms.Timer timerYenile;
        private TextBox txtSurecAra;
        private Label lblSurecAra;
        private Label lblRamAltBilgi;
        private Label lblDiskAltBilgi;
    }
}
