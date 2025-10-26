using System.Windows.Forms;

namespace Client.Forms.UserControls.Client
{
    partial class UCEditClient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCEditClient));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnEditClient = new System.Windows.Forms.Button();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtClientName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPIB = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLoadClient = new System.Windows.Forms.Button();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.btnSearchClients = new System.Windows.Forms.Button();
            this.txtClientNameSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.klijentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pIBDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nazivKlijentaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.brojTelefonaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.klijentBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btnEditClient);
            this.panel1.Controls.Add(this.txtPhoneNumber);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtEmail);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtClientName);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtPIB);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(1103, 92);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(428, 361);
            this.panel1.TabIndex = 11;
            // 
            // btnEditClient
            // 
            this.btnEditClient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEditClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditClient.Location = new System.Drawing.Point(126, 293);
            this.btnEditClient.Name = "btnEditClient";
            this.btnEditClient.Size = new System.Drawing.Size(181, 40);
            this.btnEditClient.TabIndex = 12;
            this.btnEditClient.Text = "Izmeni klijenta";
            this.btnEditClient.UseVisualStyleBackColor = true;
            this.btnEditClient.Click += new System.EventHandler(this.btnEditClient_Click);
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPhoneNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhoneNumber.Location = new System.Drawing.Point(180, 218);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(213, 30);
            this.txtPhoneNumber.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(14, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Broj telefona";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(180, 168);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(213, 30);
            this.txtEmail.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 25);
            this.label4.TabIndex = 6;
            this.label4.Text = "Email";
            // 
            // txtClientName
            // 
            this.txtClientName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtClientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClientName.Location = new System.Drawing.Point(180, 118);
            this.txtClientName.Name = "txtClientName";
            this.txtClientName.Size = new System.Drawing.Size(213, 30);
            this.txtClientName.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(14, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Naziv klijenta";
            // 
            // txtPIB
            // 
            this.txtPIB.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPIB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPIB.Location = new System.Drawing.Point(180, 68);
            this.txtPIB.Name = "txtPIB";
            this.txtPIB.Size = new System.Drawing.Size(213, 30);
            this.txtPIB.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "PIB";
            // 
            // btnLoadClient
            // 
            this.btnLoadClient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLoadClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadClient.Location = new System.Drawing.Point(213, 345);
            this.btnLoadClient.Name = "btnLoadClient";
            this.btnLoadClient.Size = new System.Drawing.Size(181, 40);
            this.btnLoadClient.TabIndex = 10;
            this.btnLoadClient.Text = "Učitaj klijenta";
            this.btnLoadClient.UseVisualStyleBackColor = true;
            this.btnLoadClient.Click += new System.EventHandler(this.btnLoadClient_Click);
            // 
            // dgvClients
            // 
            this.dgvClients.AllowUserToAddRows = false;
            this.dgvClients.AllowUserToDeleteRows = false;
            this.dgvClients.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvClients.AutoGenerateColumns = false;
            this.dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.pIBDataGridViewTextBoxColumn,
            this.nazivKlijentaDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.brojTelefonaDataGridViewTextBoxColumn});
            this.dgvClients.DataSource = this.klijentBindingSource;
            this.dgvClients.Location = new System.Drawing.Point(213, 167);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.ReadOnly = true;
            this.dgvClients.RowHeadersWidth = 51;
            this.dgvClients.RowTemplate.Height = 24;
            this.dgvClients.Size = new System.Drawing.Size(742, 150);
            this.dgvClients.TabIndex = 9;
            // 
            // btnSearchClients
            // 
            this.btnSearchClients.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSearchClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchClients.Location = new System.Drawing.Point(811, 92);
            this.btnSearchClients.Name = "btnSearchClients";
            this.btnSearchClients.Size = new System.Drawing.Size(144, 35);
            this.btnSearchClients.TabIndex = 8;
            this.btnSearchClients.Text = "Pretraga";
            this.btnSearchClients.UseVisualStyleBackColor = true;
            this.btnSearchClients.Click += new System.EventHandler(this.btnSearchClients_Click);
            // 
            // txtClientNameSearch
            // 
            this.txtClientNameSearch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtClientNameSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClientNameSearch.Location = new System.Drawing.Point(402, 97);
            this.txtClientNameSearch.Name = "txtClientNameSearch";
            this.txtClientNameSearch.Size = new System.Drawing.Size(222, 30);
            this.txtClientNameSearch.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(208, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Naziv klijenta";
            // 
            // klijentBindingSource
            // 
            this.klijentBindingSource.DataSource = typeof(Common.Domain.Klijent);
            // 
            // pIBDataGridViewTextBoxColumn
            // 
            this.pIBDataGridViewTextBoxColumn.DataPropertyName = "PIB";
            this.pIBDataGridViewTextBoxColumn.HeaderText = "PIB";
            this.pIBDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.pIBDataGridViewTextBoxColumn.Name = "pIBDataGridViewTextBoxColumn";
            this.pIBDataGridViewTextBoxColumn.ReadOnly = true;
            this.pIBDataGridViewTextBoxColumn.Width = 110;
            // 
            // nazivKlijentaDataGridViewTextBoxColumn
            // 
            this.nazivKlijentaDataGridViewTextBoxColumn.DataPropertyName = "NazivKlijenta";
            this.nazivKlijentaDataGridViewTextBoxColumn.HeaderText = "Naziv Klijenta";
            this.nazivKlijentaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nazivKlijentaDataGridViewTextBoxColumn.Name = "nazivKlijentaDataGridViewTextBoxColumn";
            this.nazivKlijentaDataGridViewTextBoxColumn.ReadOnly = true;
            this.nazivKlijentaDataGridViewTextBoxColumn.Width = 125;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "Email";
            this.emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            this.emailDataGridViewTextBoxColumn.ReadOnly = true;
            this.emailDataGridViewTextBoxColumn.Width = 125;
            // 
            // brojTelefonaDataGridViewTextBoxColumn
            // 
            this.brojTelefonaDataGridViewTextBoxColumn.DataPropertyName = "BrojTelefona";
            this.brojTelefonaDataGridViewTextBoxColumn.HeaderText = "Broj Telefona";
            this.brojTelefonaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.brojTelefonaDataGridViewTextBoxColumn.Name = "brojTelefonaDataGridViewTextBoxColumn";
            this.brojTelefonaDataGridViewTextBoxColumn.ReadOnly = true;
            this.brojTelefonaDataGridViewTextBoxColumn.Width = 125;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(154, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(162, 39);
            this.label6.TabIndex = 13;
            this.label6.Text = "KLIJENT";
            // 
            // UCEditClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnLoadClient);
            this.Controls.Add(this.dgvClients);
            this.Controls.Add(this.btnSearchClients);
            this.Controls.Add(this.txtClientNameSearch);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Name = "UCEditClient";
            this.Size = new System.Drawing.Size(1547, 471);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.klijentBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnEditClient;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPIB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLoadClient;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.Button btnSearchClients;
        private System.Windows.Forms.TextBox txtClientNameSearch;
        private System.Windows.Forms.Label label1;
        private DataGridViewTextBoxColumn pIBDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nazivKlijentaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brojTelefonaDataGridViewTextBoxColumn;
        private BindingSource klijentBindingSource;
        private Label label6;

        public Panel Panel1 { get => panel1; set => panel1 = value; }
        public Button BtnEditClient { get => btnEditClient; set => btnEditClient = value; }
        public TextBox TxtPhoneNumber { get => txtPhoneNumber; set => txtPhoneNumber = value; }
        public TextBox TxtEmail { get => txtEmail; set => txtEmail = value; }
        public TextBox TxtClientName { get => txtClientName; set => txtClientName = value; }
        public TextBox TxtPIB { get => txtPIB; set => txtPIB = value; }
        public Button BtnLoadClient { get => btnLoadClient; set => btnLoadClient = value; }
        public DataGridView DgvClients { get => dgvClients; set => dgvClients = value; }
        public Button BtnSearchClients { get => btnSearchClients; set => btnSearchClients = value; }
        public TextBox TxtClientNameSearch { get => txtClientNameSearch; set => txtClientNameSearch = value; }
    }
}
