using System.Windows.Forms;

namespace Client.Forms.UserControls.Computer
{
    partial class UCDeleteComputer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCDeleteComputer));
            this.label7 = new System.Windows.Forms.Label();
            this.btnLoadComputer = new System.Windows.Forms.Button();
            this.btnFindComputers = new System.Windows.Forms.Button();
            this.cbComputerMark = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDeleteComputer = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtComputerMark = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtComputerPrice = new System.Windows.Forms.TextBox();
            this.txtComputerDescription = new System.Windows.Forms.TextBox();
            this.txtComputerName = new System.Windows.Forms.TextBox();
            this.dgvComputers = new System.Windows.Forms.DataGridView();
            this.racunarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.markaRacunaraDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nazivRacunaraDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.opisDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cenaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.racunarBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(27, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(163, 25);
            this.label7.TabIndex = 19;
            this.label7.Text = "Marka računara";
            // 
            // btnLoadComputer
            // 
            this.btnLoadComputer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnLoadComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadComputer.Location = new System.Drawing.Point(30, 300);
            this.btnLoadComputer.Name = "btnLoadComputer";
            this.btnLoadComputer.Size = new System.Drawing.Size(231, 36);
            this.btnLoadComputer.TabIndex = 17;
            this.btnLoadComputer.Text = "Učitaj računar";
            this.btnLoadComputer.UseVisualStyleBackColor = true;
            this.btnLoadComputer.Click += new System.EventHandler(this.btnLoadComputer_Click);
            // 
            // btnFindComputers
            // 
            this.btnFindComputers.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnFindComputers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindComputers.Location = new System.Drawing.Point(376, 46);
            this.btnFindComputers.Name = "btnFindComputers";
            this.btnFindComputers.Size = new System.Drawing.Size(231, 37);
            this.btnFindComputers.TabIndex = 15;
            this.btnFindComputers.Text = "Pronađi računare";
            this.btnFindComputers.UseVisualStyleBackColor = true;
            this.btnFindComputers.Click += new System.EventHandler(this.btnFindComputers_Click);
            // 
            // cbComputerMark
            // 
            this.cbComputerMark.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbComputerMark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbComputerMark.FormattingEnabled = true;
            this.cbComputerMark.Location = new System.Drawing.Point(30, 50);
            this.cbComputerMark.Name = "cbComputerMark";
            this.cbComputerMark.Size = new System.Drawing.Size(297, 33);
            this.cbComputerMark.TabIndex = 14;
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.btnDeleteComputer);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txtComputerMark);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtComputerPrice);
            this.panel1.Controls.Add(this.txtComputerDescription);
            this.panel1.Controls.Add(this.txtComputerName);
            this.panel1.Location = new System.Drawing.Point(1379, 85);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(574, 324);
            this.panel1.TabIndex = 20;
            // 
            // btnDeleteComputer
            // 
            this.btnDeleteComputer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteComputer.Location = new System.Drawing.Point(243, 255);
            this.btnDeleteComputer.Name = "btnDeleteComputer";
            this.btnDeleteComputer.Size = new System.Drawing.Size(294, 35);
            this.btnDeleteComputer.TabIndex = 31;
            this.btnDeleteComputer.Text = "Obriši računar";
            this.btnDeleteComputer.UseVisualStyleBackColor = true;
            this.btnDeleteComputer.Click += new System.EventHandler(this.btnDeleteComputer_Click);
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(150, 376);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 16);
            this.label10.TabIndex = 29;
            this.label10.Text = "Graficka kartica";
            // 
            // txtComputerMark
            // 
            this.txtComputerMark.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerMark.Enabled = false;
            this.txtComputerMark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerMark.Location = new System.Drawing.Point(243, 64);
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
            this.label4.Location = new System.Drawing.Point(31, 207);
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
            this.label3.Location = new System.Drawing.Point(31, 161);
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
            this.label2.Location = new System.Drawing.Point(31, 115);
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
            this.label1.Location = new System.Drawing.Point(31, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Marka računara";
            // 
            // txtComputerPrice
            // 
            this.txtComputerPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerPrice.Enabled = false;
            this.txtComputerPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerPrice.Location = new System.Drawing.Point(243, 202);
            this.txtComputerPrice.Name = "txtComputerPrice";
            this.txtComputerPrice.ReadOnly = true;
            this.txtComputerPrice.Size = new System.Drawing.Size(294, 30);
            this.txtComputerPrice.TabIndex = 11;
            // 
            // txtComputerDescription
            // 
            this.txtComputerDescription.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerDescription.Enabled = false;
            this.txtComputerDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerDescription.Location = new System.Drawing.Point(243, 156);
            this.txtComputerDescription.Name = "txtComputerDescription";
            this.txtComputerDescription.ReadOnly = true;
            this.txtComputerDescription.Size = new System.Drawing.Size(294, 30);
            this.txtComputerDescription.TabIndex = 10;
            // 
            // txtComputerName
            // 
            this.txtComputerName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtComputerName.Enabled = false;
            this.txtComputerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerName.Location = new System.Drawing.Point(243, 110);
            this.txtComputerName.Name = "txtComputerName";
            this.txtComputerName.ReadOnly = true;
            this.txtComputerName.Size = new System.Drawing.Size(294, 30);
            this.txtComputerName.TabIndex = 9;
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
            this.dgvComputers.Location = new System.Drawing.Point(30, 109);
            this.dgvComputers.Name = "dgvComputers";
            this.dgvComputers.ReadOnly = true;
            this.dgvComputers.RowHeadersWidth = 51;
            this.dgvComputers.RowTemplate.Height = 24;
            this.dgvComputers.Size = new System.Drawing.Size(839, 150);
            this.dgvComputers.TabIndex = 21;
            // 
            // racunarBindingSource
            // 
            this.racunarBindingSource.DataSource = typeof(Common.Domain.Racunar);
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
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(236, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(153, 39);
            this.label5.TabIndex = 32;
            this.label5.Text = "Računar";
            // 
            // UCDeleteComputer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.dgvComputers);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnLoadComputer);
            this.Controls.Add(this.btnFindComputers);
            this.Controls.Add(this.cbComputerMark);
            this.DoubleBuffered = true;
            this.Name = "UCDeleteComputer";
            this.Size = new System.Drawing.Size(1988, 543);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.racunarBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnLoadComputer;
        private System.Windows.Forms.Button btnFindComputers;
        private System.Windows.Forms.ComboBox cbComputerMark;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDeleteComputer;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtComputerMark;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtComputerPrice;
        private System.Windows.Forms.TextBox txtComputerDescription;
        private System.Windows.Forms.TextBox txtComputerName;
        private DataGridView dgvComputers;
        private BindingSource racunarBindingSource;
        private DataGridViewTextBoxColumn markaRacunaraDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nazivRacunaraDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn opisDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cenaDataGridViewTextBoxColumn;
        private Label label5;

        public TextBox TxtComputerName { get => txtComputerName; set => txtComputerName = value; }
        public TextBox TxtComputerDescription { get => txtComputerDescription; set => txtComputerDescription = value; }
        public TextBox TxtComputerPrice { get => txtComputerPrice; set => txtComputerPrice = value; }
        public TextBox TxtComputerMark { get => txtComputerMark; set => txtComputerMark = value; }
        public Button BtnDeleteComputer { get => btnDeleteComputer; set => btnDeleteComputer = value; }
        public ComboBox CbComputerMark { get => cbComputerMark; set => cbComputerMark = value; }
        public Button BtnFindComputers { get => btnFindComputers; set => btnFindComputers = value; }
        public DataGridView DgvComputers { get => dgvComputers; set => dgvComputers = value; }
        public Button BtnLoadComputer { get => btnLoadComputer; set => btnLoadComputer = value; }
    }
}
