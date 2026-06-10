namespace AdminPayments.Forms
{
    partial class AltaPagosForms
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
            this.components = new System.ComponentModel.Container();
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.GuardarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.SalirRibbonGroup = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.PrestamokryptonComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.ClientekryptonComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.FechaPagadokryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.FechaPagokryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.AtrasadokryptonCheckBox = new Krypton.Toolkit.KryptonCheckBox();
            this.PagadokryptonCheckBox = new Krypton.Toolkit.KryptonCheckBox();
            this.NumPagokryptonNumericUpDown = new Krypton.Toolkit.KryptonNumericUpDown();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel8 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel9 = new Krypton.Toolkit.KryptonLabel();
            this.CobradorkryptonComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel10 = new Krypton.Toolkit.KryptonLabel();
            this.IdPagokryptonTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.TotalkryptonNumericUpDown = new Krypton.Toolkit.KryptonNumericUpDown();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrestamokryptonComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClientekryptonComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorkryptonComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonRibbon1
            // 
            this.kryptonRibbon1.Name = "kryptonRibbon1";
            this.kryptonRibbon1.RibbonFileAppButton.FormCloseBoxVisible = true;
            this.kryptonRibbon1.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1});
            this.kryptonRibbon1.SelectedTab = this.kryptonRibbonTab1;
            this.kryptonRibbon1.Size = new System.Drawing.Size(478, 136);
            this.kryptonRibbon1.TabIndex = 1;
            // 
            // kryptonRibbonTab1
            // 
            this.kryptonRibbonTab1.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
            this.kryptonRibbonGroup1,
            this.SalirRibbonGroup});
            this.kryptonRibbonTab1.Text = "Menú";
            // 
            // kryptonRibbonGroup1
            // 
            this.kryptonRibbonGroup1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple1});
            this.kryptonRibbonGroup1.TextLine1 = "Opciones";
            // 
            // kryptonRibbonGroupTriple1
            // 
            this.kryptonRibbonGroupTriple1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.GuardarRibbonGroupButton});
            // 
            // GuardarRibbonGroupButton
            // 
            this.GuardarRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.save_32;
            this.GuardarRibbonGroupButton.TextLine1 = "Guardar";
            this.GuardarRibbonGroupButton.Click += new System.EventHandler(this.GuardarRibbonGroupButton_Click);
            // 
            // SalirRibbonGroup
            // 
            this.SalirRibbonGroup.Image = global::AdminPayments.Properties.Resources.salir2;
            this.SalirRibbonGroup.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple2});
            this.SalirRibbonGroup.TextLine1 = "Salir";
            // 
            // kryptonRibbonGroupTriple2
            // 
            this.kryptonRibbonGroupTriple2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.SalirRibbonGroupButton});
            // 
            // SalirRibbonGroupButton
            // 
            this.SalirRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.salir2;
            this.SalirRibbonGroupButton.TextLine1 = "Salir";
            this.SalirRibbonGroupButton.Click += new System.EventHandler(this.SalirRibbonGroupButton_Click);
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(54, 215);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(99, 25);
            this.kryptonLabel1.TabIndex = 2;
            this.kryptonLabel1.Values.Text = "IdPrestamo *";
            // 
            // PrestamokryptonComboBox
            // 
            this.PrestamokryptonComboBox.DropDownWidth = 191;
            this.PrestamokryptonComboBox.Location = new System.Drawing.Point(216, 214);
            this.PrestamokryptonComboBox.Name = "PrestamokryptonComboBox";
            this.PrestamokryptonComboBox.Size = new System.Drawing.Size(191, 26);
            this.PrestamokryptonComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.PrestamokryptonComboBox.TabIndex = 5;
            // 
            // ClientekryptonComboBox
            // 
            this.ClientekryptonComboBox.DropDownWidth = 191;
            this.ClientekryptonComboBox.Location = new System.Drawing.Point(216, 246);
            this.ClientekryptonComboBox.Name = "ClientekryptonComboBox";
            this.ClientekryptonComboBox.Size = new System.Drawing.Size(191, 26);
            this.ClientekryptonComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.ClientekryptonComboBox.TabIndex = 7;
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(54, 247);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel2.TabIndex = 6;
            this.kryptonLabel2.Values.Text = "Cliente *";
            // 
            // FechaPagadokryptonDateTimePicker
            // 
            this.FechaPagadokryptonDateTimePicker.Checked = false;
            this.FechaPagadokryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FechaPagadokryptonDateTimePicker.Location = new System.Drawing.Point(216, 311);
            this.FechaPagadokryptonDateTimePicker.Name = "FechaPagadokryptonDateTimePicker";
            this.FechaPagadokryptonDateTimePicker.ShowCheckBox = true;
            this.FechaPagadokryptonDateTimePicker.Size = new System.Drawing.Size(191, 25);
            this.FechaPagadokryptonDateTimePicker.TabIndex = 8;
            // 
            // FechaPagokryptonDateTimePicker
            // 
            this.FechaPagokryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FechaPagokryptonDateTimePicker.Location = new System.Drawing.Point(216, 342);
            this.FechaPagokryptonDateTimePicker.Name = "FechaPagokryptonDateTimePicker";
            this.FechaPagokryptonDateTimePicker.ShowCheckBox = true;
            this.FechaPagokryptonDateTimePicker.Size = new System.Drawing.Size(191, 25);
            this.FechaPagokryptonDateTimePicker.TabIndex = 9;
            // 
            // AtrasadokryptonCheckBox
            // 
            this.AtrasadokryptonCheckBox.Location = new System.Drawing.Point(216, 406);
            this.AtrasadokryptonCheckBox.Name = "AtrasadokryptonCheckBox";
            this.AtrasadokryptonCheckBox.Size = new System.Drawing.Size(22, 16);
            this.AtrasadokryptonCheckBox.TabIndex = 11;
            this.AtrasadokryptonCheckBox.Values.Text = "";
            // 
            // PagadokryptonCheckBox
            // 
            this.PagadokryptonCheckBox.Location = new System.Drawing.Point(216, 437);
            this.PagadokryptonCheckBox.Name = "PagadokryptonCheckBox";
            this.PagadokryptonCheckBox.Size = new System.Drawing.Size(22, 16);
            this.PagadokryptonCheckBox.TabIndex = 12;
            this.PagadokryptonCheckBox.Values.Text = "";
            // 
            // NumPagokryptonNumericUpDown
            // 
            this.NumPagokryptonNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumPagokryptonNumericUpDown.Location = new System.Drawing.Point(216, 279);
            this.NumPagokryptonNumericUpDown.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.NumPagokryptonNumericUpDown.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.NumPagokryptonNumericUpDown.Name = "NumPagokryptonNumericUpDown";
            this.NumPagokryptonNumericUpDown.Size = new System.Drawing.Size(191, 26);
            this.NumPagokryptonNumericUpDown.TabIndex = 14;
            this.NumPagokryptonNumericUpDown.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(54, 280);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(142, 25);
            this.kryptonLabel3.TabIndex = 15;
            this.kryptonLabel3.Values.Text = "Numero del Pago *";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(54, 311);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(107, 25);
            this.kryptonLabel4.TabIndex = 16;
            this.kryptonLabel4.Values.Text = "Fecha pagado";
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(54, 342);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(126, 25);
            this.kryptonLabel5.TabIndex = 17;
            this.kryptonLabel5.Values.Text = "Fecha del Pago *";
            // 
            // kryptonLabel6
            // 
            this.kryptonLabel6.Location = new System.Drawing.Point(54, 375);
            this.kryptonLabel6.Name = "kryptonLabel6";
            this.kryptonLabel6.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel6.TabIndex = 18;
            this.kryptonLabel6.Values.Text = "Total *";
            // 
            // kryptonLabel7
            // 
            this.kryptonLabel7.Location = new System.Drawing.Point(54, 406);
            this.kryptonLabel7.Name = "kryptonLabel7";
            this.kryptonLabel7.Size = new System.Drawing.Size(91, 25);
            this.kryptonLabel7.TabIndex = 19;
            this.kryptonLabel7.Values.Text = "Es Atrasado";
            // 
            // kryptonLabel8
            // 
            this.kryptonLabel8.Location = new System.Drawing.Point(54, 437);
            this.kryptonLabel8.Name = "kryptonLabel8";
            this.kryptonLabel8.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel8.TabIndex = 20;
            this.kryptonLabel8.Values.Text = "Pagado";
            // 
            // kryptonLabel9
            // 
            this.kryptonLabel9.Location = new System.Drawing.Point(54, 468);
            this.kryptonLabel9.Name = "kryptonLabel9";
            this.kryptonLabel9.Size = new System.Drawing.Size(100, 25);
            this.kryptonLabel9.TabIndex = 21;
            this.kryptonLabel9.Values.Text = "IdCobrador *";
            // 
            // CobradorkryptonComboBox
            // 
            this.CobradorkryptonComboBox.DropDownWidth = 191;
            this.CobradorkryptonComboBox.Location = new System.Drawing.Point(216, 468);
            this.CobradorkryptonComboBox.Name = "CobradorkryptonComboBox";
            this.CobradorkryptonComboBox.Size = new System.Drawing.Size(191, 26);
            this.CobradorkryptonComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.CobradorkryptonComboBox.TabIndex = 22;
            // 
            // kryptonLabel10
            // 
            this.kryptonLabel10.Location = new System.Drawing.Point(96, 152);
            this.kryptonLabel10.Name = "kryptonLabel10";
            this.kryptonLabel10.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.kryptonLabel10.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel10.TabIndex = 24;
            this.kryptonLabel10.Values.Text = "Id";
            // 
            // IdPagokryptonTextBox
            // 
            this.IdPagokryptonTextBox.Location = new System.Drawing.Point(192, 152);
            this.IdPagokryptonTextBox.Name = "IdPagokryptonTextBox";
            this.IdPagokryptonTextBox.ReadOnly = true;
            this.IdPagokryptonTextBox.Size = new System.Drawing.Size(53, 27);
            this.IdPagokryptonTextBox.TabIndex = 23;
            // 
            // TotalkryptonNumericUpDown
            // 
            this.TotalkryptonNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.TotalkryptonNumericUpDown.Location = new System.Drawing.Point(216, 376);
            this.TotalkryptonNumericUpDown.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.TotalkryptonNumericUpDown.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TotalkryptonNumericUpDown.Name = "TotalkryptonNumericUpDown";
            this.TotalkryptonNumericUpDown.Size = new System.Drawing.Size(191, 26);
            this.TotalkryptonNumericUpDown.TabIndex = 25;
            this.TotalkryptonNumericUpDown.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // AltaPagosForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 601);
            this.Controls.Add(this.TotalkryptonNumericUpDown);
            this.Controls.Add(this.kryptonLabel10);
            this.Controls.Add(this.IdPagokryptonTextBox);
            this.Controls.Add(this.CobradorkryptonComboBox);
            this.Controls.Add(this.kryptonLabel9);
            this.Controls.Add(this.kryptonLabel8);
            this.Controls.Add(this.kryptonLabel7);
            this.Controls.Add(this.kryptonLabel6);
            this.Controls.Add(this.kryptonLabel5);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.NumPagokryptonNumericUpDown);
            this.Controls.Add(this.PagadokryptonCheckBox);
            this.Controls.Add(this.AtrasadokryptonCheckBox);
            this.Controls.Add(this.FechaPagokryptonDateTimePicker);
            this.Controls.Add(this.FechaPagadokryptonDateTimePicker);
            this.Controls.Add(this.ClientekryptonComboBox);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.PrestamokryptonComboBox);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.kryptonRibbon1);
            this.Name = "AltaPagosForms";
            this.Text = "AltaPagosForms";
            this.Load += new System.EventHandler(this.AltaPagosForms_Load);
            this.Shown += new System.EventHandler(this.AltaPagosForms_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrestamokryptonComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClientekryptonComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorkryptonComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon kryptonRibbon1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton GuardarRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroup SalirRibbonGroup;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirRibbonGroupButton;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonComboBox PrestamokryptonComboBox;
        private Krypton.Toolkit.KryptonComboBox ClientekryptonComboBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonDateTimePicker FechaPagadokryptonDateTimePicker;
        private Krypton.Toolkit.KryptonDateTimePicker FechaPagokryptonDateTimePicker;
        private Krypton.Toolkit.KryptonCheckBox AtrasadokryptonCheckBox;
        private Krypton.Toolkit.KryptonCheckBox PagadokryptonCheckBox;
        private Krypton.Toolkit.KryptonNumericUpDown NumPagokryptonNumericUpDown;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonLabel kryptonLabel9;
        private Krypton.Toolkit.KryptonComboBox CobradorkryptonComboBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel10;
        private Krypton.Toolkit.KryptonTextBox IdPagokryptonTextBox;
        private Krypton.Toolkit.KryptonNumericUpDown TotalkryptonNumericUpDown;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}