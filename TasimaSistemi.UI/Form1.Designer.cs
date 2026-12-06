namespace TasimaSistemi.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpArac = new GroupBox();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblGuzergah = new Label();
            txtGuzergah = new TextBox();
            lblKapasite = new Label();
            numKapasite = new NumericUpDown();
            btnOlustur = new Button();
            grpIslem = new GroupBox();
            lblYolcu = new Label();
            numYolcu = new NumericUpDown();
            btnYolcuAl = new Button();
            btnUcret = new Button();
            lblDurum = new Label();
            lstLog = new ListBox();
            grpArac.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numKapasite).BeginInit();
            grpIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numYolcu).BeginInit();
            SuspendLayout();
           
            grpArac.Controls.Add(lblTur);
            grpArac.Controls.Add(cmbTur);
            grpArac.Controls.Add(lblGuzergah);
            grpArac.Controls.Add(txtGuzergah);
            grpArac.Controls.Add(lblKapasite);
            grpArac.Controls.Add(numKapasite);
            grpArac.Controls.Add(btnOlustur);
            grpArac.Location = new Point(12, 15);
            grpArac.Margin = new Padding(3, 4, 3, 4);
            grpArac.Name = "grpArac";
            grpArac.Padding = new Padding(3, 4, 3, 4);
            grpArac.Size = new Size(520, 175);
            grpArac.TabIndex = 0;
            grpArac.TabStop = false;
            grpArac.Text = "1) Araç Bilgileri";
          
            lblTur.AutoSize = true;
            lblTur.Location = new Point(20, 41);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(75, 20);
            lblTur.TabIndex = 0;
            lblTur.Text = "Araç Türü:";
            
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(130, 38);
            cmbTur.Margin = new Padding(3, 4, 3, 4);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(160, 28);
            cmbTur.TabIndex = 0;
            
            lblGuzergah.AutoSize = true;
            lblGuzergah.Location = new Point(20, 85);
            lblGuzergah.Name = "lblGuzergah";
            lblGuzergah.Size = new Size(99, 20);
            lblGuzergah.TabIndex = 1;
            lblGuzergah.Text = "Güzergah No:";
             
            txtGuzergah.Location = new Point(130, 81);
            txtGuzergah.Margin = new Padding(3, 4, 3, 4);
            txtGuzergah.Name = "txtGuzergah";
            txtGuzergah.Size = new Size(160, 27);
            txtGuzergah.TabIndex = 1;
          
            lblKapasite.AutoSize = true;
            lblKapasite.Location = new Point(20, 129);
            lblKapasite.Name = "lblKapasite";
            lblKapasite.Size = new Size(69, 20);
            lblKapasite.TabIndex = 2;
            lblKapasite.Text = "Kapasite:";
            
            numKapasite.Location = new Point(130, 125);
            numKapasite.Margin = new Padding(3, 4, 3, 4);
            numKapasite.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numKapasite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numKapasite.Name = "numKapasite";
            numKapasite.Size = new Size(160, 27);
            numKapasite.TabIndex = 2;
            numKapasite.Value = new decimal(new int[] { 50, 0, 0, 0 });
            
            btnOlustur.Location = new Point(320, 75);
            btnOlustur.Margin = new Padding(3, 4, 3, 4);
            btnOlustur.Name = "btnOlustur";
            btnOlustur.Size = new Size(180, 56);
            btnOlustur.TabIndex = 3;
            btnOlustur.Text = "Aracı Oluştur";
            btnOlustur.UseVisualStyleBackColor = true;
            btnOlustur.Click += btnOlustur_Click;
           
            grpIslem.Controls.Add(lblYolcu);
            grpIslem.Controls.Add(numYolcu);
            grpIslem.Controls.Add(btnYolcuAl);
            grpIslem.Controls.Add(btnUcret);
            grpIslem.Enabled = false;
            grpIslem.Location = new Point(12, 200);
            grpIslem.Margin = new Padding(3, 4, 3, 4);
            grpIslem.Name = "grpIslem";
            grpIslem.Padding = new Padding(3, 4, 3, 4);
            grpIslem.Size = new Size(520, 100);
            grpIslem.TabIndex = 1;
            grpIslem.TabStop = false;
            grpIslem.Text = "2) İşlemler ";
            
            lblYolcu.AutoSize = true;
            lblYolcu.Location = new Point(20, 45);
            lblYolcu.Name = "lblYolcu";
            lblYolcu.Size = new Size(88, 20);
            lblYolcu.TabIndex = 0;
            lblYolcu.Text = "Yolcu Sayısı:";
            
            numYolcu.Location = new Point(110, 41);
            numYolcu.Margin = new Padding(3, 4, 3, 4);
            numYolcu.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numYolcu.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numYolcu.Name = "numYolcu";
            numYolcu.Size = new Size(70, 27);
            numYolcu.TabIndex = 0;
            numYolcu.Value = new decimal(new int[] { 1, 0, 0, 0 });
             
            btnYolcuAl.Location = new Point(200, 35);
            btnYolcuAl.Margin = new Padding(3, 4, 3, 4);
            btnYolcuAl.Name = "btnYolcuAl";
            btnYolcuAl.Size = new Size(140, 42);
            btnYolcuAl.TabIndex = 1;
            btnYolcuAl.Text = "Yolcu Al";
            btnYolcuAl.UseVisualStyleBackColor = true;
            btnYolcuAl.Click += btnYolcuAl_Click;
           
            btnUcret.Location = new Point(360, 35);
            btnUcret.Margin = new Padding(3, 4, 3, 4);
            btnUcret.Name = "btnUcret";
            btnUcret.Size = new Size(140, 42);
            btnUcret.TabIndex = 2;
            btnUcret.Text = "Ucret Tahsil Et";
            btnUcret.UseVisualStyleBackColor = true;
            btnUcret.Click += btnUcret_Click;
             
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.Location = new Point(14, 319);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(220, 23);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "Henüz araç oluşturulmadı.";
            
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new Point(12, 356);
            lstLog.Margin = new Padding(3, 4, 3, 4);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(520, 224);
            lstLog.TabIndex = 2;
             
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 600);
            Controls.Add(grpArac);
            Controls.Add(grpIslem);
            Controls.Add(lblDurum);
            Controls.Add(lstLog);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Toplu Taşıma Sistemi - Interface";
            grpArac.ResumeLayout(false);
            grpArac.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numKapasite).EndInit();
            grpIslem.ResumeLayout(false);
            grpIslem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numYolcu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpArac;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblGuzergah;
        private System.Windows.Forms.TextBox txtGuzergah;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.NumericUpDown numKapasite;
        private System.Windows.Forms.Button btnOlustur;
        private System.Windows.Forms.GroupBox grpIslem;
        private System.Windows.Forms.Label lblYolcu;
        private System.Windows.Forms.NumericUpDown numYolcu;
        private System.Windows.Forms.Button btnYolcuAl;
        private System.Windows.Forms.Button btnUcret;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ListBox lstLog;
    }
}