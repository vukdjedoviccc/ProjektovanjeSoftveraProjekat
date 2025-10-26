using System.Windows.Forms;

namespace Client.Forms.UserControls.Computer
{
    partial class UCFindComputers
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCFindComputers));
            this.cbComputerMark = new System.Windows.Forms.ComboBox();
            this.btnFindComputers = new System.Windows.Forms.Button();
            this.dgvComputers = new System.Windows.Forms.DataGridView();
            this.markaRacunaraDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nazivRacunaraDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.opisDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cenaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.racunarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnLoadComputer = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.rtbGraphicCard = new System.Windows.Forms.RichTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.rtbHardDrive = new System.Windows.Forms.RichTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.rtbMemory = new System.Windows.Forms.RichTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.rtbProcessor = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.rtbScreen = new System.Windows.Forms.RichTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtComputerMark = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtComputerPrice = new System.Windows.Forms.TextBox();
            this.txtComputerDescription = new System.Windows.Forms.TextBox();
            this.txtComputerName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.racunarBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbComputerMark
            // 
            this.cbComputerMark.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbComputerMark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbComputerMark.FormattingEnabled = true;
            this.cbComputerMark.Location = new System.Drawing.Point(50, 175);
            this.cbComputerMark.Name = "cbComputerMark";
            this.cbComputerMark.Size = new System.Drawing.Size(297, 33);
            this.cbComputerMark.TabIndex = 0;
            // 
            // btnFindComputers
            // 
            this.btnFindComputers.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnFindComputers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindComputers.Location = new System.Drawing.Point(390, 175);
            this.btnFindComputers.Name = "btnFindComputers";
            this.btnFindComputers.Size = new System.Drawing.Size(243, 33);
            this.btnFindComputers.TabIndex = 1;
            this.btnFindComputers.Text = "Pronađi računare";
            this.btnFindComputers.UseVisualStyleBackColor = true;
            this.btnFindComputers.Click += new System.EventHandler(this.btnFindComputers_Click);
            // 
            // dgvComputers
            // 
            this.dgvComputers.AllowUserToAddRows = false;
            this.dgvComputers.AllowUserToDeleteRows = false;
            this.dgvComputers.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dgvComputers.AutoGenerateColumns = false;
            this.dgvComputers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComputers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.markaRacunaraDataGridViewTextBoxColumn,
            this.nazivRacunaraDataGridViewTextBoxColumn,
            this.opisDataGridViewTextBoxColumn,
            this.cenaDataGridViewTextBoxColumn});
            this.dgvComputers.DataSource = this.racunarBindingSource;
            this.dgvComputers.Location = new System.Drawing.Point(50, 253);
            this.dgvComputers.Name = "dgvComputers";
            this.dgvComputers.ReadOnly = true;
            this.dgvComputers.RowHeadersWidth = 51;
            this.dgvComputers.RowTemplate.Height = 24;
            this.dgvComputers.Size = new System.Drawing.Size(839, 150);
            this.dgvComputers.TabIndex = 2;
            // 
            // markaRacunaraDataGridViewTextBoxColumn
            // 
            this.markaRacunaraDataGridViewTextBoxColumn.DataPropertyName = "MarkaRacunara";
            this.markaRacunaraDataGridViewTextBoxColumn.HeaderText = "Marka Računara";
            this.markaRacunaraDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.markaRacunaraDataGridViewTextBoxColumn.Name = "markaRacunaraDataGridViewTextBoxColumn";
            this.markaRacunaraDataGridViewTextBoxColumn.ReadOnly = true;
            this.markaRacunaraDataGridViewTextBoxColumn.Width = 125;
            // 
            // nazivRacunaraDataGridViewTextBoxColumn
            // 
            this.nazivRacunaraDataGridViewTextBoxColumn.DataPropertyName = "NazivRacunara";
            this.nazivRacunaraDataGridViewTextBoxColumn.HeaderText = "Naziv Računara";
            this.nazivRacunaraDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nazivRacunaraDataGridViewTextBoxColumn.Name = "nazivRacunaraDataGridViewTextBoxColumn";
            this.nazivRacunaraDataGridViewTextBoxColumn.ReadOnly = true;
            this.nazivRacunaraDataGridViewTextBoxColumn.Width = 125;
            // 
            // opisDataGridViewTextBoxColumn
            // 
            this.opisDataGridViewTextBoxColumn.DataPropertyName = "Opis";
            this.opisDataGridViewTextBoxColumn.HeaderText = "Opis";
            this.opisDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.opisDataGridViewTextBoxColumn.Name = "opisDataGridViewTextBoxColumn";
            this.opisDataGridViewTextBoxColumn.ReadOnly = true;
            this.opisDataGridViewTextBoxColumn.Width = 200;
            // 
            // cenaDataGridViewTextBoxColumn
            // 
            this.cenaDataGridViewTextBoxColumn.DataPropertyName = "Cena";
            this.cenaDataGridViewTextBoxColumn.HeaderText = "Cena";
            this.cenaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.cenaDataGridViewTextBoxColumn.Name = "cenaDataGridViewTextBoxColumn";
            this.cenaDataGridViewTextBoxColumn.ReadOnly = true;
            this.cenaDataGridViewTextBoxColumn.Width = 125;
            // 
            // racunarBindingSource
            // 
            this.racunarBindingSource.DataSource = typeof(Common.Domain.Racunar);
            // 
            // btnLoadComputer
            // 
            this.btnLoadComputer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnLoadComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadComputer.Location = new System.Drawing.Point(50, 445);
            this.btnLoadComputer.Name = "btnLoadComputer";
            this.btnLoadComputer.Size = new System.Drawing.Size(243, 39);
            this.btnLoadComputer.TabIndex = 3;
            this.btnLoadComputer.Text = "Učitaj računar";
            this.btnLoadComputer.UseVisualStyleBackColor = true;
            this.btnLoadComputer.Click += new System.EventHandler(this.btnLoadComputer_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.rtbGraphicCard);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.rtbHardDrive);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.rtbMemory);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.rtbProcessor);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.rtbScreen);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtComputerMark);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtComputerPrice);
            this.panel1.Controls.Add(this.txtComputerDescription);
            this.panel1.Controls.Add(this.txtComputerName);
            this.panel1.Location = new System.Drawing.Point(1136, 175);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(666, 752);
            this.panel1.TabIndex = 4;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(286, 12);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(148, 38);
            this.label11.TabIndex = 31;
            this.label11.Text = "Računar";
            // 
            // rtbGraphicCard
            // 
            this.rtbGraphicCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rtbGraphicCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbGraphicCard.Location = new System.Drawing.Point(293, 648);
            this.rtbGraphicCard.Name = "rtbGraphicCard";
            this.rtbGraphicCard.ReadOnly = true;
            this.rtbGraphicCard.Size = new System.Drawing.Size(296, 70);
            this.rtbGraphicCard.TabIndex = 30;
            this.rtbGraphicCard.Text = "";
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(53, 693);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(162, 25);
            this.label10.TabIndex = 29;
            this.label10.Text = "Grafička kartica";
            // 
            // rtbHardDrive
            // 
            this.rtbHardDrive.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rtbHardDrive.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbHardDrive.Location = new System.Drawing.Point(293, 555);
            this.rtbHardDrive.Name = "rtbHardDrive";
            this.rtbHardDrive.ReadOnly = true;
            this.rtbHardDrive.Size = new System.Drawing.Size(296, 70);
            this.rtbHardDrive.TabIndex = 28;
            this.rtbHardDrive.Text = "";
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(53, 600);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(103, 25);
            this.label9.TabIndex = 27;
            this.label9.Text = "Hard disk";
            // 
            // rtbMemory
            // 
            this.rtbMemory.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rtbMemory.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbMemory.Location = new System.Drawing.Point(293, 462);
            this.rtbMemory.Name = "rtbMemory";
            this.rtbMemory.ReadOnly = true;
            this.rtbMemory.Size = new System.Drawing.Size(296, 70);
            this.rtbMemory.TabIndex = 26;
            this.rtbMemory.Text = "";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(53, 507);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 25);
            this.label8.TabIndex = 25;
            this.label8.Text = "Memorija";
            // 
            // rtbProcessor
            // 
            this.rtbProcessor.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rtbProcessor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbProcessor.Location = new System.Drawing.Point(293, 369);
            this.rtbProcessor.Name = "rtbProcessor";
            this.rtbProcessor.ReadOnly = true;
            this.rtbProcessor.Size = new System.Drawing.Size(296, 70);
            this.rtbProcessor.TabIndex = 24;
            this.rtbProcessor.Text = "";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(53, 414);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 25);
            this.label6.TabIndex = 23;
            this.label6.Text = "Procesor";
            // 
            // rtbScreen
            // 
            this.rtbScreen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rtbScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbScreen.Location = new System.Drawing.Point(293, 276);
            this.rtbScreen.Name = "rtbScreen";
            this.rtbScreen.ReadOnly = true;
            this.rtbScreen.Size = new System.Drawing.Size(296, 70);
            this.rtbScreen.TabIndex = 22;
            this.rtbScreen.Text = "";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(49, 321);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 25);
            this.label5.TabIndex = 21;
            this.label5.Text = "Ekran";
            // 
            // txtComputerMark
            // 
            this.txtComputerMark.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerMark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerMark.Location = new System.Drawing.Point(295, 67);
            this.txtComputerMark.Name = "txtComputerMark";
            this.txtComputerMark.ReadOnly = true;
            this.txtComputerMark.Size = new System.Drawing.Size(294, 30);
            this.txtComputerMark.TabIndex = 16;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(49, 235);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 25);
            this.label4.TabIndex = 15;
            this.label4.Text = "Cena";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(49, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 25);
            this.label3.TabIndex = 14;
            this.label3.Text = "Opis";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(49, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 25);
            this.label2.TabIndex = 13;
            this.label2.Text = "Naziv";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(49, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Marka računara";
            // 
            // txtComputerPrice
            // 
            this.txtComputerPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerPrice.Location = new System.Drawing.Point(293, 230);
            this.txtComputerPrice.Name = "txtComputerPrice";
            this.txtComputerPrice.ReadOnly = true;
            this.txtComputerPrice.Size = new System.Drawing.Size(294, 30);
            this.txtComputerPrice.TabIndex = 11;
            // 
            // txtComputerDescription
            // 
            this.txtComputerDescription.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerDescription.Location = new System.Drawing.Point(295, 163);
            this.txtComputerDescription.Multiline = true;
            this.txtComputerDescription.Name = "txtComputerDescription";
            this.txtComputerDescription.ReadOnly = true;
            this.txtComputerDescription.Size = new System.Drawing.Size(294, 61);
            this.txtComputerDescription.TabIndex = 10;
            // 
            // txtComputerName
            // 
            this.txtComputerName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerName.Location = new System.Drawing.Point(295, 115);
            this.txtComputerName.Name = "txtComputerName";
            this.txtComputerName.ReadOnly = true;
            this.txtComputerName.Size = new System.Drawing.Size(294, 30);
            this.txtComputerName.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(45, 137);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(163, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "Marka računara";
            // 
            // UCFindComputers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnLoadComputer);
            this.Controls.Add(this.dgvComputers);
            this.Controls.Add(this.btnFindComputers);
            this.Controls.Add(this.cbComputerMark);
            this.DoubleBuffered = true;
            this.Name = "UCFindComputers";
            this.Size = new System.Drawing.Size(1867, 1068);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.racunarBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbComputerMark;
        private System.Windows.Forms.Button btnFindComputers;
        private System.Windows.Forms.DataGridView dgvComputers;
        private System.Windows.Forms.Button btnLoadComputer;
        private System.Windows.Forms.TextBox txtComputerMark;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtComputerPrice;
        private System.Windows.Forms.TextBox txtComputerDescription;
        private System.Windows.Forms.TextBox txtComputerName;
        private System.Windows.Forms.RichTextBox rtbScreen;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private RichTextBox rtbGraphicCard;
        private Label label10;
        private RichTextBox rtbHardDrive;
        private Label label9;
        private RichTextBox rtbMemory;
        private Label label8;
        private RichTextBox rtbProcessor;
        private Label label6;
        private BindingSource racunarBindingSource;
        private Label label11;
        private DataGridViewTextBoxColumn markaRacunaraDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nazivRacunaraDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn opisDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cenaDataGridViewTextBoxColumn;

        public TextBox TxtComputerPrice { get => txtComputerPrice; set => txtComputerPrice = value; }
        public TextBox TxtComputerDescription { get => txtComputerDescription; set => txtComputerDescription = value; }
        public TextBox TxtComputerName { get => txtComputerName; set => txtComputerName = value; }
        public RichTextBox RtbScreen { get => rtbScreen; set => rtbScreen = value; }
        public ComboBox CbComputerMark { get => cbComputerMark; set => cbComputerMark = value; }
        public Button BtnFindComputers { get => btnFindComputers; set => btnFindComputers = value; }
        public DataGridView DgvComputers { get => dgvComputers; set => dgvComputers = value; }
        public Button BtnLoadComputer { get => btnLoadComputer; set => btnLoadComputer = value; }
        public TextBox TxtComputerMark { get => txtComputerMark; set => txtComputerMark = value; }
        public RichTextBox RtbProcessor { get => rtbProcessor; set => rtbProcessor = value; }
        public RichTextBox RtbMemory { get => rtbMemory; set => rtbMemory = value; }
        public RichTextBox RtbHardDrive { get => rtbHardDrive; set => rtbHardDrive = value; }
        public RichTextBox RtbGraphicCard { get => rtbGraphicCard; set => rtbGraphicCard = value; }
    }
}
