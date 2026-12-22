namespace KelimeBot.Ekranlar
{
    partial class IstatistikEkrani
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
            this.tabloGrafik = new System.Windows.Forms.TableLayoutPanel();
            this.grafikGunler = new DevExpress.XtraCharts.ChartControl();
            this.grafikKutular = new DevExpress.XtraCharts.ChartControl();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnPdf = new DevExpress.XtraEditors.SimpleButton();
            this.tabloSayilar = new System.Windows.Forms.TableLayoutPanel();
            this.pnlToplam = new DevExpress.XtraEditors.PanelControl();
            this.lblToplam = new DevExpress.XtraEditors.LabelControl();
            this.lblToplamAd = new DevExpress.XtraEditors.LabelControl();
            this.pnlOgrenilen = new DevExpress.XtraEditors.PanelControl();
            this.lblOgrenilen = new DevExpress.XtraEditors.LabelControl();
            this.lblOgrenilenAd = new DevExpress.XtraEditors.LabelControl();
            this.pnlTekrar = new DevExpress.XtraEditors.PanelControl();
            this.lblTekrar = new DevExpress.XtraEditors.LabelControl();
            this.lblTekrarAd = new DevExpress.XtraEditors.LabelControl();
            this.pnlBasari = new DevExpress.XtraEditors.PanelControl();
            this.lblBasari = new DevExpress.XtraEditors.LabelControl();
            this.lblBasariAd = new DevExpress.XtraEditors.LabelControl();
            this.tabloGrafik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grafikGunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grafikKutular)).BeginInit();
            this.tabloSayilar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToplam)).BeginInit();
            this.pnlToplam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOgrenilen)).BeginInit();
            this.pnlOgrenilen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTekrar)).BeginInit();
            this.pnlTekrar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBasari)).BeginInit();
            this.pnlBasari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabloGrafik
            // 
            this.tabloGrafik.Controls.Add(this.grafikGunler, 0, 0);
            this.tabloGrafik.Controls.Add(this.grafikKutular, 1, 0);
            this.tabloGrafik.Location = new System.Drawing.Point(0, 110);
            this.tabloGrafik.Size = new System.Drawing.Size(800, 490);
            this.tabloGrafik.TabIndex = 0;
            this.tabloGrafik.Name = "tabloGrafik";
            this.tabloGrafik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabloGrafik.ColumnCount = 2;
            this.tabloGrafik.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tabloGrafik.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tabloGrafik.RowCount = 1;
            this.tabloGrafik.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // grafikGunler
            // 
            this.grafikGunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grafikGunler.TabIndex = 1;
            this.grafikGunler.Name = "grafikGunler";
            this.grafikGunler.Margin = new System.Windows.Forms.Padding(8);
            // 
            // grafikKutular
            // 
            this.grafikKutular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grafikKutular.TabIndex = 2;
            this.grafikKutular.Name = "grafikKutular";
            this.grafikKutular.Margin = new System.Windows.Forms.Padding(8);
            // 
            // tabloSayilar
            // 
            this.tabloSayilar.Controls.Add(this.pnlToplam, 0, 0);
            this.tabloSayilar.Controls.Add(this.pnlOgrenilen, 1, 0);
            this.tabloSayilar.Controls.Add(this.pnlTekrar, 2, 0);
            this.tabloSayilar.Controls.Add(this.pnlBasari, 3, 0);
            this.tabloSayilar.Location = new System.Drawing.Point(0, 0);
            this.tabloSayilar.Size = new System.Drawing.Size(800, 110);
            this.tabloSayilar.TabIndex = 3;
            this.tabloSayilar.Name = "tabloSayilar";
            this.tabloSayilar.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabloSayilar.Padding = new System.Windows.Forms.Padding(4);
            this.tabloSayilar.ColumnCount = 4;
            this.tabloSayilar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloSayilar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloSayilar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloSayilar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloSayilar.RowCount = 1;
            this.tabloSayilar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // pnlToplam
            // 
            this.pnlToplam.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlToplam.Controls.Add(this.lblToplam);
            this.pnlToplam.Controls.Add(this.lblToplamAd);
            this.pnlToplam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlToplam.TabIndex = 4;
            this.pnlToplam.Name = "pnlToplam";
            this.pnlToplam.Margin = new System.Windows.Forms.Padding(6);
            this.pnlToplam.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblToplam.Location = new System.Drawing.Point(0, 0);
            this.lblToplam.Size = new System.Drawing.Size(188, 50);
            this.lblToplam.TabIndex = 5;
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblToplam.Text = "0";
            this.lblToplam.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblToplam.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblToplam.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblToplam.Appearance.Options.UseTextOptions = true;
            this.lblToplam.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblToplam.Appearance.Options.UseFont = true;
            // 
            // lblToplamAd
            // 
            this.lblToplamAd.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblToplamAd.Location = new System.Drawing.Point(0, 50);
            this.lblToplamAd.Size = new System.Drawing.Size(188, 32);
            this.lblToplamAd.TabIndex = 6;
            this.lblToplamAd.Name = "lblToplamAd";
            this.lblToplamAd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblToplamAd.Text = "Toplam kelime";
            this.lblToplamAd.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblToplamAd.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblToplamAd.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblToplamAd.Appearance.Options.UseTextOptions = true;
            // 
            // pnlOgrenilen
            // 
            this.pnlOgrenilen.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlOgrenilen.Controls.Add(this.lblOgrenilen);
            this.pnlOgrenilen.Controls.Add(this.lblOgrenilenAd);
            this.pnlOgrenilen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOgrenilen.TabIndex = 7;
            this.pnlOgrenilen.Name = "pnlOgrenilen";
            this.pnlOgrenilen.Margin = new System.Windows.Forms.Padding(6);
            this.pnlOgrenilen.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            // 
            // lblOgrenilen
            // 
            this.lblOgrenilen.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblOgrenilen.Location = new System.Drawing.Point(0, 0);
            this.lblOgrenilen.Size = new System.Drawing.Size(188, 50);
            this.lblOgrenilen.TabIndex = 8;
            this.lblOgrenilen.Name = "lblOgrenilen";
            this.lblOgrenilen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOgrenilen.Text = "0";
            this.lblOgrenilen.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblOgrenilen.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblOgrenilen.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblOgrenilen.Appearance.Options.UseTextOptions = true;
            this.lblOgrenilen.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblOgrenilen.Appearance.Options.UseFont = true;
            // 
            // lblOgrenilenAd
            // 
            this.lblOgrenilenAd.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblOgrenilenAd.Location = new System.Drawing.Point(0, 50);
            this.lblOgrenilenAd.Size = new System.Drawing.Size(188, 32);
            this.lblOgrenilenAd.TabIndex = 9;
            this.lblOgrenilenAd.Name = "lblOgrenilenAd";
            this.lblOgrenilenAd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOgrenilenAd.Text = "Öğrenilen";
            this.lblOgrenilenAd.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblOgrenilenAd.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblOgrenilenAd.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblOgrenilenAd.Appearance.Options.UseTextOptions = true;
            // 
            // pnlTekrar
            // 
            this.pnlTekrar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTekrar.Controls.Add(this.lblTekrar);
            this.pnlTekrar.Controls.Add(this.lblTekrarAd);
            this.pnlTekrar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTekrar.TabIndex = 10;
            this.pnlTekrar.Name = "pnlTekrar";
            this.pnlTekrar.Margin = new System.Windows.Forms.Padding(6);
            this.pnlTekrar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            // 
            // lblTekrar
            // 
            this.lblTekrar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTekrar.Location = new System.Drawing.Point(0, 0);
            this.lblTekrar.Size = new System.Drawing.Size(188, 50);
            this.lblTekrar.TabIndex = 11;
            this.lblTekrar.Name = "lblTekrar";
            this.lblTekrar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTekrar.Text = "0";
            this.lblTekrar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTekrar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTekrar.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblTekrar.Appearance.Options.UseTextOptions = true;
            this.lblTekrar.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblTekrar.Appearance.Options.UseFont = true;
            // 
            // lblTekrarAd
            // 
            this.lblTekrarAd.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTekrarAd.Location = new System.Drawing.Point(0, 50);
            this.lblTekrarAd.Size = new System.Drawing.Size(188, 32);
            this.lblTekrarAd.TabIndex = 12;
            this.lblTekrarAd.Name = "lblTekrarAd";
            this.lblTekrarAd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTekrarAd.Text = "Tekrar bekleyen";
            this.lblTekrarAd.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTekrarAd.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTekrarAd.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblTekrarAd.Appearance.Options.UseTextOptions = true;
            // 
            // pnlBasari
            // 
            this.pnlBasari.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlBasari.Controls.Add(this.lblBasari);
            this.pnlBasari.Controls.Add(this.lblBasariAd);
            this.pnlBasari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBasari.TabIndex = 13;
            this.pnlBasari.Name = "pnlBasari";
            this.pnlBasari.Margin = new System.Windows.Forms.Padding(6);
            this.pnlBasari.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            // 
            // lblBasari
            // 
            this.lblBasari.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBasari.Location = new System.Drawing.Point(0, 0);
            this.lblBasari.Size = new System.Drawing.Size(188, 50);
            this.lblBasari.TabIndex = 14;
            this.lblBasari.Name = "lblBasari";
            this.lblBasari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBasari.Text = "0";
            this.lblBasari.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBasari.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblBasari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBasari.Appearance.Options.UseTextOptions = true;
            this.lblBasari.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblBasari.Appearance.Options.UseFont = true;
            // 
            // lblBasariAd
            // 
            this.lblBasariAd.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBasariAd.Location = new System.Drawing.Point(0, 50);
            this.lblBasariAd.Size = new System.Drawing.Size(188, 32);
            this.lblBasariAd.TabIndex = 15;
            this.lblBasariAd.Name = "lblBasariAd";
            this.lblBasariAd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblBasariAd.Text = "Doğru cevap oranı";
            this.lblBasariAd.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBasariAd.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblBasariAd.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBasariAd.Appearance.Options.UseTextOptions = true;
            // 
            // pnlAlt
            // 
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.btnPdf);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 550);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new System.Windows.Forms.Padding(8, 4, 8, 10);
            this.pnlAlt.Size = new System.Drawing.Size(800, 50);
            // 
            // btnPdf
            // 
            this.btnPdf.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnPdf.Size = new System.Drawing.Size(180, 36);
            this.btnPdf.Text = "PDF raporu al";
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.TabIndex = 40;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // IstatistikEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.tabloGrafik);
            this.Controls.Add(this.tabloSayilar);
            this.Controls.Add(this.pnlAlt);
            this.Name = "IstatistikEkrani";
            this.tabloGrafik.ResumeLayout(false);
            this.tabloGrafik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grafikGunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grafikKutular)).EndInit();
            this.tabloSayilar.ResumeLayout(false);
            this.tabloSayilar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToplam)).EndInit();
            this.pnlToplam.ResumeLayout(false);
            this.pnlToplam.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOgrenilen)).EndInit();
            this.pnlOgrenilen.ResumeLayout(false);
            this.pnlOgrenilen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTekrar)).EndInit();
            this.pnlTekrar.ResumeLayout(false);
            this.pnlTekrar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBasari)).EndInit();
            this.pnlBasari.ResumeLayout(false);
            this.pnlBasari.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tabloGrafik;
        private DevExpress.XtraCharts.ChartControl grafikGunler;
        private DevExpress.XtraCharts.ChartControl grafikKutular;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
        private System.Windows.Forms.TableLayoutPanel tabloSayilar;
        private DevExpress.XtraEditors.PanelControl pnlToplam;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.LabelControl lblToplamAd;
        private DevExpress.XtraEditors.PanelControl pnlOgrenilen;
        private DevExpress.XtraEditors.LabelControl lblOgrenilen;
        private DevExpress.XtraEditors.LabelControl lblOgrenilenAd;
        private DevExpress.XtraEditors.PanelControl pnlTekrar;
        private DevExpress.XtraEditors.LabelControl lblTekrar;
        private DevExpress.XtraEditors.LabelControl lblTekrarAd;
        private DevExpress.XtraEditors.PanelControl pnlBasari;
        private DevExpress.XtraEditors.LabelControl lblBasari;
        private DevExpress.XtraEditors.LabelControl lblBasariAd;
    }
}
