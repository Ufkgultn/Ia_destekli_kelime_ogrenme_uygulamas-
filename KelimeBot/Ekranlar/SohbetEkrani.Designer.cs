namespace KelimeBot.Ekranlar
{
    partial class SohbetEkrani
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _iptal.Cancel();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.sohbetAkisi = new KelimeBot.Kontroller.SohbetAkisi();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.pnlYazi = new DevExpress.XtraEditors.PanelControl();
            this.txtMesaj = new DevExpress.XtraEditors.TextEdit();
            this.lblAra = new DevExpress.XtraEditors.LabelControl();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.pnlKomut = new DevExpress.XtraEditors.PanelControl();
            this.chkCevir = new DevExpress.XtraEditors.CheckButton();
            this.chkKelimeUret = new DevExpress.XtraEditors.CheckButton();
            this.chkCumleKur = new DevExpress.XtraEditors.CheckButton();
            this.chkSohbet = new DevExpress.XtraEditors.CheckButton();
            this.lblSeviye = new DevExpress.XtraEditors.LabelControl();
            this.cmbSeviye = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlYazi)).BeginInit();
            this.pnlYazi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMesaj.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKomut)).BeginInit();
            this.pnlKomut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSeviye.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlUst.Controls.Add(this.lblDurum);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(800, 64);
            this.pnlUst.TabIndex = 2;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Location = new System.Drawing.Point(12, 6);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(150, 28);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yapay Zeka Bot";
            // 
            // lblDurum
            // 
            this.lblDurum.Location = new System.Drawing.Point(13, 38);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(48, 17);
            this.lblDurum.TabIndex = 1;
            this.lblDurum.Text = "Durum";
            // 
            // sohbetAkisi
            // 
            this.sohbetAkisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sohbetAkisi.Location = new System.Drawing.Point(0, 64);
            this.sohbetAkisi.Name = "sohbetAkisi";
            this.sohbetAkisi.Size = new System.Drawing.Size(800, 420);
            this.sohbetAkisi.TabIndex = 1;
            // 
            // pnlAlt
            // 
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.pnlYazi);
            this.pnlAlt.Controls.Add(this.pnlKomut);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 484);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.pnlAlt.Size = new System.Drawing.Size(800, 116);
            this.pnlAlt.TabIndex = 0;
            // 
            // pnlKomut
            // 
            this.pnlKomut.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlKomut.Controls.Add(this.chkCevir);
            this.pnlKomut.Controls.Add(this.chkKelimeUret);
            this.pnlKomut.Controls.Add(this.chkCumleKur);
            this.pnlKomut.Controls.Add(this.chkSohbet);
            this.pnlKomut.Controls.Add(this.lblSeviye);
            this.pnlKomut.Controls.Add(this.cmbSeviye);
            this.pnlKomut.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKomut.Location = new System.Drawing.Point(10, 6);
            this.pnlKomut.Name = "pnlKomut";
            this.pnlKomut.Size = new System.Drawing.Size(780, 46);
            this.pnlKomut.TabIndex = 1;
            // 
            // chkCevir
            // 
            this.chkCevir.Checked = true;
            this.chkCevir.GroupIndex = 1;
            this.chkCevir.Location = new System.Drawing.Point(0, 4);
            this.chkCevir.Name = "chkCevir";
            this.chkCevir.Size = new System.Drawing.Size(90, 34);
            this.chkCevir.TabIndex = 0;
            this.chkCevir.Text = "Çevir";
            this.chkCevir.CheckedChanged += new System.EventHandler(this.KomutDegisti);
            // 
            // chkKelimeUret
            // 
            this.chkKelimeUret.GroupIndex = 1;
            this.chkKelimeUret.Location = new System.Drawing.Point(96, 4);
            this.chkKelimeUret.Name = "chkKelimeUret";
            this.chkKelimeUret.Size = new System.Drawing.Size(110, 34);
            this.chkKelimeUret.TabIndex = 1;
            this.chkKelimeUret.TabStop = false;
            this.chkKelimeUret.Text = "Kelime üret";
            this.chkKelimeUret.CheckedChanged += new System.EventHandler(this.KomutDegisti);
            // 
            // chkCumleKur
            // 
            this.chkCumleKur.GroupIndex = 1;
            this.chkCumleKur.Location = new System.Drawing.Point(212, 4);
            this.chkCumleKur.Name = "chkCumleKur";
            this.chkCumleKur.Size = new System.Drawing.Size(110, 34);
            this.chkCumleKur.TabIndex = 2;
            this.chkCumleKur.TabStop = false;
            this.chkCumleKur.Text = "Cümle kur";
            this.chkCumleKur.CheckedChanged += new System.EventHandler(this.KomutDegisti);
            // 
            // chkSohbet
            // 
            this.chkSohbet.GroupIndex = 1;
            this.chkSohbet.Location = new System.Drawing.Point(328, 4);
            this.chkSohbet.Name = "chkSohbet";
            this.chkSohbet.Size = new System.Drawing.Size(110, 34);
            this.chkSohbet.TabIndex = 3;
            this.chkSohbet.TabStop = false;
            this.chkSohbet.Text = "Sohbet et";
            this.chkSohbet.CheckedChanged += new System.EventHandler(this.KomutDegisti);
            // 
            // lblSeviye
            // 
            this.lblSeviye.Location = new System.Drawing.Point(462, 13);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(39, 17);
            this.lblSeviye.TabIndex = 4;
            this.lblSeviye.Text = "Seviye";
            // 
            // cmbSeviye
            // 
            this.cmbSeviye.EditValue = "A2";
            this.cmbSeviye.Location = new System.Drawing.Point(512, 6);
            this.cmbSeviye.Name = "cmbSeviye";
            this.cmbSeviye.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSeviye.Properties.Items.AddRange(new object[] {
            "A1",
            "A2",
            "B1",
            "B2",
            "C1"});
            this.cmbSeviye.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbSeviye.Size = new System.Drawing.Size(80, 30);
            this.cmbSeviye.TabIndex = 5;
            // 
            // pnlYazi
            // 
            this.pnlYazi.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlYazi.Controls.Add(this.txtMesaj);
            this.pnlYazi.Controls.Add(this.lblAra);
            this.pnlYazi.Controls.Add(this.btnGonder);
            this.pnlYazi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYazi.Location = new System.Drawing.Point(10, 52);
            this.pnlYazi.Name = "pnlYazi";
            this.pnlYazi.Size = new System.Drawing.Size(780, 54);
            this.pnlYazi.TabIndex = 0;
            // 
            // txtMesaj
            // 
            this.txtMesaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMesaj.Location = new System.Drawing.Point(0, 0);
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Properties.AutoHeight = false;
            this.txtMesaj.Properties.MaxLength = 500;
            this.txtMesaj.Properties.NullValuePrompt = "Mesajını yaz…";
            this.txtMesaj.Size = new System.Drawing.Size(652, 54);
            this.txtMesaj.TabIndex = 0;
            this.txtMesaj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMesaj_KeyDown);
            // 
            // lblAra
            // 
            this.lblAra.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAra.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAra.Location = new System.Drawing.Point(652, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(8, 54);
            this.lblAra.TabIndex = 2;
            // 
            // btnGonder
            // 
            this.btnGonder.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnGonder.Location = new System.Drawing.Point(660, 0);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(120, 54);
            this.btnGonder.TabIndex = 1;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // SohbetEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.sohbetAkisi);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Name = "SohbetEkrani";
            this.Size = new System.Drawing.Size(800, 600);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlYazi)).EndInit();
            this.pnlYazi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtMesaj.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKomut)).EndInit();
            this.pnlKomut.ResumeLayout(false);
            this.pnlKomut.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSeviye.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private KelimeBot.Kontroller.SohbetAkisi sohbetAkisi;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.PanelControl pnlYazi;
        private DevExpress.XtraEditors.TextEdit txtMesaj;
        private DevExpress.XtraEditors.LabelControl lblAra;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
        private DevExpress.XtraEditors.PanelControl pnlKomut;
        private DevExpress.XtraEditors.CheckButton chkCevir;
        private DevExpress.XtraEditors.CheckButton chkKelimeUret;
        private DevExpress.XtraEditors.CheckButton chkCumleKur;
        private DevExpress.XtraEditors.CheckButton chkSohbet;
        private DevExpress.XtraEditors.LabelControl lblSeviye;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSeviye;
    }
}
