namespace AdminPayments.Forms
{
    partial class PagosForms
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.AgregarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.ActualizarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.EliminarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirRibbonGroupButton1 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.PagoskryptonDataGridView = new Krypton.Toolkit.KryptonDataGridView();
            this.IdPago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdPrestamo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroPago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaDelPago = new Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn();
            this.FechaPagado = new Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pagado = new Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn();
            this.EsAtrasado = new Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn();
            this.IdCobrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PagoskryptonDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonRibbon1
            // 
            this.kryptonRibbon1.Name = "kryptonRibbon1";
            this.kryptonRibbon1.RibbonFileAppButton.FormCloseBoxVisible = true;
            this.kryptonRibbon1.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1});
            this.kryptonRibbon1.SelectedTab = this.kryptonRibbonTab1;
            this.kryptonRibbon1.Size = new System.Drawing.Size(1752, 136);
            this.kryptonRibbon1.TabIndex = 1;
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
            this.AgregarRibbonGroupButton,
            this.ActualizarRibbonGroupButton,
            this.EliminarRibbonGroupButton});
            // 
            // AgregarRibbonGroupButton
            // 
            this.AgregarRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Agregar;
            this.AgregarRibbonGroupButton.TextLine1 = "Agregar";
            this.AgregarRibbonGroupButton.Click += new System.EventHandler(this.AgregarRibbonGroupButton_Click);
            // 
            // ActualizarRibbonGroupButton
            // 
            this.ActualizarRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Actualizar;
            this.ActualizarRibbonGroupButton.TextLine1 = "Actualizar";
            this.ActualizarRibbonGroupButton.Click += new System.EventHandler(this.ActualizarRibbonGroupButton_Click);
            // 
            // EliminarRibbonGroupButton
            // 
            this.EliminarRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Salir;
            this.EliminarRibbonGroupButton.TextLine1 = "Eliminar";
            this.EliminarRibbonGroupButton.Click += new System.EventHandler(this.EliminarRibbonGroupButton_Click);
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
            this.SalirRibbonGroupButton1});
            // 
            // SalirRibbonGroupButton1
            // 
            this.SalirRibbonGroupButton1.ImageLarge = global::AdminPayments.Properties.Resources.salir2;
            this.SalirRibbonGroupButton1.TextLine1 = "Salir";
            this.SalirRibbonGroupButton1.Click += new System.EventHandler(this.SalirRibbonGroupButton1_Click);
            // 
            // PagoskryptonDataGridView
            // 
            this.PagoskryptonDataGridView.AllowUserToAddRows = false;
            this.PagoskryptonDataGridView.AllowUserToDeleteRows = false;
            this.PagoskryptonDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PagoskryptonDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.PagoskryptonDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdPago,
            this.IdPrestamo,
            this.IdCliente,
            this.NumeroPago,
            this.FechaDelPago,
            this.FechaPagado,
            this.Total,
            this.Pagado,
            this.EsAtrasado,
            this.IdCobrador});
            this.PagoskryptonDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PagoskryptonDataGridView.Location = new System.Drawing.Point(0, 136);
            this.PagoskryptonDataGridView.Name = "PagoskryptonDataGridView";
            this.PagoskryptonDataGridView.ReadOnly = true;
            this.PagoskryptonDataGridView.RowHeadersWidth = 51;
            this.PagoskryptonDataGridView.RowTemplate.Height = 24;
            this.PagoskryptonDataGridView.Size = new System.Drawing.Size(1752, 1014);
            this.PagoskryptonDataGridView.TabIndex = 2;
            // 
            // IdPago
            // 
            this.IdPago.DataPropertyName = "IdPago";
            this.IdPago.HeaderText = "Id Pago";
            this.IdPago.MinimumWidth = 6;
            this.IdPago.Name = "IdPago";
            this.IdPago.ReadOnly = true;
            this.IdPago.Width = 125;
            // 
            // IdPrestamo
            // 
            this.IdPrestamo.DataPropertyName = "IdPrestamo";
            this.IdPrestamo.HeaderText = "Id Prestamo";
            this.IdPrestamo.MinimumWidth = 6;
            this.IdPrestamo.Name = "IdPrestamo";
            this.IdPrestamo.ReadOnly = true;
            this.IdPrestamo.Width = 125;
            // 
            // IdCliente
            // 
            this.IdCliente.DataPropertyName = "IdCliente";
            this.IdCliente.HeaderText = "Id Cliente";
            this.IdCliente.MinimumWidth = 6;
            this.IdCliente.Name = "IdCliente";
            this.IdCliente.ReadOnly = true;
            this.IdCliente.Width = 125;
            // 
            // NumeroPago
            // 
            this.NumeroPago.DataPropertyName = "NumeroPago";
            this.NumeroPago.HeaderText = "NumeroPago";
            this.NumeroPago.MinimumWidth = 6;
            this.NumeroPago.Name = "NumeroPago";
            this.NumeroPago.ReadOnly = true;
            this.NumeroPago.Width = 125;
            // 
            // FechaDelPago
            // 
            this.FechaDelPago.Checked = false;
            this.FechaDelPago.DataPropertyName = "Fechadelpago";
            this.FechaDelPago.HeaderText = "Fecha de Pago";
            this.FechaDelPago.MinimumWidth = 6;
            this.FechaDelPago.Name = "FechaDelPago";
            this.FechaDelPago.ReadOnly = true;
            this.FechaDelPago.Width = 125;
            // 
            // FechaPagado
            // 
            this.FechaPagado.Checked = false;
            this.FechaPagado.DataPropertyName = "FechaPagado";
            this.FechaPagado.HeaderText = "Fecha Pagado";
            this.FechaPagado.MinimumWidth = 6;
            this.FechaPagado.Name = "FechaPagado";
            this.FechaPagado.ReadOnly = true;
            this.FechaPagado.Width = 125;
            // 
            // Total
            // 
            this.Total.DataPropertyName = "Total";
            this.Total.HeaderText = "Total";
            this.Total.MinimumWidth = 6;
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            this.Total.Width = 125;
            // 
            // Pagado
            // 
            this.Pagado.DataPropertyName = "Pagado";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.NullValue = false;
            this.Pagado.DefaultCellStyle = dataGridViewCellStyle5;
            this.Pagado.FalseValue = null;
            this.Pagado.HeaderText = "Pagado";
            this.Pagado.IndeterminateValue = null;
            this.Pagado.MinimumWidth = 6;
            this.Pagado.Name = "Pagado";
            this.Pagado.ReadOnly = true;
            this.Pagado.TrueValue = null;
            this.Pagado.Width = 125;
            // 
            // EsAtrasado
            // 
            this.EsAtrasado.DataPropertyName = "EsAtrasado";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.NullValue = false;
            this.EsAtrasado.DefaultCellStyle = dataGridViewCellStyle6;
            this.EsAtrasado.FalseValue = null;
            this.EsAtrasado.HeaderText = "Es Atrasado";
            this.EsAtrasado.IndeterminateValue = null;
            this.EsAtrasado.MinimumWidth = 6;
            this.EsAtrasado.Name = "EsAtrasado";
            this.EsAtrasado.ReadOnly = true;
            this.EsAtrasado.TrueValue = null;
            this.EsAtrasado.Width = 125;
            // 
            // IdCobrador
            // 
            this.IdCobrador.DataPropertyName = "IdCobrador";
            this.IdCobrador.HeaderText = "Id Cobrador";
            this.IdCobrador.MinimumWidth = 6;
            this.IdCobrador.Name = "IdCobrador";
            this.IdCobrador.ReadOnly = true;
            this.IdCobrador.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.IdCobrador.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IdCobrador.Width = 125;
            // 
            // PagosForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1752, 1150);
            this.Controls.Add(this.PagoskryptonDataGridView);
            this.Controls.Add(this.kryptonRibbon1);
            this.Name = "PagosForms";
            this.Text = "PagosForms";
            this.Load += new System.EventHandler(this.PagosForms_Load);
            this.Shown += new System.EventHandler(this.PagosForms_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PagoskryptonDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon kryptonRibbon1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton AgregarRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton ActualizarRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton EliminarRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirRibbonGroupButton1;
        private Krypton.Toolkit.KryptonDataGridView PagoskryptonDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdPago;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdPrestamo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroPago;
        private Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn FechaDelPago;
        private Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn FechaPagado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn Pagado;
        private Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn EsAtrasado;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCobrador;
    }
}