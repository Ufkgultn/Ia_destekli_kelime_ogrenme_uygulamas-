namespace KelimeBot.Ekranlar
{
    partial class KartEkrani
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
            this.kart = new KelimeBot.Kontroller.KartKontrolu();
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();
            this.tabloAlt = new System.Windows.Forms.TableLayoutPanel();
            this.btnSola = new DevExpress.XtraEditors.SimpleButton();
            this.btnGeriAl = new DevExpress.XtraEditors.SimpleButton();
            this.btnDinle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSaga = new DevExpress.XtraEditors.SimpleButton();
            this.tabloAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // kart
            // 
            this.kart.Location = new System.Drawing.Point(0, 56);
            this.kart.Size = new System.Drawing.Size(800, 470);
            this.kart.TabIndex = 0;
            this.kart.Name = "kart";
            this.kart.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // lblBilgi
            // 
            this.lblBilgi.Location = new System.Drawing.Point(0, 0);
            this.lblBilgi.Size = new System.Drawing.Size(800, 56);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBilgi.Size = new System.Drawing.Size(800, 56);
            this.lblBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBilgi.Text = "Kartlar";
            this.lblBilgi.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblBilgi.Appearance.Options.UseFont = true;
            this.lblBilgi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBilgi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblBilgi.Appearance.Options.UseTextOptions = true;
            // 
            // tabloAlt
            // 
            this.tabloAlt.Controls.Add(this.btnSola, 1, 0);
            this.tabloAlt.Controls.Add(this.btnGeriAl, 2, 0);
            this.tabloAlt.Controls.Add(this.btnDinle, 3, 0);
            this.tabloAlt.Controls.Add(this.btnSaga, 4, 0);
            this.tabloAlt.Location = new System.Drawing.Point(0, 526);
            this.tabloAlt.Size = new System.Drawing.Size(800, 74);
            this.tabloAlt.TabIndex = 2;
            this.tabloAlt.Name = "tabloAlt";
            this.tabloAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabloAlt.ColumnCount = 6;
            this.tabloAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabloAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tabloAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tabloAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tabloAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tabloAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabloAlt.RowCount = 1;
            this.tabloAlt.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // btnSola
            // 
            this.btnSola.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSola.TabIndex = 3;
            this.btnSola.Name = "btnSola";
            this.btnSola.Margin = new System.Windows.Forms.Padding(5, 12, 5, 16);
            this.btnSola.Text = "Tekrar çalışacağım";
            this.btnSola.Click += new System.EventHandler(this.btnSola_Click);
            // 
            // btnGeriAl
            // 
            this.btnGeriAl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGeriAl.TabIndex = 4;
            this.btnGeriAl.Name = "btnGeriAl";
            this.btnGeriAl.Margin = new System.Windows.Forms.Padding(5, 12, 5, 16);
            this.btnGeriAl.Text = "Geri al";
            this.btnGeriAl.Click += new System.EventHandler(this.btnGeriAl_Click);
            // 
            // btnDinle
            // 
            this.btnDinle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDinle.TabIndex = 5;
            this.btnDinle.Name = "btnDinle";
            this.btnDinle.Margin = new System.Windows.Forms.Padding(5, 12, 5, 16);
            this.btnDinle.Text = "Dinle";
            this.btnDinle.Click += new System.EventHandler(this.btnDinle_Click);
            // 
            // btnSaga
            // 
            this.btnSaga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaga.TabIndex = 6;
            this.btnSaga.Name = "btnSaga";
            this.btnSaga.Margin = new System.Windows.Forms.Padding(5, 12, 5, 16);
            this.btnSaga.Text = "Öğrendim";
            this.btnSaga.Click += new System.EventHandler(this.btnSaga_Click);
            // 
            // KartEkrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.kart);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.tabloAlt);
            this.Name = "KartEkrani";
            this.tabloAlt.ResumeLayout(false);
            this.tabloAlt.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private KelimeBot.Kontroller.KartKontrolu kart;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private System.Windows.Forms.TableLayoutPanel tabloAlt;
        private DevExpress.XtraEditors.SimpleButton btnSola;
        private DevExpress.XtraEditors.SimpleButton btnGeriAl;
        private DevExpress.XtraEditors.SimpleButton btnDinle;
        private DevExpress.XtraEditors.SimpleButton btnSaga;
    }
}
