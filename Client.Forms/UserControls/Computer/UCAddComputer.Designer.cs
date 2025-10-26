using System.Windows.Forms;

namespace Client.Forms.UserControls.Computer
{
    partial class UCAddComputer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCAddComputer));
            this.cbComputerMark = new System.Windows.Forms.ComboBox();
            this.txtComputerName = new System.Windows.Forms.TextBox();
            this.txtComputerDescription = new System.Windows.Forms.TextBox();
            this.txtComputerPrice = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAddComputer = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cbComponentType = new System.Windows.Forms.ComboBox();
            this.dgvComponents = new System.Windows.Forms.DataGridView();
            this.vrstaKomponenteDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.opisDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.komponentaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnAddComponent = new System.Windows.Forms.Button();
            this.btnFindComponents = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.komponentaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // cbComputerMark
            // 
            this.cbComputerMark.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbComputerMark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbComputerMark.FormattingEnabled = true;
            this.cbComputerMark.Location = new System.Drawing.Point(322, 37);
            this.cbComputerMark.Name = "cbComputerMark";
            this.cbComputerMark.Size = new System.Drawing.Size(294, 33);
            this.cbComputerMark.TabIndex = 0;
            // 
            // txtComputerName
            // 
            this.txtComputerName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtComputerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerName.Location = new System.Drawing.Point(322, 87);
            this.txtComputerName.Name = "txtComputerName";
            this.txtComputerName.Size = new System.Drawing.Size(294, 30);
            this.txtComputerName.TabIndex = 1;
            // 
            // txtComputerDescription
            // 
            this.txtComputerDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtComputerDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerDescription.Location = new System.Drawing.Point(322, 135);
            this.txtComputerDescription.Name = "txtComputerDescription";
            this.txtComputerDescription.Size = new System.Drawing.Size(294, 30);
            this.txtComputerDescription.TabIndex = 2;
            // 
            // txtComputerPrice
            // 
            this.txtComputerPrice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtComputerPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComputerPrice.Location = new System.Drawing.Point(322, 183);
            this.txtComputerPrice.Name = "txtComputerPrice";
            this.txtComputerPrice.Size = new System.Drawing.Size(294, 30);
            this.txtComputerPrice.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Marka računara";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(32, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Naziv";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Opis";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(32, 188);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Cena";
            // 
            // btnAddComputer
            // 
            this.btnAddComputer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnAddComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddComputer.Location = new System.Drawing.Point(686, 506);
            this.btnAddComputer.Name = "btnAddComputer";
            this.btnAddComputer.Size = new System.Drawing.Size(260, 45);
            this.btnAddComputer.TabIndex = 8;
            this.btnAddComputer.Text = "Dodaj računar";
            this.btnAddComputer.UseVisualStyleBackColor = true;
            this.btnAddComputer.Click += new System.EventHandler(this.btnAddComputer_Click);
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(32, 271);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 25);
            this.label5.TabIndex = 10;
            this.label5.Text = "Vrsta komponente";
            // 
            // cbComponentType
            // 
            this.cbComponentType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbComponentType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbComponentType.FormattingEnabled = true;
            this.cbComponentType.Location = new System.Drawing.Point(322, 263);
            this.cbComponentType.Name = "cbComponentType";
            this.cbComponentType.Size = new System.Drawing.Size(294, 33);
            this.cbComponentType.TabIndex = 9;
            // 
            // dgvComponents
            // 
            this.dgvComponents.AllowUserToAddRows = false;
            this.dgvComponents.AllowUserToDeleteRows = false;
            this.dgvComponents.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dgvComponents.AutoGenerateColumns = false;
            this.dgvComponents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComponents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.vrstaKomponenteDataGridViewTextBoxColumn,
            this.opisDataGridViewTextBoxColumn});
            this.dgvComponents.DataSource = this.komponentaBindingSource;
            this.dgvComponents.Location = new System.Drawing.Point(37, 332);
            this.dgvComponents.Name = "dgvComponents";
            this.dgvComponents.ReadOnly = true;
            this.dgvComponents.RowHeadersWidth = 51;
            this.dgvComponents.RowTemplate.Height = 24;
            this.dgvComponents.Size = new System.Drawing.Size(1000, 150);
            this.dgvComponents.TabIndex = 11;
            // 
            // vrstaKomponenteDataGridViewTextBoxColumn
            // 
            this.vrstaKomponenteDataGridViewTextBoxColumn.DataPropertyName = "VrstaKomponente";
            this.vrstaKomponenteDataGridViewTextBoxColumn.HeaderText = "Vrsta Komponente";
            this.vrstaKomponenteDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.vrstaKomponenteDataGridViewTextBoxColumn.Name = "vrstaKomponenteDataGridViewTextBoxColumn";
            this.vrstaKomponenteDataGridViewTextBoxColumn.ReadOnly = true;
            this.vrstaKomponenteDataGridViewTextBoxColumn.Width = 120;
            // 
            // opisDataGridViewTextBoxColumn
            // 
            this.opisDataGridViewTextBoxColumn.DataPropertyName = "Opis";
            this.opisDataGridViewTextBoxColumn.HeaderText = "Opis";
            this.opisDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.opisDataGridViewTextBoxColumn.Name = "opisDataGridViewTextBoxColumn";
            this.opisDataGridViewTextBoxColumn.ReadOnly = true;
            this.opisDataGridViewTextBoxColumn.Width = 500;
            // 
            // komponentaBindingSource
            // 
            this.komponentaBindingSource.DataSource = typeof(Common.Domain.Komponenta);
            // 
            // btnAddComponent
            // 
            this.btnAddComponent.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnAddComponent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddComponent.Location = new System.Drawing.Point(37, 506);
            this.btnAddComponent.Name = "btnAddComponent";
            this.btnAddComponent.Size = new System.Drawing.Size(260, 45);
            this.btnAddComponent.TabIndex = 12;
            this.btnAddComponent.Text = "Dodaj komponentu";
            this.btnAddComponent.UseVisualStyleBackColor = true;
            this.btnAddComponent.Click += new System.EventHandler(this.btnAddComponent_Click);
            // 
            // btnFindComponents
            // 
            this.btnFindComponents.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnFindComponents.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindComponents.Location = new System.Drawing.Point(686, 261);
            this.btnFindComponents.Name = "btnFindComponents";
            this.btnFindComponents.Size = new System.Drawing.Size(260, 45);
            this.btnFindComponents.TabIndex = 13;
            this.btnFindComponents.Text = "Nađi komponente";
            this.btnFindComponents.UseVisualStyleBackColor = true;
            this.btnFindComponents.Click += new System.EventHandler(this.btnFindComponents_Click);
            // 
            // UCAddComputer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.btnFindComponents);
            this.Controls.Add(this.btnAddComponent);
            this.Controls.Add(this.dgvComponents);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbComponentType);
            this.Controls.Add(this.btnAddComputer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtComputerPrice);
            this.Controls.Add(this.txtComputerDescription);
            this.Controls.Add(this.txtComputerName);
            this.Controls.Add(this.cbComputerMark);
            this.DoubleBuffered = true;
            this.Name = "UCAddComputer";
            this.Size = new System.Drawing.Size(1500, 590);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.komponentaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbComputerMark;
        private System.Windows.Forms.TextBox txtComputerName;
        private System.Windows.Forms.TextBox txtComputerDescription;
        private System.Windows.Forms.TextBox txtComputerPrice;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAddComputer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbComponentType;
        private System.Windows.Forms.DataGridView dgvComponents;
        private System.Windows.Forms.Button btnAddComponent;
        private System.Windows.Forms.BindingSource komponentaBindingSource;
        private Button btnFindComponents;
        private DataGridViewTextBoxColumn vrstaKomponenteDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn opisDataGridViewTextBoxColumn;

        public ComboBox CbComponentType { get => cbComponentType; set => cbComponentType = value; }
        public DataGridView DgvComponents { get => dgvComponents; set => dgvComponents = value; }
        public Button BtnAddComponent { get => btnAddComponent; set => btnAddComponent = value; }
        public BindingSource KomponentaBindingSource { get => komponentaBindingSource; set => komponentaBindingSource = value; }
        public DataGridViewTextBoxColumn VrstaKomponenteDataGridViewTextBoxColumn { get => vrstaKomponenteDataGridViewTextBoxColumn; set => vrstaKomponenteDataGridViewTextBoxColumn = value; }
        public DataGridViewTextBoxColumn OpisDataGridViewTextBoxColumn { get => opisDataGridViewTextBoxColumn; set => opisDataGridViewTextBoxColumn = value; }
        public Button BtnAddComputer { get => btnAddComputer; set => btnAddComputer = value; }
        public ComboBox CbComputerMark { get => cbComputerMark; set => cbComputerMark = value; }
        public TextBox TxtComputerName { get => txtComputerName; set => txtComputerName = value; }
        public TextBox TxtComputerDescription { get => txtComputerDescription; set => txtComputerDescription = value; }
        public TextBox TxtComputerPrice { get => txtComputerPrice; set => txtComputerPrice = value; }
        public Button BtnFindComponents { get => btnFindComponents; set => btnFindComponents = value; }
    }
}
