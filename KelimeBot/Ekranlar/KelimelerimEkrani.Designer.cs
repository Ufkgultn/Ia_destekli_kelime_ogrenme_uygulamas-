namespace KelimeBot.Ekranlar
{
    partial class KelimelerimEkrani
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
            this.grid = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.kolIngilizce = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolTurkce = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolTur = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolSeviye = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolKutu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolDogru = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolYanlis = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kolTekrar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlDetay = new DevExpress.XtraEditors.PanelControl();
            this.lblDetay = new DevExpress.XtraEditors.LabelControl();
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnDinle = new DevExpress.XtraEditors.SimpleButton();
            this.btnOrnek = new DevExpress.XtraEditors.SimpleButton();
            this.chkTumu = new DevExpress.XtraEditors.CheckButton();
            this.chkOgrenilecek = new DevExpress.XtraEditors.CheckButton();
            this.chkOgrenilen = new DevExpress.XtraEditors.CheckButton();
            this.btnOgrendim = new DevExpress.XtraEditors.SimpleButton();
            this.btnPdf = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).BeginInit();
            this.pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.Location = new System.Drawing.Point(0, 64);
            this.grid.Size = new System.Drawing.Size(800, 440);
            this.grid.TabIndex = 0;
            this.grid.Name = "grid";
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.MainView = this.gridView;
            this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {this.gridView});
            // 
            // gridView
            // 
            this.gridView.Name = "gridView";
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.kolIngilizce, this.kolTurkce, this.kolTur, this.kolSeviye, this.kolKutu, this.kolDogru, this.kolYanlis, this.kolTekrar});
            this.gridView.GridControl = this.grid;
            this.gridView.OptionsBehavior.Editable = false;
            this.gridView.OptionsFind.AlwaysVisible = true;
            this.gridView.OptionsFind.FindNullPrompt = "Kelime ara…";
            this.gridView.OptionsFind.ShowClearButton = false;
            this.gridView.OptionsFind.ShowCloseButton = false;
            this.gridView.OptionsFind.ShowFindButton = false;
            this.gridView.OptionsMenu.EnableColumnMenu = false;
            this.gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView.OptionsView.ShowGroupPanel = false;
            this.gridView.OptionsView.ShowIndicator = false;
            this.gridView.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView_FocusedRowChanged);
            this.gridView.DoubleClick += new System.EventHandler(this.gridView_DoubleClick);
            // 
            // kolIngilizce
            // 
            this.kolIngilizce.Name = "kolIngilizce";
            this.kolIngilizce.FieldName = "Ingilizce";
            this.kolIngilizce.Caption = "İngilizce";
            this.kolIngilizce.Visible = true;
            this.kolIngilizce.VisibleIndex = 0;
            this.kolIngilizce.Width = 150;
            // 
            // kolTurkce
            // 
            this.kolTurkce.Name = "kolTurkce";
            this.kolTurkce.FieldName = "Turkce";
            this.kolTurkce.Caption = "Türkçe";
            this.kolTurkce.Visible = true;
            this.kolTurkce.VisibleIndex = 1;
            this.kolTurkce.Width = 170;
            // 
            // kolTur
            // 
            this.kolTur.Name = "kolTur";
            this.kolTur.FieldName = "Tur";
            this.kolTur.Caption = "Tür";
            this.kolTur.Visible = true;
            this.kolTur.VisibleIndex = 2;
            this.kolTur.Width = 70;
            // 
            // kolSeviye
            // 
            this.kolSeviye.Name = "kolSeviye";
            this.kolSeviye.FieldName = "Seviye";
            this.kolSeviye.Caption = "Seviye";
            this.kolSeviye.Visible = true;
            this.kolSeviye.VisibleIndex = 3;
            this.kolSeviye.Width = 65;
            // 
            // kolKutu
            // 
            this.kolKutu.Name = "kolKutu";
            this.kolKutu.FieldName = "Kutu";
            this.kolKutu.Caption = "Kutu";
            this.kolKutu.Visible = true;
            this.kolKutu.VisibleIndex = 4;
            this.kolKutu.Width = 55;
            // 
            // kolDogru
            // 
            this.kolDogru.Name = "kolDogru";
            this.kolDogru.FieldName = "DogruSayisi";
            this.kolDogru.Caption = "Doğru";
            this.kolDogru.Visible = true;
            this.kolDogru.VisibleIndex = 5;
            this.kolDogru.Width = 60;
            // 
            // kolYanlis
            // 
            this.kolYanlis.Name = "kolYanlis";
            this.kolYanlis.FieldName = "YanlisSayisi";
            this.kolYanlis.Caption = "Yanlış";
            this.kolYanlis.Visible = true;
            this.kolYanlis.VisibleIndex = 6;
            this.kolYanlis.Width = 60;
            // 
            // kolTekrar
            // 
            this.kolTekrar.Name = "kolTekrar";
            this.kolTekrar.FieldName = "SonrakiTekrar";
            this.kolTekrar.Caption = "Sonraki tekrar";
            this.kolTekrar.Visible = true;
            this.kolTekrar.VisibleIndex = 7;
            this.kolTekrar.Width = 120;
            this.kolTekrar.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.kolTekrar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            // 
            // pnlDetay
            // 
            this.pnlDetay.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlDetay.Controls.Add(this.lblDetay);
            this.pnlDetay.Controls.Add(this.btnOgrendim);
            this.pnlDetay.Location = new System.Drawing.Point(0, 504);
            this.pnlDetay.Size = new System.Drawing.Size(800, 96);
            this.pnlDetay.TabIndex = 1;
            this.pnlDetay.Name = "pnlDetay";
            this.pnlDetay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetay.Padding = new System.Windows.Forms.Padding(14, 10, 14, 6);
            // 
            // lblDetay
            // 
            this.lblDetay.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDetay.Location = new System.Drawing.Point(14, 10);
            this.lblDetay.Size = new System.Drawing.Size(772, 80);
            this.lblDetay.TabIndex = 2;
            this.lblDetay.Name = "lblDetay";
            this.lblDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetay.AllowHtmlString = true;
            this.lblDetay.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblDetay.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblDetay.Appearance.Options.UseTextOptions = true;
            // 
            // pnlUst
            // 
            this.pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlUst.Controls.Add(this.btnEkle);
            this.pnlUst.Controls.Add(this.btnDuzenle);
            this.pnlUst.Controls.Add(this.btnSil);
            this.pnlUst.Controls.Add(this.btnDinle);
            this.pnlUst.Controls.Add(this.btnOrnek);
            this.pnlUst.Controls.Add(this.btnPdf);
            this.pnlUst.Controls.Add(this.chkTumu);
            this.pnlUst.Controls.Add(this.chkOgrenilecek);
            this.pnlUst.Controls.Add(this.chkOgrenilen);
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Size = new System.Drawing.Size(800, 56);
            this.pnlUst.TabIndex = 3;
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(10, 10);
            this.btnEkle.Size = new System.Drawing.Size(100, 36);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnDuzenle
            // 
            this.btnDuzenle.Location = new System.Drawing.Point(116, 10);
            this.btnDuzenle.Size = new System.Drawing.Size(110, 36);
            this.btnDuzenle.TabIndex = 5;
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(232, 10);
            this.btnSil.Size = new System.Drawing.Size(90, 36);
            this.btnSil.TabIndex = 6;
            this.btnSil.Name = "btnSil";
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnDinle
            // 
            this.btnDinle.Location = new System.Drawing.Point(328, 10);
            this.btnDinle.Size = new System.Drawing.Size(100, 36);
            this.btnDinle.TabIndex = 7;
            this.btnDinle.Name = "btnDinle";
            this.btnDinle.Text = "Dinle";
            this.btnDinle.Click += new System.EventHandler(this.btnDinle_Click);
            // 
            // btnOrnek
            // 
            this.btnOrnek.Location = new System.Drawing.Point(776, 10);
            this.btnOrnek.Size = new System.Drawing.Size(104, 36);
            this.btnOrnek.TabIndex = 8;
            this.btnOrnek.Name = "btnOrnek";
            this.btnOrnek.Text = "Eksikleri ekle";
            this.btnOrnek.Click += new System.EventHandler(this.btnOrnek_Click);
            // 
            // chkTumu
            // 
            this.chkTumu.Checked = true;
            this.chkTumu.GroupIndex = 2;
            this.chkTumu.Location = new System.Drawing.Point(434, 10);
            this.chkTumu.Name = "chkTumu";
            this.chkTumu.Size = new System.Drawing.Size(55, 36);
            this.chkTumu.TabIndex = 20;
            this.chkTumu.TabStop = true;
            this.chkTumu.Text = "Tümü";
            this.chkTumu.CheckedChanged += new System.EventHandler(this.SuzgecDegisti);
            // 
            // chkOgrenilecek
            // 
            this.chkOgrenilecek.GroupIndex = 2;
            this.chkOgrenilecek.Location = new System.Drawing.Point(492, 10);
            this.chkOgrenilecek.Name = "chkOgrenilecek";
            this.chkOgrenilecek.Size = new System.Drawing.Size(105, 36);
            this.chkOgrenilecek.TabIndex = 21;
            this.chkOgrenilecek.TabStop = false;
            this.chkOgrenilecek.Text = "Öğreneceğim";
            this.chkOgrenilecek.CheckedChanged += new System.EventHandler(this.SuzgecDegisti);
            // 
            // chkOgrenilen
            // 
            this.chkOgrenilen.GroupIndex = 2;
            this.chkOgrenilen.Location = new System.Drawing.Point(600, 10);
            this.chkOgrenilen.Name = "chkOgrenilen";
            this.chkOgrenilen.Size = new System.Drawing.Size(108, 36);
            this.chkOgrenilen.TabIndex = 22;
            this.chkOgrenilen.TabStop = false;
            this.chkOgrenilen.Text = "Öğrendiklerim";
            this.chkOgrenilen.CheckedChanged += new System.EventHandler(this.SuzgecDegisti);
            // 
            // btnOgrendim
            // 
            this.btnOgrendim.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnOgrendim.Location = new System.Drawing.Point(656, 10);
            this.btnOgrendim.Name = "btnOgrendim";
            this.btnOgrendim.Size = new System.Drawing.Size(130, 80);
            this.btnOgrendim.TabIndex = 30;
            this.btnOgrendim.Text = "Öğrendim";
            this.btnOgrendim.Click += new System.EventHandler(this.btnOgrendim_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.Location = new System.Drawing.Point(712, 10);
            this.btnPdf.Size = new System.Drawing.Size(60, 36);
            this.btnPdf.Text = "PDF";
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.TabIndex = 40;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // KelimelerimEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlDetay);
            this.Controls.Add(this.pnlUst);
            this.Name = "KelimelerimEkrani";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDetay)).EndInit();
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl grid;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn kolIngilizce;
        private DevExpress.XtraGrid.Columns.GridColumn kolTurkce;
        private DevExpress.XtraGrid.Columns.GridColumn kolTur;
        private DevExpress.XtraGrid.Columns.GridColumn kolSeviye;
        private DevExpress.XtraGrid.Columns.GridColumn kolKutu;
        private DevExpress.XtraGrid.Columns.GridColumn kolDogru;
        private DevExpress.XtraGrid.Columns.GridColumn kolYanlis;
        private DevExpress.XtraGrid.Columns.GridColumn kolTekrar;
        private DevExpress.XtraEditors.PanelControl pnlDetay;
        private DevExpress.XtraEditors.LabelControl lblDetay;
        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnDinle;
        private DevExpress.XtraEditors.SimpleButton btnOrnek;
        private DevExpress.XtraEditors.CheckButton chkTumu;
        private DevExpress.XtraEditors.CheckButton chkOgrenilecek;
        private DevExpress.XtraEditors.CheckButton chkOgrenilen;
        private DevExpress.XtraEditors.SimpleButton btnOgrendim;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
    }
}
