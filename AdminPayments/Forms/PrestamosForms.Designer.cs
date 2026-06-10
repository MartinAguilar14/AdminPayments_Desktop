namespace AdminPayments.Forms
{
    partial class PrestamosForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrestamosForms));
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.AgregarRibbonGroupButton1 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.AztualizarRibbonGroupButton2 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.EliminarRibbonGroupButton3 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.PrestamoskryptonDataGridView = new Krypton.Toolkit.KryptonDataGridView();
            this.IdPrestamo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MontodelPrestamo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TasaDeInteres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroTotalDePagos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Periodicidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ComicionAdicional = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaDeInicio = new Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn();
            this.TotalaPagar = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.FechaPrimerPago = new Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrestamoskryptonDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonRibbon1
            // 
            this.kryptonRibbon1.Name = "kryptonRibbon1";
            this.kryptonRibbon1.RibbonFileAppButton.FormCloseBoxVisible = true;
            this.kryptonRibbon1.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1});
            this.kryptonRibbon1.SelectedTab = this.kryptonRibbonTab1;
            this.kryptonRibbon1.Size = new System.Drawing.Size(1585, 136);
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
            this.AgregarRibbonGroupButton1,
            this.AztualizarRibbonGroupButton2,
            this.EliminarRibbonGroupButton3});
            // 
            // AgregarRibbonGroupButton1
            // 
            this.AgregarRibbonGroupButton1.ImageLarge = global::AdminPayments.Properties.Resources.Agregar;
            this.AgregarRibbonGroupButton1.TextLine1 = "Agregar";
            this.AgregarRibbonGroupButton1.Click += new System.EventHandler(this.AgregarRibbonGroupButton1_Click);
            // 
            // AztualizarRibbonGroupButton2
            // 
            this.AztualizarRibbonGroupButton2.ImageLarge = global::AdminPayments.Properties.Resources.Actualizar;
            this.AztualizarRibbonGroupButton2.TextLine1 = "Actualizar";
            this.AztualizarRibbonGroupButton2.Click += new System.EventHandler(this.AztualizarRibbonGroupButton2_Click);
            // 
            // EliminarRibbonGroupButton3
            // 
            this.EliminarRibbonGroupButton3.ImageLarge = global::AdminPayments.Properties.Resources.Salir;
            this.EliminarRibbonGroupButton3.TextLine1 = "Eliminar";
            this.EliminarRibbonGroupButton3.Click += new System.EventHandler(this.EliminarRibbonGroupButton3_Click);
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
            // PrestamoskryptonDataGridView
            // 
            this.PrestamoskryptonDataGridView.AllowUserToAddRows = false;
            this.PrestamoskryptonDataGridView.AllowUserToDeleteRows = false;
            this.PrestamoskryptonDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PrestamoskryptonDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.PrestamoskryptonDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdPrestamo,
            this.IdCliente,
            this.MontodelPrestamo,
            this.TasaDeInteres,
            this.NumeroTotalDePagos,
            this.Periodicidad,
            this.ComicionAdicional,
            this.FechaDeInicio,
            this.TotalaPagar,
            this.FechaPrimerPago});
            this.PrestamoskryptonDataGridView.Cursor = System.Windows.Forms.Cursors.Default;
            this.PrestamoskryptonDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PrestamoskryptonDataGridView.Location = new System.Drawing.Point(0, 136);
            this.PrestamoskryptonDataGridView.Name = "PrestamoskryptonDataGridView";
            this.PrestamoskryptonDataGridView.ReadOnly = true;
            this.PrestamoskryptonDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.PrestamoskryptonDataGridView.RowHeadersWidth = 51;
            this.PrestamoskryptonDataGridView.RowTemplate.Height = 24;
            this.PrestamoskryptonDataGridView.Size = new System.Drawing.Size(1585, 797);
            this.PrestamoskryptonDataGridView.TabIndex = 1;
            // 
            // IdPrestamo
            // 
            this.IdPrestamo.DataPropertyName = "IdPrestamo";
            this.IdPrestamo.HeaderText = "IdPrestamo";
            this.IdPrestamo.MinimumWidth = 6;
            this.IdPrestamo.Name = "IdPrestamo";
            this.IdPrestamo.ReadOnly = true;
            this.IdPrestamo.Width = 125;
            // 
            // IdCliente
            // 
            this.IdCliente.DataPropertyName = "IdCliente";
            this.IdCliente.HeaderText = "IdCliente";
            this.IdCliente.MinimumWidth = 6;
            this.IdCliente.Name = "IdCliente";
            this.IdCliente.ReadOnly = true;
            this.IdCliente.Width = 125;
            // 
            // MontodelPrestamo
            // 
            this.MontodelPrestamo.DataPropertyName = "MontoPrestamo";
            this.MontodelPrestamo.HeaderText = "Monto del prestamo";
            this.MontodelPrestamo.MinimumWidth = 6;
            this.MontodelPrestamo.Name = "MontodelPrestamo";
            this.MontodelPrestamo.ReadOnly = true;
            this.MontodelPrestamo.Width = 125;
            // 
            // TasaDeInteres
            // 
            this.TasaDeInteres.DataPropertyName = "TasaInteres";
            this.TasaDeInteres.HeaderText = "Tasa de Interes";
            this.TasaDeInteres.MinimumWidth = 6;
            this.TasaDeInteres.Name = "TasaDeInteres";
            this.TasaDeInteres.ReadOnly = true;
            this.TasaDeInteres.Width = 125;
            // 
            // NumeroTotalDePagos
            // 
            this.NumeroTotalDePagos.DataPropertyName = "NumeroTotalPagos";
            this.NumeroTotalDePagos.HeaderText = "Numero Total de Pagos";
            this.NumeroTotalDePagos.MinimumWidth = 6;
            this.NumeroTotalDePagos.Name = "NumeroTotalDePagos";
            this.NumeroTotalDePagos.ReadOnly = true;
            this.NumeroTotalDePagos.Width = 125;
            // 
            // Periodicidad
            // 
            this.Periodicidad.DataPropertyName = "Periodicidad";
            this.Periodicidad.HeaderText = "Periodicidad";
            this.Periodicidad.MinimumWidth = 6;
            this.Periodicidad.Name = "Periodicidad";
            this.Periodicidad.ReadOnly = true;
            this.Periodicidad.Width = 125;
            // 
            // ComicionAdicional
            // 
            this.ComicionAdicional.DataPropertyName = "ComicionAdicional";
            this.ComicionAdicional.HeaderText = "Comicion Adicional";
            this.ComicionAdicional.MinimumWidth = 6;
            this.ComicionAdicional.Name = "ComicionAdicional";
            this.ComicionAdicional.ReadOnly = true;
            this.ComicionAdicional.Width = 125;
            // 
            // FechaDeInicio
            // 
            this.FechaDeInicio.Checked = false;
            this.FechaDeInicio.DataPropertyName = "FechaInicio";
            this.FechaDeInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FechaDeInicio.HeaderText = "Fecha de Inicio ";
            this.FechaDeInicio.MinimumWidth = 6;
            this.FechaDeInicio.Name = "FechaDeInicio";
            this.FechaDeInicio.ReadOnly = true;
            this.FechaDeInicio.Width = 125;
            // 
            // TotalaPagar
            // 
            this.TotalaPagar.DataPropertyName = "TotalAPagar";
            this.TotalaPagar.HeaderText = "Total a Pagar";
            this.TotalaPagar.MinimumWidth = 6;
            this.TotalaPagar.Name = "TotalaPagar";
            this.TotalaPagar.ReadOnly = true;
            this.TotalaPagar.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.TotalaPagar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TotalaPagar.Width = 125;
            // 
            // FechaPrimerPago
            // 
            this.FechaPrimerPago.Checked = false;
            this.FechaPrimerPago.DataPropertyName = "FHAPrimerPago";
            this.FechaPrimerPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FechaPrimerPago.HeaderText = "Fecha Primer Pago";
            this.FechaPrimerPago.MinimumWidth = 6;
            this.FechaPrimerPago.Name = "FechaPrimerPago";
            this.FechaPrimerPago.ReadOnly = true;
            this.FechaPrimerPago.Width = 125;
            // 
            // PrestamosForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1585, 933);
            this.Controls.Add(this.PrestamoskryptonDataGridView);
            this.Controls.Add(this.kryptonRibbon1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PrestamosForms";
            this.Text = "PrestamosForms";
            this.Load += new System.EventHandler(this.PrestamosForms_Load);
            this.Shown += new System.EventHandler(this.PrestamosForms_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrestamoskryptonDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon kryptonRibbon1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton AgregarRibbonGroupButton1;
        private Krypton.Ribbon.KryptonRibbonGroupButton AztualizarRibbonGroupButton2;
        private Krypton.Ribbon.KryptonRibbonGroupButton EliminarRibbonGroupButton3;
        private Krypton.Toolkit.KryptonDataGridView PrestamoskryptonDataGridView;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirRibbonGroupButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdPrestamo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn MontodelPrestamo;
        private System.Windows.Forms.DataGridViewTextBoxColumn TasaDeInteres;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroTotalDePagos;
        private System.Windows.Forms.DataGridViewTextBoxColumn Periodicidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ComicionAdicional;
        private Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn FechaDeInicio;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn TotalaPagar;
        private Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn FechaPrimerPago;
    }
}