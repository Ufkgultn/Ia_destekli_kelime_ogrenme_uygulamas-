namespace KelimeBot.Ekranlar
{
    partial class AyarlarEkrani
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
            this.grpYapayZeka = new DevExpress.XtraEditors.GroupControl();
            this.lblAnahtar = new DevExpress.XtraEditors.LabelControl();
            this.txtAnahtar = new DevExpress.XtraEditors.TextEdit();
            this.lnkAnahtar = new DevExpress.XtraEditors.HyperlinkLabelControl();
            this.lblModel = new DevExpress.XtraEditors.LabelControl();
            this.cmbModel = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnModeller = new DevExpress.XtraEditors.SimpleButton();
            this.btnDene = new DevExpress.XtraEditors.SimpleButton();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.lblSonuc = new DevExpress.XtraEditors.LabelControl();
            this.grpGorunum = new DevExpress.XtraEditors.GroupControl();
            this.btnKisayol = new DevExpress.XtraEditors.SimpleButton();
            this.grpWidget = new DevExpress.XtraEditors.GroupControl();
            this.lblWidget = new DevExpress.XtraEditors.LabelControl();
            this.tglWidget = new DevExpress.XtraEditors.ToggleSwitch();
            this.lblSure = new DevExpress.XtraEditors.LabelControl();
            this.cmbSure = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblBaslangic = new DevExpress.XtraEditors.LabelControl();
            this.tglBaslangic = new DevExpress.XtraEditors.ToggleSwitch();
            this.lblTema = new DevExpress.XtraEditors.LabelControl();
            this.tglTema = new DevExpress.XtraEditors.ToggleSwitch();
            ((System.ComponentModel.ISupportInitialize)(this.grpYapayZeka)).BeginInit();
            this.grpYapayZeka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnahtar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbModel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGorunum)).BeginInit();
            this.grpGorunum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tglTema.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWidget)).BeginInit();
            this.grpWidget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tglWidget.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSure.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tglBaslangic.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // grpYapayZeka
            // 
            this.grpYapayZeka.Controls.Add(this.lblAnahtar);
            this.grpYapayZeka.Controls.Add(this.txtAnahtar);
            this.grpYapayZeka.Controls.Add(this.lnkAnahtar);
            this.grpYapayZeka.Controls.Add(this.lblModel);
            this.grpYapayZeka.Controls.Add(this.cmbModel);
            this.grpYapayZeka.Controls.Add(this.btnModeller);
            this.grpYapayZeka.Controls.Add(this.btnDene);
            this.grpYapayZeka.Controls.Add(this.btnKaydet);
            this.grpYapayZeka.Controls.Add(this.lblSonuc);
            this.grpYapayZeka.Location = new System.Drawing.Point(14, 14);
            this.grpYapayZeka.Size = new System.Drawing.Size(640, 300);
            this.grpYapayZeka.TabIndex = 0;
            this.grpYapayZeka.Name = "grpYapayZeka";
            this.grpYapayZeka.Text = "Yapay zeka (Google Gemini)";
            // 
            // lblAnahtar
            // 
            this.lblAnahtar.Location = new System.Drawing.Point(18, 50);
            this.lblAnahtar.Size = new System.Drawing.Size(90, 17);
            this.lblAnahtar.TabIndex = 1;
            this.lblAnahtar.Name = "lblAnahtar";
            this.lblAnahtar.Text = "API anahtarı";
            // 
            // txtAnahtar
            // 
            this.txtAnahtar.Location = new System.Drawing.Point(130, 44);
            this.txtAnahtar.Size = new System.Drawing.Size(480, 30);
            this.txtAnahtar.TabIndex = 2;
            this.txtAnahtar.Name = "txtAnahtar";
            this.txtAnahtar.Properties.UseSystemPasswordChar = true;
            // 
            // lnkAnahtar
            // 
            this.lnkAnahtar.Location = new System.Drawing.Point(130, 82);
            this.lnkAnahtar.Size = new System.Drawing.Size(400, 17);
            this.lnkAnahtar.TabIndex = 3;
            this.lnkAnahtar.Name = "lnkAnahtar";
            this.lnkAnahtar.Text = "Ücretsiz anahtarını Google AI Studio'dan al";
            this.lnkAnahtar.Click += new System.EventHandler(this.lnkAnahtar_Click);
            // 
            // lblModel
            // 
            this.lblModel.Location = new System.Drawing.Point(18, 122);
            this.lblModel.Size = new System.Drawing.Size(90, 17);
            this.lblModel.TabIndex = 4;
            this.lblModel.Name = "lblModel";
            this.lblModel.Text = "Model";
            // 
            // cmbModel
            // 
            this.cmbModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbModel.Location = new System.Drawing.Point(130, 116);
            this.cmbModel.Size = new System.Drawing.Size(300, 30);
            this.cmbModel.TabIndex = 5;
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Properties.Items.AddRange(new object[] {"gemini-3.8-flash", "gemini-3.6-flash", "gemini-3.5-flash-lite", "gemini-flash-latest"});
            // 
            // btnModeller
            // 
            this.btnModeller.Location = new System.Drawing.Point(440, 114);
            this.btnModeller.Size = new System.Drawing.Size(170, 34);
            this.btnModeller.TabIndex = 6;
            this.btnModeller.Name = "btnModeller";
            this.btnModeller.Text = "Modelleri getir";
            this.btnModeller.Click += new System.EventHandler(this.btnModeller_Click);
            // 
            // btnDene
            // 
            this.btnDene.Location = new System.Drawing.Point(130, 164);
            this.btnDene.Size = new System.Drawing.Size(170, 38);
            this.btnDene.TabIndex = 7;
            this.btnDene.Name = "btnDene";
            this.btnDene.Text = "Bağlantıyı dene";
            this.btnDene.Click += new System.EventHandler(this.btnDene_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(310, 164);
            this.btnKaydet.Size = new System.Drawing.Size(120, 38);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lblSonuc
            // 
            this.lblSonuc.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSonuc.Location = new System.Drawing.Point(130, 216);
            this.lblSonuc.Size = new System.Drawing.Size(480, 66);
            this.lblSonuc.TabIndex = 9;
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Text = "Anahtar yalnızca bu bilgisayarda, şifrelenmiş olarak saklanır. Ücretsiz sürümde yazdıkların Google tarafından ürün geliştirmede kullanılabilir; kişisel bilgi yazma.";
            this.lblSonuc.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblSonuc.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblSonuc.Appearance.Options.UseTextOptions = true;
            // 
            // grpGorunum
            // 
            this.grpGorunum.Controls.Add(this.lblTema);
            this.grpGorunum.Controls.Add(this.tglTema);
            this.grpGorunum.Controls.Add(this.btnKisayol);
            this.grpGorunum.Location = new System.Drawing.Point(14, 328);
            this.grpGorunum.Size = new System.Drawing.Size(640, 96);
            this.grpGorunum.TabIndex = 10;
            this.grpGorunum.Name = "grpGorunum";
            this.grpGorunum.Text = "Uygulama";
            // 
            // lblTema
            // 
            this.lblTema.Location = new System.Drawing.Point(18, 50);
            this.lblTema.Size = new System.Drawing.Size(90, 17);
            this.lblTema.TabIndex = 11;
            this.lblTema.Name = "lblTema";
            this.lblTema.Text = "Koyu tema";
            // 
            // tglTema
            // 
            this.tglTema.Location = new System.Drawing.Point(130, 44);
            this.tglTema.Size = new System.Drawing.Size(160, 30);
            this.tglTema.TabIndex = 12;
            this.tglTema.Name = "tglTema";
            this.tglTema.Properties.OffText = "Kapalı";
            this.tglTema.Properties.OnText = "Açık";
            // 
            // btnKisayol
            // 
            this.btnKisayol.Location = new System.Drawing.Point(318, 42);
            this.btnKisayol.Name = "btnKisayol";
            this.btnKisayol.Size = new System.Drawing.Size(292, 36);
            this.btnKisayol.TabIndex = 10;
            this.btnKisayol.Text = "Masaüstüne kısayol ekle";
            this.btnKisayol.Click += new System.EventHandler(this.btnKisayol_Click);
            // 
            // grpWidget
            // 
            this.grpWidget.Controls.Add(this.lblWidget);
            this.grpWidget.Controls.Add(this.tglWidget);
            this.grpWidget.Controls.Add(this.lblSure);
            this.grpWidget.Controls.Add(this.cmbSure);
            this.grpWidget.Controls.Add(this.lblBaslangic);
            this.grpWidget.Controls.Add(this.tglBaslangic);
            this.grpWidget.Location = new System.Drawing.Point(14, 438);
            this.grpWidget.Name = "grpWidget";
            this.grpWidget.Size = new System.Drawing.Size(640, 136);
            this.grpWidget.TabIndex = 20;
            this.grpWidget.Text = "Masaüstü widget'ı";
            // 
            // lblWidget
            // 
            this.lblWidget.Location = new System.Drawing.Point(18, 50);
            this.lblWidget.Name = "lblWidget";
            this.lblWidget.Size = new System.Drawing.Size(90, 17);
            this.lblWidget.TabIndex = 0;
            this.lblWidget.Text = "Göster";
            // 
            // tglWidget
            // 
            this.tglWidget.Location = new System.Drawing.Point(130, 44);
            this.tglWidget.Name = "tglWidget";
            this.tglWidget.Size = new System.Drawing.Size(160, 30);
            this.tglWidget.TabIndex = 1;
            this.tglWidget.Properties.OffText = "Kapalı";
            this.tglWidget.Properties.OnText = "Açık";
            // 
            // lblSure
            // 
            this.lblSure.Location = new System.Drawing.Point(318, 50);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(90, 17);
            this.lblSure.TabIndex = 2;
            this.lblSure.Text = "Kelime değişsin";
            // 
            // cmbSure
            // 
            this.cmbSure.Location = new System.Drawing.Point(440, 44);
            this.cmbSure.Name = "cmbSure";
            this.cmbSure.Size = new System.Drawing.Size(170, 30);
            this.cmbSure.TabIndex = 3;
            this.cmbSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSure.Properties.Items.AddRange(new object[] {"15 saniyede bir", "30 saniyede bir", "Dakikada bir", "5 dakikada bir", "30 dakikada bir"});
            this.cmbSure.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.Location = new System.Drawing.Point(18, 94);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(90, 17);
            this.lblBaslangic.TabIndex = 4;
            this.lblBaslangic.Text = "Açılışta başlat";
            // 
            // tglBaslangic
            // 
            this.tglBaslangic.Location = new System.Drawing.Point(130, 88);
            this.tglBaslangic.Name = "tglBaslangic";
            this.tglBaslangic.Size = new System.Drawing.Size(160, 30);
            this.tglBaslangic.TabIndex = 5;
            this.tglBaslangic.Properties.OffText = "Kapalı";
            this.tglBaslangic.Properties.OnText = "Açık";
            // 
            // AyarlarEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.grpYapayZeka);
            this.Controls.Add(this.grpGorunum);
            this.Controls.Add(this.grpWidget);
            this.AutoScroll = true;
            this.Name = "AyarlarEkrani";
            ((System.ComponentModel.ISupportInitialize)(this.grpYapayZeka)).EndInit();
            this.grpYapayZeka.ResumeLayout(false);
            this.grpYapayZeka.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnahtar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbModel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGorunum)).EndInit();
            this.grpGorunum.ResumeLayout(false);
            this.grpGorunum.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tglTema.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tglWidget.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSure.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tglBaslangic.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWidget)).EndInit();
            this.grpWidget.ResumeLayout(false);
            this.grpWidget.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpYapayZeka;
        private DevExpress.XtraEditors.LabelControl lblAnahtar;
        private DevExpress.XtraEditors.TextEdit txtAnahtar;
        private DevExpress.XtraEditors.HyperlinkLabelControl lnkAnahtar;
        private DevExpress.XtraEditors.LabelControl lblModel;
        private DevExpress.XtraEditors.ComboBoxEdit cmbModel;
        private DevExpress.XtraEditors.SimpleButton btnModeller;
        private DevExpress.XtraEditors.SimpleButton btnDene;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.LabelControl lblSonuc;
        private DevExpress.XtraEditors.GroupControl grpGorunum;
        private DevExpress.XtraEditors.SimpleButton btnKisayol;
        private DevExpress.XtraEditors.GroupControl grpWidget;
        private DevExpress.XtraEditors.LabelControl lblWidget;
        private DevExpress.XtraEditors.ToggleSwitch tglWidget;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSure;
        private DevExpress.XtraEditors.LabelControl lblBaslangic;
        private DevExpress.XtraEditors.ToggleSwitch tglBaslangic;
        private DevExpress.XtraEditors.LabelControl lblTema;
        private DevExpress.XtraEditors.ToggleSwitch tglTema;
    }
}
