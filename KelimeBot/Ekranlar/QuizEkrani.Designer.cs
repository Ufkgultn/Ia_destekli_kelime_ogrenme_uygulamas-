namespace KelimeBot.Ekranlar
{
    partial class QuizEkrani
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

        #region Designer generated code

        private void InitializeComponent()
        {
            this.tablo = new System.Windows.Forms.TableLayoutPanel();
            this.ilerleme = new DevExpress.XtraEditors.ProgressBarControl();
            this.lblTur = new DevExpress.XtraEditors.LabelControl();
            this.lblSoru = new DevExpress.XtraEditors.LabelControl();
            this.pnlCevap = new DevExpress.XtraEditors.PanelControl();
            this.pnlSiklar = new System.Windows.Forms.TableLayoutPanel();
            this.btnSik1 = new DevExpress.XtraEditors.SimpleButton();
            this.btnSik2 = new DevExpress.XtraEditors.SimpleButton();
            this.btnSik3 = new DevExpress.XtraEditors.SimpleButton();
            this.btnSik4 = new DevExpress.XtraEditors.SimpleButton();
            this.pnlYazma = new System.Windows.Forms.TableLayoutPanel();
            this.txtCevap = new DevExpress.XtraEditors.TextEdit();
            this.btnKontrol = new DevExpress.XtraEditors.SimpleButton();
            this.lblGeriBildirim = new DevExpress.XtraEditors.LabelControl();
            this.btnDevam = new DevExpress.XtraEditors.SimpleButton();
            this.tablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ilerleme.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCevap)).BeginInit();
            this.pnlCevap.SuspendLayout();
            this.pnlSiklar.SuspendLayout();
            this.pnlYazma.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCevap.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // tablo
            // 
            this.tablo.Controls.Add(this.ilerleme, 1, 0);
            this.tablo.Controls.Add(this.lblTur, 1, 1);
            this.tablo.Controls.Add(this.lblSoru, 1, 2);
            this.tablo.Controls.Add(this.pnlCevap, 1, 3);
            this.tablo.Controls.Add(this.lblGeriBildirim, 1, 4);
            this.tablo.Controls.Add(this.btnDevam, 1, 5);
            this.tablo.Location = new System.Drawing.Point(0, 0);
            this.tablo.Size = new System.Drawing.Size(800, 600);
            this.tablo.TabIndex = 0;
            this.tablo.Name = "tablo";
            this.tablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablo.ColumnCount = 3;
            this.tablo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tablo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76F));
            this.tablo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tablo.RowCount = 7;
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tablo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            // 
            // ilerleme
            // 
            this.ilerleme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ilerleme.TabIndex = 1;
            this.ilerleme.Name = "ilerleme";
            this.ilerleme.Margin = new System.Windows.Forms.Padding(3, 24, 3, 12);
            this.ilerleme.Properties.Minimum = 0;
            // 
            // lblTur
            // 
            this.lblTur.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTur.TabIndex = 2;
            this.lblTur.Name = "lblTur";
            this.lblTur.Text = "Quiz";
            this.lblTur.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTur.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTur.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblTur.Appearance.Options.UseTextOptions = true;
            this.lblTur.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTur.Appearance.Options.UseFont = true;
            // 
            // lblSoru
            // 
            this.lblSoru.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSoru.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoru.TabIndex = 3;
            this.lblSoru.Name = "lblSoru";
            this.lblSoru.Text = "Soru";
            this.lblSoru.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblSoru.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblSoru.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblSoru.Appearance.Options.UseTextOptions = true;
            this.lblSoru.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblSoru.Appearance.Options.UseFont = true;
            // 
            // pnlCevap
            // 
            this.pnlCevap.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlCevap.Controls.Add(this.pnlSiklar);
            this.pnlCevap.Controls.Add(this.pnlYazma);
            this.pnlCevap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCevap.TabIndex = 4;
            this.pnlCevap.Name = "pnlCevap";
            // 
            // pnlSiklar
            // 
            this.pnlSiklar.Controls.Add(this.btnSik1, 0, 0);
            this.pnlSiklar.Controls.Add(this.btnSik2, 1, 0);
            this.pnlSiklar.Controls.Add(this.btnSik3, 0, 1);
            this.pnlSiklar.Controls.Add(this.btnSik4, 1, 1);
            this.pnlSiklar.Location = new System.Drawing.Point(0, 0);
            this.pnlSiklar.Size = new System.Drawing.Size(600, 144);
            this.pnlSiklar.TabIndex = 5;
            this.pnlSiklar.Name = "pnlSiklar";
            this.pnlSiklar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSiklar.ColumnCount = 2;
            this.pnlSiklar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlSiklar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlSiklar.RowCount = 2;
            this.pnlSiklar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlSiklar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            // 
            // btnSik1
            // 
            this.btnSik1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSik1.TabIndex = 6;
            this.btnSik1.Name = "btnSik1";
            this.btnSik1.Margin = new System.Windows.Forms.Padding(6);
            this.btnSik1.Click += new System.EventHandler(this.Sik_Click);
            this.btnSik1.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSik1.Appearance.Options.UseFont = true;
            // 
            // btnSik2
            // 
            this.btnSik2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSik2.TabIndex = 7;
            this.btnSik2.Name = "btnSik2";
            this.btnSik2.Margin = new System.Windows.Forms.Padding(6);
            this.btnSik2.Click += new System.EventHandler(this.Sik_Click);
            this.btnSik2.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSik2.Appearance.Options.UseFont = true;
            // 
            // btnSik3
            // 
            this.btnSik3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSik3.TabIndex = 8;
            this.btnSik3.Name = "btnSik3";
            this.btnSik3.Margin = new System.Windows.Forms.Padding(6);
            this.btnSik3.Click += new System.EventHandler(this.Sik_Click);
            this.btnSik3.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSik3.Appearance.Options.UseFont = true;
            // 
            // btnSik4
            // 
            this.btnSik4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSik4.TabIndex = 9;
            this.btnSik4.Name = "btnSik4";
            this.btnSik4.Margin = new System.Windows.Forms.Padding(6);
            this.btnSik4.Click += new System.EventHandler(this.Sik_Click);
            this.btnSik4.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSik4.Appearance.Options.UseFont = true;
            // 
            // pnlYazma
            // 
            this.pnlYazma.Controls.Add(this.txtCevap, 0, 0);
            this.pnlYazma.Controls.Add(this.btnKontrol, 1, 0);
            this.pnlYazma.Location = new System.Drawing.Point(0, 0);
            this.pnlYazma.Size = new System.Drawing.Size(600, 144);
            this.pnlYazma.TabIndex = 10;
            this.pnlYazma.Name = "pnlYazma";
            this.pnlYazma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYazma.ColumnCount = 2;
            this.pnlYazma.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlYazma.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.pnlYazma.RowCount = 2;
            this.pnlYazma.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.pnlYazma.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // txtCevap
            // 
            this.txtCevap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCevap.TabIndex = 11;
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Margin = new System.Windows.Forms.Padding(6);
            this.txtCevap.Properties.AutoHeight = false;
            this.txtCevap.Properties.NullValuePrompt = "Cevabını yaz…";
            this.txtCevap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtCevap.Properties.Appearance.Options.UseFont = true;
            this.txtCevap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCevap_KeyDown);
            // 
            // btnKontrol
            // 
            this.btnKontrol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnKontrol.TabIndex = 12;
            this.btnKontrol.Name = "btnKontrol";
            this.btnKontrol.Margin = new System.Windows.Forms.Padding(6);
            this.btnKontrol.Text = "Kontrol et";
            this.btnKontrol.Click += new System.EventHandler(this.btnKontrol_Click);
            // 
            // lblGeriBildirim
            // 
            this.lblGeriBildirim.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblGeriBildirim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGeriBildirim.TabIndex = 13;
            this.lblGeriBildirim.Name = "lblGeriBildirim";
            this.lblGeriBildirim.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblGeriBildirim.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblGeriBildirim.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblGeriBildirim.Appearance.Options.UseTextOptions = true;
            this.lblGeriBildirim.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblGeriBildirim.Appearance.Options.UseFont = true;
            // 
            // btnDevam
            // 
            this.btnDevam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDevam.TabIndex = 14;
            this.btnDevam.Name = "btnDevam";
            this.btnDevam.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDevam.Dock = System.Windows.Forms.DockStyle.None;
            this.btnDevam.Size = new System.Drawing.Size(200, 44);
            this.btnDevam.Text = "Başla";
            this.btnDevam.Click += new System.EventHandler(this.btnDevam_Click);
            // 
            // QuizEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.tablo);
            this.Name = "QuizEkrani";
            this.tablo.ResumeLayout(false);
            this.tablo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ilerleme.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCevap)).EndInit();
            this.pnlCevap.ResumeLayout(false);
            this.pnlCevap.PerformLayout();
            this.pnlSiklar.ResumeLayout(false);
            this.pnlSiklar.PerformLayout();
            this.pnlYazma.ResumeLayout(false);
            this.pnlYazma.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCevap.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tablo;
        private DevExpress.XtraEditors.ProgressBarControl ilerleme;
        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.LabelControl lblSoru;
        private DevExpress.XtraEditors.PanelControl pnlCevap;
        private System.Windows.Forms.TableLayoutPanel pnlSiklar;
        private DevExpress.XtraEditors.SimpleButton btnSik1;
        private DevExpress.XtraEditors.SimpleButton btnSik2;
        private DevExpress.XtraEditors.SimpleButton btnSik3;
        private DevExpress.XtraEditors.SimpleButton btnSik4;
        private System.Windows.Forms.TableLayoutPanel pnlYazma;
        private DevExpress.XtraEditors.TextEdit txtCevap;
        private DevExpress.XtraEditors.SimpleButton btnKontrol;
        private DevExpress.XtraEditors.LabelControl lblGeriBildirim;
        private DevExpress.XtraEditors.SimpleButton btnDevam;
    }
}
