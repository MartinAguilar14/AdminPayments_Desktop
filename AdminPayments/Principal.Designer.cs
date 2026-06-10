namespace AdminPayments
{
    partial class Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.GenerarPagoGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupButton2 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupSeparator1 = new Krypton.Ribbon.KryptonRibbonGroupSeparator();
            this.kryptonRibbonGroupTriple5 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.kryptonRibbonGroupButton1 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupButton4 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup3 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple3 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.ClientesGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.PrestamosGroupButton6 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.PagosRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupTriple4 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.CobradoresRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupButton9 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonTab2 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.PagoskryptonRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupButton3 = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.CorteCajaRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroupTriple6 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonRibbon1
            // 
            this.kryptonRibbon1.Name = "kryptonRibbon1";
            this.kryptonRibbon1.RibbonFileAppButton.FormCloseBoxVisible = true;
            this.kryptonRibbon1.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1,
            this.kryptonRibbonTab2});
            this.kryptonRibbon1.SelectedTab = this.kryptonRibbonTab2;
            this.kryptonRibbon1.Size = new System.Drawing.Size(1685, 136);
            this.kryptonRibbon1.TabIndex = 1;
            // 
            // kryptonRibbonTab1
            // 
            this.kryptonRibbonTab1.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
            this.kryptonRibbonGroup1,
            this.kryptonRibbonGroup3});
            this.kryptonRibbonTab1.Text = "Operaciones";
            // 
            // kryptonRibbonGroup1
            // 
            this.kryptonRibbonGroup1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple1,
            this.kryptonRibbonGroupSeparator1,
            this.kryptonRibbonGroupTriple5});
            this.kryptonRibbonGroup1.TextLine1 = "Actividades diarias";
            // 
            // kryptonRibbonGroupTriple1
            // 
            this.kryptonRibbonGroupTriple1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.GenerarPagoGroupButton,
            this.kryptonRibbonGroupButton2});
            // 
            // GenerarPagoGroupButton
            // 
            this.GenerarPagoGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.archipagos;
            this.GenerarPagoGroupButton.TextLine1 = "Generar Archivos de Pagos";
            this.GenerarPagoGroupButton.Click += new System.EventHandler(this.GenerarPagoGroupButton1_Click);
            // 
            // kryptonRibbonGroupButton2
            // 
            this.kryptonRibbonGroupButton2.ImageLarge = global::AdminPayments.Properties.Resources.Importar;
            this.kryptonRibbonGroupButton2.TextLine1 = "Importar Archivo de pagos";
            this.kryptonRibbonGroupButton2.Click += new System.EventHandler(this.kryptonRibbonGroupButton2_Click);
            // 
            // kryptonRibbonGroupTriple5
            // 
            this.kryptonRibbonGroupTriple5.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.kryptonRibbonGroupButton1,
            this.kryptonRibbonGroupButton4});
            // 
            // kryptonRibbonGroupButton1
            // 
            this.kryptonRibbonGroupButton1.ImageLarge = global::AdminPayments.Properties.Resources.pagocloud;
            this.kryptonRibbonGroupButton1.TextLine1 = "Generar Pagos Web";
            this.kryptonRibbonGroupButton1.Click += new System.EventHandler(this.kryptonRibbonGroupButton1_Click);
            // 
            // kryptonRibbonGroupButton4
            // 
            this.kryptonRibbonGroupButton4.ImageLarge = global::AdminPayments.Properties.Resources.cortecloud;
            this.kryptonRibbonGroupButton4.TextLine1 = "Corte diario Web";
            this.kryptonRibbonGroupButton4.Click += new System.EventHandler(this.kryptonRibbonGroupButton4_Click);
            // 
            // kryptonRibbonGroup3
            // 
            this.kryptonRibbonGroup3.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple3,
            this.kryptonRibbonGroupTriple4});
            this.kryptonRibbonGroup3.TextLine1 = "Registros";
            // 
            // kryptonRibbonGroupTriple3
            // 
            this.kryptonRibbonGroupTriple3.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.ClientesGroupButton,
            this.PrestamosGroupButton6,
            this.PagosRibbonGroupButton});
            // 
            // ClientesGroupButton
            // 
            this.ClientesGroupButton.ImageLarge = global::AdminPayments.Properties.Resources._12451320;
            this.ClientesGroupButton.TextLine1 = "Clientes";
            this.ClientesGroupButton.Click += new System.EventHandler(this.ClientesGroupButton_Click);
            // 
            // PrestamosGroupButton6
            // 
            this.PrestamosGroupButton6.ImageLarge = global::AdminPayments.Properties.Resources.Prestamo;
            this.PrestamosGroupButton6.TextLine1 = "Prestamos";
            this.PrestamosGroupButton6.Click += new System.EventHandler(this.PrestamosGroupButton6_Click);
            // 
            // PagosRibbonGroupButton
            // 
            this.PagosRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Pagos;
            this.PagosRibbonGroupButton.TextLine1 = "Pagos";
            this.PagosRibbonGroupButton.Click += new System.EventHandler(this.PagosRibbonGroupButton_Click);
            // 
            // kryptonRibbonGroupTriple4
            // 
            this.kryptonRibbonGroupTriple4.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.CobradoresRibbonGroupButton,
            this.kryptonRibbonGroupButton9});
            // 
            // CobradoresRibbonGroupButton
            // 
            this.CobradoresRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Cobradores;
            this.CobradoresRibbonGroupButton.TextLine1 = "Cobradores";
            this.CobradoresRibbonGroupButton.Click += new System.EventHandler(this.kryptonRibbonGroupButton8_Click);
            // 
            // kryptonRibbonGroupButton9
            // 
            this.kryptonRibbonGroupButton9.ImageLarge = global::AdminPayments.Properties.Resources.Usuarios2;
            this.kryptonRibbonGroupButton9.TextLine1 = "Usuarios";
            this.kryptonRibbonGroupButton9.Click += new System.EventHandler(this.kryptonRibbonGroupButton9_Click);
            // 
            // kryptonRibbonTab2
            // 
            this.kryptonRibbonTab2.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
            this.kryptonRibbonGroup2});
            this.kryptonRibbonTab2.Text = "Reportes";
            // 
            // kryptonRibbonGroup2
            // 
            this.kryptonRibbonGroup2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple2,
            this.kryptonRibbonGroupTriple6});
            this.kryptonRibbonGroup2.TextLine1 = "Reportes";
            // 
            // kryptonRibbonGroupTriple2
            // 
            this.kryptonRibbonGroupTriple2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.PagoskryptonRibbonGroupButton,
            this.kryptonRibbonGroupButton3,
            this.CorteCajaRibbonGroupButton});
            // 
            // PagoskryptonRibbonGroupButton
            // 
            this.PagoskryptonRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Diario;
            this.PagoskryptonRibbonGroupButton.TextLine1 = "Reporte Pagos";
            this.PagoskryptonRibbonGroupButton.Click += new System.EventHandler(this.PagoskryptonRibbonGroupButton_Click);
            // 
            // kryptonRibbonGroupButton3
            // 
            this.kryptonRibbonGroupButton3.ImageLarge = global::AdminPayments.Properties.Resources.PagosPendientes;
            this.kryptonRibbonGroupButton3.TextLine1 = "Historial Clientes";
            this.kryptonRibbonGroupButton3.Click += new System.EventHandler(this.kryptonRibbonGroupButton3_Click);
            // 
            // CorteCajaRibbonGroupButton
            // 
            this.CorteCajaRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.co_cortedecaja;
            this.CorteCajaRibbonGroupButton.ImageSmall = global::AdminPayments.Properties.Resources.co_cortedecaja;
            this.CorteCajaRibbonGroupButton.TextLine1 = "Cortes de caja";
            this.CorteCajaRibbonGroupButton.Click += new System.EventHandler(this.CorteCajaRibbonGroupButton_Click);
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1685, 932);
            this.Controls.Add(this.kryptonRibbon1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "Principal";
            this.Text = " ";
            this.TransparencyKey = System.Drawing.Color.Empty;
            this.Load += new System.EventHandler(this.Principal_Load);
            this.Shown += new System.EventHandler(this.Principal_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon kryptonRibbon1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton GenerarPagoGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton kryptonRibbonGroupButton2;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab2;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup3;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple3;
        private Krypton.Ribbon.KryptonRibbonGroupButton ClientesGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton PrestamosGroupButton6;
        private Krypton.Ribbon.KryptonRibbonGroupButton PagosRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple4;
        private Krypton.Ribbon.KryptonRibbonGroupButton CobradoresRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton kryptonRibbonGroupButton9;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton PagoskryptonRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton kryptonRibbonGroupButton3;
        private Krypton.Ribbon.KryptonRibbonGroupButton CorteCajaRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple6;
        private Krypton.Ribbon.KryptonRibbonGroupSeparator kryptonRibbonGroupSeparator1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple5;
        private Krypton.Ribbon.KryptonRibbonGroupButton kryptonRibbonGroupButton1;
        private Krypton.Ribbon.KryptonRibbonGroupButton kryptonRibbonGroupButton4;
    }
}

