
using System.Windows.Forms;

namespace Client.Forms
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.klijentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.unesiKlijentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pretragaKlijenataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.izmenaKlijentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.komponentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dodajKomponentuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.racunarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dodajRacunarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pretragaRacunaraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.izmeniRacunarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.obrisiRacunarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.racunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dodajRacunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pictureBox1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 40);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(908, 655);
            this.pnlMain.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(908, 655);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.klijentToolStripMenuItem,
            this.komponentaToolStripMenuItem,
            this.racunarToolStripMenuItem,
            this.racunToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(908, 40);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // klijentToolStripMenuItem
            // 
            this.klijentToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.unesiKlijentaToolStripMenuItem,
            this.pretragaKlijenataToolStripMenuItem,
            this.izmenaKlijentaToolStripMenuItem});
            this.klijentToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.klijentToolStripMenuItem.Name = "klijentToolStripMenuItem";
            this.klijentToolStripMenuItem.Size = new System.Drawing.Size(104, 36);
            this.klijentToolStripMenuItem.Text = "Klijent";
            // 
            // unesiKlijentaToolStripMenuItem
            // 
            this.unesiKlijentaToolStripMenuItem.Name = "unesiKlijentaToolStripMenuItem";
            this.unesiKlijentaToolStripMenuItem.Size = new System.Drawing.Size(320, 40);
            this.unesiKlijentaToolStripMenuItem.Text = "Unos klijenta";
            this.unesiKlijentaToolStripMenuItem.Click += new System.EventHandler(this.unesiKlijentaToolStripMenuItem_Click);
            // 
            // pretragaKlijenataToolStripMenuItem
            // 
            this.pretragaKlijenataToolStripMenuItem.Name = "pretragaKlijenataToolStripMenuItem";
            this.pretragaKlijenataToolStripMenuItem.Size = new System.Drawing.Size(320, 40);
            this.pretragaKlijenataToolStripMenuItem.Text = "Pretraga klijenata";
            this.pretragaKlijenataToolStripMenuItem.Click += new System.EventHandler(this.pretragaKlijenataToolStripMenuItem_Click);
            // 
            // izmenaKlijentaToolStripMenuItem
            // 
            this.izmenaKlijentaToolStripMenuItem.Name = "izmenaKlijentaToolStripMenuItem";
            this.izmenaKlijentaToolStripMenuItem.Size = new System.Drawing.Size(320, 40);
            this.izmenaKlijentaToolStripMenuItem.Text = "Izmena klijenta";
            this.izmenaKlijentaToolStripMenuItem.Click += new System.EventHandler(this.izmenaKlijentaToolStripMenuItem_Click);
            // 
            // komponentaToolStripMenuItem
            // 
            this.komponentaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dodajKomponentuToolStripMenuItem});
            this.komponentaToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.komponentaToolStripMenuItem.Name = "komponentaToolStripMenuItem";
            this.komponentaToolStripMenuItem.Size = new System.Drawing.Size(178, 36);
            this.komponentaToolStripMenuItem.Text = "Komponenta";
            // 
            // dodajKomponentuToolStripMenuItem
            // 
            this.dodajKomponentuToolStripMenuItem.Name = "dodajKomponentuToolStripMenuItem";
            this.dodajKomponentuToolStripMenuItem.Size = new System.Drawing.Size(340, 40);
            this.dodajKomponentuToolStripMenuItem.Text = "Dodaj komponentu";
            this.dodajKomponentuToolStripMenuItem.Click += new System.EventHandler(this.dodajKomponentuToolStripMenuItem_Click);
            // 
            // racunarToolStripMenuItem
            // 
            this.racunarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dodajRacunarToolStripMenuItem,
            this.pretragaRacunaraToolStripMenuItem,
            this.izmeniRacunarToolStripMenuItem,
            this.obrisiRacunarToolStripMenuItem});
            this.racunarToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.racunarToolStripMenuItem.Name = "racunarToolStripMenuItem";
            this.racunarToolStripMenuItem.Size = new System.Drawing.Size(124, 36);
            this.racunarToolStripMenuItem.Text = "Računar";
            // 
            // dodajRacunarToolStripMenuItem
            // 
            this.dodajRacunarToolStripMenuItem.Name = "dodajRacunarToolStripMenuItem";
            this.dodajRacunarToolStripMenuItem.Size = new System.Drawing.Size(324, 40);
            this.dodajRacunarToolStripMenuItem.Text = "Dodaj računar";
            this.dodajRacunarToolStripMenuItem.Click += new System.EventHandler(this.dodajRacunarToolStripMenuItem_Click);
            // 
            // pretragaRacunaraToolStripMenuItem
            // 
            this.pretragaRacunaraToolStripMenuItem.Name = "pretragaRacunaraToolStripMenuItem";
            this.pretragaRacunaraToolStripMenuItem.Size = new System.Drawing.Size(324, 40);
            this.pretragaRacunaraToolStripMenuItem.Text = "Pretraga računara";
            this.pretragaRacunaraToolStripMenuItem.Click += new System.EventHandler(this.pretragaRacunaraToolStripMenuItem_Click);
            // 
            // izmeniRacunarToolStripMenuItem
            // 
            this.izmeniRacunarToolStripMenuItem.Name = "izmeniRacunarToolStripMenuItem";
            this.izmeniRacunarToolStripMenuItem.Size = new System.Drawing.Size(324, 40);
            this.izmeniRacunarToolStripMenuItem.Text = "Izmeni računar";
            this.izmeniRacunarToolStripMenuItem.Click += new System.EventHandler(this.izmeniRacunarToolStripMenuItem_Click);
            // 
            // obrisiRacunarToolStripMenuItem
            // 
            this.obrisiRacunarToolStripMenuItem.Name = "obrisiRacunarToolStripMenuItem";
            this.obrisiRacunarToolStripMenuItem.Size = new System.Drawing.Size(324, 40);
            this.obrisiRacunarToolStripMenuItem.Text = "Obriši računar";
            this.obrisiRacunarToolStripMenuItem.Click += new System.EventHandler(this.obrisiRacunarToolStripMenuItem_Click);
            // 
            // racunToolStripMenuItem
            // 
            this.racunToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dodajRacunToolStripMenuItem});
            this.racunToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.racunToolStripMenuItem.Name = "racunToolStripMenuItem";
            this.racunToolStripMenuItem.Size = new System.Drawing.Size(101, 36);
            this.racunToolStripMenuItem.Text = "Račun";
            // 
            // dodajRacunToolStripMenuItem
            // 
            this.dodajRacunToolStripMenuItem.Name = "dodajRacunToolStripMenuItem";
            this.dodajRacunToolStripMenuItem.Size = new System.Drawing.Size(258, 40);
            this.dodajRacunToolStripMenuItem.Text = "Dodaj račun";
            this.dodajRacunToolStripMenuItem.Click += new System.EventHandler(this.dodajRacunToolStripMenuItem_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(908, 695);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "FrmMain";
            this.Text = "Računari";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmMain_FormClosed);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlMain;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem klijentToolStripMenuItem;
        private ToolStripMenuItem unesiKlijentaToolStripMenuItem;
        private ToolStripMenuItem pretragaKlijenataToolStripMenuItem;
        private ToolStripMenuItem izmenaKlijentaToolStripMenuItem;
        private ToolStripMenuItem komponentaToolStripMenuItem;
        private ToolStripMenuItem dodajKomponentuToolStripMenuItem;
        private ToolStripMenuItem racunarToolStripMenuItem;
        private ToolStripMenuItem dodajRacunarToolStripMenuItem;
        private ToolStripMenuItem izmeniRacunarToolStripMenuItem;
        private ToolStripMenuItem obrisiRacunarToolStripMenuItem;
        private ToolStripMenuItem pretragaRacunaraToolStripMenuItem;
        private ToolStripMenuItem racunToolStripMenuItem;
        private ToolStripMenuItem dodajRacunToolStripMenuItem;
        private PictureBox pictureBox1;
    }
}