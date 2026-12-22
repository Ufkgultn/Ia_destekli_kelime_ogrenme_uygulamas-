namespace KelimeBot.Ekranlar
{
    partial class AnaForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.icerikAlani = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.anaMenu = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.menuSohbet = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuKelimeler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuKartlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuQuiz = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuKapisma = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuIstatistik = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuAyarlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.formYoneticisi = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.anaMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.formYoneticisi)).BeginInit();
            this.SuspendLayout();
            // 
            // icerikAlani
            // 
            this.icerikAlani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.icerikAlani.Location = new System.Drawing.Point(220, 31);
            this.icerikAlani.Name = "icerikAlani";
            this.icerikAlani.Size = new System.Drawing.Size(880, 669);
            this.icerikAlani.TabIndex = 0;
            // 
            // anaMenu
            // 
            this.anaMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.anaMenu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.menuSohbet,
            this.menuKelimeler,
            this.menuKartlar,
            this.menuQuiz,
            this.menuKapisma,
            this.menuIstatistik,
            this.menuAyarlar});
            this.anaMenu.Location = new System.Drawing.Point(0, 31);
            this.anaMenu.Name = "anaMenu";
            this.anaMenu.AllowItemSelection = true;
            this.anaMenu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.anaMenu.Size = new System.Drawing.Size(220, 669);
            this.anaMenu.TabIndex = 1;
            this.anaMenu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            // 
            // menuSohbet
            // 
            this.menuSohbet.Name = "menuSohbet";
            this.menuSohbet.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuSohbet.Text = "Yapay Zeka Bot";
            // 
            // menuKelimeler
            // 
            this.menuKelimeler.Name = "menuKelimeler";
            this.menuKelimeler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuKelimeler.Text = "Kelimelerim";
            // 
            // menuKartlar
            // 
            this.menuKartlar.Name = "menuKartlar";
            this.menuKartlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuKartlar.Text = "Kartlar";
            // 
            // menuQuiz
            // 
            this.menuQuiz.Name = "menuQuiz";
            this.menuQuiz.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuQuiz.Text = "Quiz";
            // 
            // menuKapisma
            // 
            this.menuKapisma.Name = "menuKapisma";
            this.menuKapisma.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuKapisma.Text = "Botla Kapış";
            // 
            // menuIstatistik
            // 
            this.menuIstatistik.Name = "menuIstatistik";
            this.menuIstatistik.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuIstatistik.Text = "İstatistik";
            // 
            // menuAyarlar
            // 
            this.menuAyarlar.Name = "menuAyarlar";
            this.menuAyarlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuAyarlar.Text = "Ayarlar";
            // 
            // baslikCubugu
            // 
            this.baslikCubugu.FluentDesignForm = this;
            this.baslikCubugu.Location = new System.Drawing.Point(0, 0);
            this.baslikCubugu.Manager = this.formYoneticisi;
            this.baslikCubugu.Name = "baslikCubugu";
            this.baslikCubugu.Size = new System.Drawing.Size(1100, 31);
            this.baslikCubugu.TabIndex = 2;
            this.baslikCubugu.TabStop = false;
            // 
            // formYoneticisi
            // 
            this.formYoneticisi.Form = this;
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.ControlContainer = this.icerikAlani;
            this.Controls.Add(this.icerikAlani);
            this.Controls.Add(this.anaMenu);
            this.Controls.Add(this.baslikCubugu);
            this.FluentDesignFormControl = this.baslikCubugu;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "AnaForm";
            this.NavigationControl = this.anaMenu;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Wordlet";
            ((System.ComponentModel.ISupportInitialize)(this.anaMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.formYoneticisi)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer icerikAlani;
        private DevExpress.XtraBars.Navigation.AccordionControl anaMenu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuSohbet;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuKelimeler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuKartlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuQuiz;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuKapisma;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuIstatistik;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuAyarlar;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager formYoneticisi;
    }
}
