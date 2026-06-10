namespace AdminPayments.Forms
{
    partial class AltaPrestamos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AltaPrestamos));
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.GuardarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.IdPrestamoTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.ClienteskryptonComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            this.TotalTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonLabel8 = new Krypton.Toolkit.KryptonLabel();
            this.fhaInicioDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.PrestamoNumericUpDown = new Krypton.Toolkit.KryptonNumericUpDown();
            this.InteresNumericUpDown = new Krypton.Toolkit.KryptonNumericUpDown();
            this.PagosNumericUpDown = new Krypton.Toolkit.KryptonNumericUpDown();
            this.PeriodicidadComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.AdicionalNumericUpDown = new Krypton.Toolkit.KryptonNumericUpDown();
            this.kryptonLabel9 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel10 = new Krypton.Toolkit.KryptonLabel();
            this.CobradorComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.PrimerPagokryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.kryptonLabel11 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteskryptonComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PeriodicidadComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorComboBox)).BeginInit();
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
            this.kryptonRibbon1.Size = new System.Drawing.Size(448, 136);
            this.kryptonRibbon1.TabIndex = 0;
            // 
            // kryptonRibbonTab1
            // 
            this.kryptonRibbonTab1.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
            this.kryptonRibbonGroup1,
            this.kryptonRibbonGroup2});
            this.kryptonRibbonTab1.Text = "Menu";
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
            // kryptonRibbonGroup2
            // 
            this.kryptonRibbonGroup2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple2});
            this.kryptonRibbonGroup2.TextLine1 = "Salir";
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
            this.kryptonLabel1.Location = new System.Drawing.Point(75, 190);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.kryptonLabel1.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel1.TabIndex = 1;
            this.kryptonLabel1.Values.Text = "Id";
            this.kryptonLabel1.Click += new System.EventHandler(this.kryptonLabel1_Click);
            // 
            // IdPrestamoTextBox
            // 
            this.IdPrestamoTextBox.Location = new System.Drawing.Point(171, 188);
            this.IdPrestamoTextBox.Name = "IdPrestamoTextBox";
            this.IdPrestamoTextBox.ReadOnly = true;
            this.IdPrestamoTextBox.Size = new System.Drawing.Size(60, 27);
            this.IdPrestamoTextBox.TabIndex = 2;
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(33, 250);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel2.TabIndex = 3;
            this.kryptonLabel2.Values.Text = "Cliente *";
            this.kryptonLabel2.Click += new System.EventHandler(this.kryptonLabel2_Click);
            // 
            // ClienteskryptonComboBox
            // 
            this.ClienteskryptonComboBox.DropDownWidth = 182;
            this.ClienteskryptonComboBox.Location = new System.Drawing.Point(225, 249);
            this.ClienteskryptonComboBox.Name = "ClienteskryptonComboBox";
            this.ClienteskryptonComboBox.Size = new System.Drawing.Size(182, 26);
            this.ClienteskryptonComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.ClienteskryptonComboBox.TabIndex = 5;
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(33, 284);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(162, 24);
            this.kryptonLabel3.TabIndex = 6;
            this.kryptonLabel3.Values.Text = "Monto del Prestamo *";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(33, 317);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(114, 24);
            this.kryptonLabel4.TabIndex = 8;
            this.kryptonLabel4.Values.Text = "Tasa de Interes";
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(33, 350);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(151, 24);
            this.kryptonLabel5.TabIndex = 10;
            this.kryptonLabel5.Values.Text = "No. Total de Pagos *";
            // 
            // kryptonLabel6
            // 
            this.kryptonLabel6.Location = new System.Drawing.Point(33, 415);
            this.kryptonLabel6.Name = "kryptonLabel6";
            this.kryptonLabel6.Size = new System.Drawing.Size(109, 24);
            this.kryptonLabel6.TabIndex = 12;
            this.kryptonLabel6.Values.Text = "Periodicidad *";
            // 
            // kryptonLabel7
            // 
            this.kryptonLabel7.Location = new System.Drawing.Point(33, 448);
            this.kryptonLabel7.Name = "kryptonLabel7";
            this.kryptonLabel7.Size = new System.Drawing.Size(124, 24);
            this.kryptonLabel7.TabIndex = 14;
            this.kryptonLabel7.Values.Text = "Fecha de Inicio *";
            // 
            // TotalTextBox
            // 
            this.TotalTextBox.Location = new System.Drawing.Point(225, 509);
            this.TotalTextBox.Name = "TotalTextBox";
            this.TotalTextBox.ReadOnly = true;
            this.TotalTextBox.Size = new System.Drawing.Size(182, 27);
            this.TotalTextBox.TabIndex = 17;
            // 
            // kryptonLabel8
            // 
            this.kryptonLabel8.Location = new System.Drawing.Point(33, 509);
            this.kryptonLabel8.Name = "kryptonLabel8";
            this.kryptonLabel8.Size = new System.Drawing.Size(111, 24);
            this.kryptonLabel8.TabIndex = 16;
            this.kryptonLabel8.Values.Text = "Total a Pagar *";
            // 
            // fhaInicioDateTimePicker
            // 
            this.fhaInicioDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fhaInicioDateTimePicker.Location = new System.Drawing.Point(225, 447);
            this.fhaInicioDateTimePicker.Name = "fhaInicioDateTimePicker";
            this.fhaInicioDateTimePicker.ShowCheckBox = true;
            this.fhaInicioDateTimePicker.Size = new System.Drawing.Size(182, 25);
            this.fhaInicioDateTimePicker.TabIndex = 18;
            // 
            // PrestamoNumericUpDown
            // 
            this.PrestamoNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.PrestamoNumericUpDown.Location = new System.Drawing.Point(225, 281);
            this.PrestamoNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.PrestamoNumericUpDown.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.PrestamoNumericUpDown.Name = "PrestamoNumericUpDown";
            this.PrestamoNumericUpDown.Size = new System.Drawing.Size(182, 26);
            this.PrestamoNumericUpDown.TabIndex = 19;
            this.PrestamoNumericUpDown.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.PrestamoNumericUpDown.ValueChanged += new System.EventHandler(this.PrestamoNumericUpDown_ValueChanged);
            // 
            // InteresNumericUpDown
            // 
            this.InteresNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.InteresNumericUpDown.Location = new System.Drawing.Point(225, 313);
            this.InteresNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.InteresNumericUpDown.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.InteresNumericUpDown.Name = "InteresNumericUpDown";
            this.InteresNumericUpDown.Size = new System.Drawing.Size(182, 26);
            this.InteresNumericUpDown.TabIndex = 20;
            this.InteresNumericUpDown.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.InteresNumericUpDown.ValueChanged += new System.EventHandler(this.InteresNumericUpDown_ValueChanged);
            // 
            // PagosNumericUpDown
            // 
            this.PagosNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.PagosNumericUpDown.Location = new System.Drawing.Point(225, 348);
            this.PagosNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.PagosNumericUpDown.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.PagosNumericUpDown.Name = "PagosNumericUpDown";
            this.PagosNumericUpDown.Size = new System.Drawing.Size(182, 26);
            this.PagosNumericUpDown.TabIndex = 21;
            this.PagosNumericUpDown.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // PeriodicidadComboBox
            // 
            this.PeriodicidadComboBox.DropDownWidth = 182;
            this.PeriodicidadComboBox.Items.AddRange(new object[] {
            "Diario",
            "Semanal",
            "Quincenal ",
            "Mensual"});
            this.PeriodicidadComboBox.Location = new System.Drawing.Point(225, 412);
            this.PeriodicidadComboBox.Name = "PeriodicidadComboBox";
            this.PeriodicidadComboBox.Size = new System.Drawing.Size(182, 26);
            this.PeriodicidadComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.PeriodicidadComboBox.TabIndex = 22;
            // 
            // AdicionalNumericUpDown
            // 
            this.AdicionalNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.AdicionalNumericUpDown.Location = new System.Drawing.Point(225, 380);
            this.AdicionalNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.AdicionalNumericUpDown.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.AdicionalNumericUpDown.Name = "AdicionalNumericUpDown";
            this.AdicionalNumericUpDown.Size = new System.Drawing.Size(182, 26);
            this.AdicionalNumericUpDown.TabIndex = 24;
            this.AdicionalNumericUpDown.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.AdicionalNumericUpDown.ValueChanged += new System.EventHandler(this.AdicionalNumericUpDown_ValueChanged);
            // 
            // kryptonLabel9
            // 
            this.kryptonLabel9.Location = new System.Drawing.Point(33, 382);
            this.kryptonLabel9.Name = "kryptonLabel9";
            this.kryptonLabel9.Size = new System.Drawing.Size(172, 24);
            this.kryptonLabel9.TabIndex = 23;
            this.kryptonLabel9.Values.Text = "Comisiones Adicionales";
            // 
            // kryptonLabel10
            // 
            this.kryptonLabel10.Location = new System.Drawing.Point(33, 539);
            this.kryptonLabel10.Name = "kryptonLabel10";
            this.kryptonLabel10.Size = new System.Drawing.Size(109, 24);
            this.kryptonLabel10.TabIndex = 25;
            this.kryptonLabel10.Values.Text = "Cobrador *";
            // 
            // CobradorComboBox
            // 
            this.CobradorComboBox.DropDownWidth = 182;
            this.CobradorComboBox.Location = new System.Drawing.Point(225, 542);
            this.CobradorComboBox.Name = "CobradorComboBox";
            this.CobradorComboBox.Size = new System.Drawing.Size(182, 26);
            this.CobradorComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.CobradorComboBox.TabIndex = 26;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // PrimerPagokryptonDateTimePicker
            // 
            this.PrimerPagokryptonDateTimePicker.Checked = false;
            this.PrimerPagokryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.PrimerPagokryptonDateTimePicker.Location = new System.Drawing.Point(225, 478);
            this.PrimerPagokryptonDateTimePicker.Name = "PrimerPagokryptonDateTimePicker";
            this.PrimerPagokryptonDateTimePicker.ShowCheckBox = true;
            this.PrimerPagokryptonDateTimePicker.Size = new System.Drawing.Size(182, 25);
            this.PrimerPagokryptonDateTimePicker.TabIndex = 29;
            // 
            // kryptonLabel11
            // 
            this.kryptonLabel11.Location = new System.Drawing.Point(33, 479);
            this.kryptonLabel11.Name = "kryptonLabel11";
            this.kryptonLabel11.Size = new System.Drawing.Size(124, 24);
            this.kryptonLabel11.TabIndex = 28;
            this.kryptonLabel11.Values.Text = "Primer Pago";
            // 
            // AltaPrestamos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(448, 611);
            this.Controls.Add(this.PrimerPagokryptonDateTimePicker);
            this.Controls.Add(this.kryptonLabel11);
            this.Controls.Add(this.kryptonLabel5);
            this.Controls.Add(this.CobradorComboBox);
            this.Controls.Add(this.kryptonLabel10);
            this.Controls.Add(this.AdicionalNumericUpDown);
            this.Controls.Add(this.kryptonLabel9);
            this.Controls.Add(this.PeriodicidadComboBox);
            this.Controls.Add(this.PagosNumericUpDown);
            this.Controls.Add(this.InteresNumericUpDown);
            this.Controls.Add(this.PrestamoNumericUpDown);
            this.Controls.Add(this.fhaInicioDateTimePicker);
            this.Controls.Add(this.TotalTextBox);
            this.Controls.Add(this.kryptonLabel8);
            this.Controls.Add(this.kryptonLabel7);
            this.Controls.Add(this.kryptonLabel6);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.ClienteskryptonComboBox);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.IdPrestamoTextBox);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.kryptonRibbon1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AltaPrestamos";
            this.Text = "AltaPrestamos";
            this.Load += new System.EventHandler(this.AltaPrestamos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteskryptonComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PeriodicidadComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorComboBox)).EndInit();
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
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonTextBox IdPrestamoTextBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonComboBox ClienteskryptonComboBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonTextBox TotalTextBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonDateTimePicker fhaInicioDateTimePicker;
        private Krypton.Toolkit.KryptonNumericUpDown PrestamoNumericUpDown;
        private Krypton.Toolkit.KryptonNumericUpDown InteresNumericUpDown;
        private Krypton.Toolkit.KryptonNumericUpDown PagosNumericUpDown;
        private Krypton.Toolkit.KryptonComboBox PeriodicidadComboBox;
        private Krypton.Toolkit.KryptonNumericUpDown AdicionalNumericUpDown;
        private Krypton.Toolkit.KryptonLabel kryptonLabel9;
        private Krypton.Toolkit.KryptonLabel kryptonLabel10;
        private Krypton.Toolkit.KryptonComboBox CobradorComboBox;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirRibbonGroupButton;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Krypton.Toolkit.KryptonDateTimePicker PrimerPagokryptonDateTimePicker;
        private Krypton.Toolkit.KryptonLabel kryptonLabel11;
    }
}