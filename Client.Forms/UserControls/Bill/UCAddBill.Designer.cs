using System.Windows.Forms;

namespace Client.Forms.UserControls.Bill
{
    partial class UCAddBill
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCAddBill));
            this.label7 = new System.Windows.Forms.Label();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.dgvComputers = new System.Windows.Forms.DataGridView();
            this.markaRacunaraDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nazivRacunaraDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.opisDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cenaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.racunarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnFindComputers = new System.Windows.Forms.Button();
            this.cbComputerMark = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.racunarDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolicinaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cenaStavkeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stavkaRacunaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDeleteItem = new System.Windows.Forms.Button();
            this.btnAddBill = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbClients = new System.Windows.Forms.ComboBox();
            this.txtEmployee = new System.Windows.Forms.TextBox();
            this.txtPriceWithPDV = new System.Windows.Forms.TextBox();
            this.txtPDV = new System.Windows.Forms.TextBox();
            this.txtPriceWithoutPDV = new System.Windows.Forms.TextBox();
            this.txtItemsCount = new System.Windows.Forms.TextBox();
            this.dtpDateAndTime = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.racunarBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stavkaRacunaBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(43, 70);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(192, 29);
            this.label7.TabIndex = 18;
            this.label7.Text = "Marka računara";
            // 
            // btnAddItem
            // 
            this.btnAddItem.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem.Location = new System.Drawing.Point(429, 384);
            this.btnAddItem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(261, 41);
            this.btnAddItem.TabIndex = 17;
            this.btnAddItem.Text = "Dodaj stavku";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // dgvComputers
            // 
            this.dgvComputers.AllowUserToAddRows = false;
            this.dgvComputers.AllowUserToDeleteRows = false;
            this.dgvComputers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvComputers.AutoGenerateColumns = false;
            this.dgvComputers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComputers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.markaRacunaraDataGridViewTextBoxColumn,
            this.nazivRacunaraDataGridViewTextBoxColumn,
            this.opisDataGridViewTextBoxColumn,
            this.cenaDataGridViewTextBoxColumn});
            this.dgvComputers.DataSource = this.racunarBindingSource;
            this.dgvComputers.Location = new System.Drawing.Point(48, 170);
            this.dgvComputers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvComputers.Name = "dgvComputers";
            this.dgvComputers.ReadOnly = true;
            this.dgvComputers.RowHeadersWidth = 51;
            this.dgvComputers.RowTemplate.Height = 24;
            this.dgvComputers.Size = new System.Drawing.Size(944, 188);
            this.dgvComputers.TabIndex = 16;
            // 
            // markaRacunaraDataGridViewTextBoxColumn
            // 
            this.markaRacunaraDataGridViewTextBoxColumn.DataPropertyName = "MarkaRacunara";
            this.markaRacunaraDataGridViewTextBoxColumn.HeaderText = "Marka Racunara";
            this.markaRacunaraDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.markaRacunaraDataGridViewTextBoxColumn.Name = "markaRacunaraDataGridViewTextBoxColumn";
            this.markaRacunaraDataGridViewTextBoxColumn.ReadOnly = true;
            this.markaRacunaraDataGridViewTextBoxColumn.Width = 125;
            // 
            // nazivRacunaraDataGridViewTextBoxColumn
            // 
            this.nazivRacunaraDataGridViewTextBoxColumn.DataPropertyName = "NazivRacunara";
            this.nazivRacunaraDataGridViewTextBoxColumn.HeaderText = "Naziv Racunara";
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
            // btnFindComputers
            // 
            this.btnFindComputers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnFindComputers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindComputers.Location = new System.Drawing.Point(429, 108);
            this.btnFindComputers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFindComputers.Name = "btnFindComputers";
            this.btnFindComputers.Size = new System.Drawing.Size(261, 41);
            this.btnFindComputers.TabIndex = 15;
            this.btnFindComputers.Text = "Pronađi računare";
            this.btnFindComputers.UseVisualStyleBackColor = true;
            this.btnFindComputers.Click += new System.EventHandler(this.btnFindComputers_Click);
            // 
            // cbComputerMark
            // 
            this.cbComputerMark.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbComputerMark.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbComputerMark.FormattingEnabled = true;
            this.cbComputerMark.Location = new System.Drawing.Point(46, 108);
            this.cbComputerMark.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbComputerMark.Name = "cbComputerMark";
            this.cbComputerMark.Size = new System.Drawing.Size(334, 37);
            this.cbComputerMark.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 392);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 29);
            this.label1.TabIndex = 19;
            this.label1.Text = "Kolicina";
            // 
            // nudCount
            // 
            this.nudCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nudCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudCount.Location = new System.Drawing.Point(192, 386);
            this.nudCount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nudCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(135, 35);
            this.nudCount.TabIndex = 20;
            this.nudCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvItems.AutoGenerateColumns = false;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.racunarDataGridViewTextBoxColumn,
            this.kolicinaDataGridViewTextBoxColumn,
            this.cenaStavkeDataGridViewTextBoxColumn});
            this.dgvItems.DataSource = this.stavkaRacunaBindingSource;
            this.dgvItems.Location = new System.Drawing.Point(15, 19);
            this.dgvItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersWidth = 51;
            this.dgvItems.RowTemplate.Height = 24;
            this.dgvItems.Size = new System.Drawing.Size(550, 188);
            this.dgvItems.TabIndex = 21;
            // 
            // racunarDataGridViewTextBoxColumn
            // 
            this.racunarDataGridViewTextBoxColumn.DataPropertyName = "Racunar";
            this.racunarDataGridViewTextBoxColumn.HeaderText = "Računar";
            this.racunarDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.racunarDataGridViewTextBoxColumn.Name = "racunarDataGridViewTextBoxColumn";
            this.racunarDataGridViewTextBoxColumn.ReadOnly = true;
            this.racunarDataGridViewTextBoxColumn.Width = 125;
            // 
            // kolicinaDataGridViewTextBoxColumn
            // 
            this.kolicinaDataGridViewTextBoxColumn.DataPropertyName = "Kolicina";
            this.kolicinaDataGridViewTextBoxColumn.HeaderText = "Količina";
            this.kolicinaDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.kolicinaDataGridViewTextBoxColumn.Name = "kolicinaDataGridViewTextBoxColumn";
            this.kolicinaDataGridViewTextBoxColumn.ReadOnly = true;
            this.kolicinaDataGridViewTextBoxColumn.Width = 60;
            // 
            // cenaStavkeDataGridViewTextBoxColumn
            // 
            this.cenaStavkeDataGridViewTextBoxColumn.DataPropertyName = "CenaStavke";
            this.cenaStavkeDataGridViewTextBoxColumn.HeaderText = "Cena Stavke";
            this.cenaStavkeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.cenaStavkeDataGridViewTextBoxColumn.Name = "cenaStavkeDataGridViewTextBoxColumn";
            this.cenaStavkeDataGridViewTextBoxColumn.ReadOnly = true;
            this.cenaStavkeDataGridViewTextBoxColumn.Width = 125;
            // 
            // stavkaRacunaBindingSource
            // 
            this.stavkaRacunaBindingSource.DataSource = typeof(Common.Domain.StavkaRacuna);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.btnDeleteItem);
            this.panel1.Controls.Add(this.btnAddBill);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbClients);
            this.panel1.Controls.Add(this.txtEmployee);
            this.panel1.Controls.Add(this.txtPriceWithPDV);
            this.panel1.Controls.Add(this.txtPDV);
            this.panel1.Controls.Add(this.txtPriceWithoutPDV);
            this.panel1.Controls.Add(this.txtItemsCount);
            this.panel1.Controls.Add(this.dtpDateAndTime);
            this.panel1.Controls.Add(this.dgvItems);
            this.panel1.Location = new System.Drawing.Point(46, 451);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1271, 491);
            this.panel1.TabIndex = 22;
            // 
            // btnDeleteItem
            // 
            this.btnDeleteItem.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteItem.Location = new System.Drawing.Point(15, 242);
            this.btnDeleteItem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDeleteItem.Name = "btnDeleteItem";
            this.btnDeleteItem.Size = new System.Drawing.Size(261, 41);
            this.btnDeleteItem.TabIndex = 37;
            this.btnDeleteItem.Text = "Obriši stavku";
            this.btnDeleteItem.UseVisualStyleBackColor = true;
            this.btnDeleteItem.Click += new System.EventHandler(this.btnDeleteItem_Click);
            // 
            // btnAddBill
            // 
            this.btnAddBill.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBill.Location = new System.Drawing.Point(838, 426);
            this.btnAddBill.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAddBill.Name = "btnAddBill";
            this.btnAddBill.Size = new System.Drawing.Size(306, 45);
            this.btnAddBill.TabIndex = 36;
            this.btnAddBill.Text = "Sačuvaj račun";
            this.btnAddBill.UseVisualStyleBackColor = true;
            this.btnAddBill.Click += new System.EventHandler(this.btnAddBill_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(614, 366);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(128, 29);
            this.label9.TabIndex = 35;
            this.label9.Text = "Zaposleni";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(614, 310);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 29);
            this.label8.TabIndex = 34;
            this.label8.Text = "Klijent";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(614, 250);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(166, 29);
            this.label6.TabIndex = 33;
            this.label6.Text = "Cena sa PDV";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(614, 194);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 29);
            this.label5.TabIndex = 32;
            this.label5.Text = "PDV";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(614, 138);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(181, 29);
            this.label4.TabIndex = 31;
            this.label4.Text = "Cena bez PDV";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(614, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(198, 29);
            this.label3.TabIndex = 30;
            this.label3.Text = "Ukupna kolicina";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(614, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 29);
            this.label2.TabIndex = 29;
            this.label2.Text = "Datum i vreme";
            // 
            // cbClients
            // 
            this.cbClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbClients.FormattingEnabled = true;
            this.cbClients.Location = new System.Drawing.Point(838, 300);
            this.cbClients.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbClients.Name = "cbClients";
            this.cbClients.Size = new System.Drawing.Size(306, 37);
            this.cbClients.TabIndex = 28;
            // 
            // txtEmployee
            // 
            this.txtEmployee.Enabled = false;
            this.txtEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmployee.Location = new System.Drawing.Point(838, 360);
            this.txtEmployee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEmployee.Name = "txtEmployee";
            this.txtEmployee.Size = new System.Drawing.Size(306, 35);
            this.txtEmployee.TabIndex = 27;
            // 
            // txtPriceWithPDV
            // 
            this.txtPriceWithPDV.Enabled = false;
            this.txtPriceWithPDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPriceWithPDV.Location = new System.Drawing.Point(838, 244);
            this.txtPriceWithPDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPriceWithPDV.Name = "txtPriceWithPDV";
            this.txtPriceWithPDV.Size = new System.Drawing.Size(306, 35);
            this.txtPriceWithPDV.TabIndex = 26;
            // 
            // txtPDV
            // 
            this.txtPDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPDV.Location = new System.Drawing.Point(838, 188);
            this.txtPDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPDV.Name = "txtPDV";
            this.txtPDV.ReadOnly = true;
            this.txtPDV.Size = new System.Drawing.Size(306, 35);
            this.txtPDV.TabIndex = 25;
            // 
            // txtPriceWithoutPDV
            // 
            this.txtPriceWithoutPDV.Enabled = false;
            this.txtPriceWithoutPDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPriceWithoutPDV.Location = new System.Drawing.Point(838, 131);
            this.txtPriceWithoutPDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPriceWithoutPDV.Name = "txtPriceWithoutPDV";
            this.txtPriceWithoutPDV.Size = new System.Drawing.Size(306, 35);
            this.txtPriceWithoutPDV.TabIndex = 24;
            // 
            // txtItemsCount
            // 
            this.txtItemsCount.Enabled = false;
            this.txtItemsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemsCount.Location = new System.Drawing.Point(838, 75);
            this.txtItemsCount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtItemsCount.Name = "txtItemsCount";
            this.txtItemsCount.Size = new System.Drawing.Size(306, 35);
            this.txtItemsCount.TabIndex = 23;
            // 
            // dtpDateAndTime
            // 
            this.dtpDateAndTime.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpDateAndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateAndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateAndTime.Location = new System.Drawing.Point(838, 19);
            this.dtpDateAndTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDateAndTime.Name = "dtpDateAndTime";
            this.dtpDateAndTime.Size = new System.Drawing.Size(306, 35);
            this.dtpDateAndTime.TabIndex = 22;
            this.dtpDateAndTime.Value = new System.DateTime(2025, 9, 27, 0, 0, 0, 0);
            // 
            // UCAddBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.nudCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.dgvComputers);
            this.Controls.Add(this.btnFindComputers);
            this.Controls.Add(this.cbComputerMark);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UCAddBill";
            this.Size = new System.Drawing.Size(1484, 1144);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.racunarBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stavkaRacunaBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvComputers;
        private System.Windows.Forms.Button btnFindComputers;
        private System.Windows.Forms.ComboBox cbComputerMark;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource racunarBindingSource;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.BindingSource stavkaRacunaBindingSource;
        private System.Windows.Forms.Panel panel1;
        private DateTimePicker dtpDateAndTime;
        private Button btnAddBill;
        private Label label9;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cbClients;
        private TextBox txtEmployee;
        private TextBox txtPriceWithPDV;
        private TextBox txtPDV;
        private TextBox txtPriceWithoutPDV;
        private TextBox txtItemsCount;
        private DataGridViewTextBoxColumn markaRacunaraDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nazivRacunaraDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn opisDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cenaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn racunarDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn kolicinaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cenaStavkeDataGridViewTextBoxColumn;
        private Button btnDeleteItem;

        public Button BtnAddItem { get => btnAddItem; set => btnAddItem = value; }
        public DataGridView DgvComputers { get => dgvComputers; set => dgvComputers = value; }
        public Button BtnFindComputers { get => btnFindComputers; set => btnFindComputers = value; }
        public ComboBox CbComputerMark { get => cbComputerMark; set => cbComputerMark = value; }
        public NumericUpDown NudCount { get => nudCount; set => nudCount = value; }
        public DataGridView DgvItems { get => dgvItems; set => dgvItems = value; }
        public ComboBox CbClients { get => cbClients; set => cbClients = value; }
        public TextBox TxtEmployee { get => txtEmployee; set => txtEmployee = value; }
        public TextBox TxtPriceWithPDV { get => txtPriceWithPDV; set => txtPriceWithPDV = value; }
        public TextBox TxtPDV { get => txtPDV; set => txtPDV = value; }
        public TextBox TxtPriceWithoutPDV { get => txtPriceWithoutPDV; set => txtPriceWithoutPDV = value; }
        public TextBox TxtItemsCount { get => txtItemsCount; set => txtItemsCount = value; }
        public Button BtnAddBill { get => btnAddBill; set => btnAddBill = value; }
        public DateTimePicker DtpDateAndTime { get => dtpDateAndTime; set => dtpDateAndTime = value; }
        public Button BtnDeleteItem { get => btnDeleteItem; set => btnDeleteItem = value; }
    }
}
