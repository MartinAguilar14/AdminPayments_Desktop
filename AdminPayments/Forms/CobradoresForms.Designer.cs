namespace AdminPayments.Forms
{
    partial class CobradoresForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CobradoresForms));
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.AgregarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.ActualizarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.EliminarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.CobradorDataGridView = new Krypton.Toolkit.KryptonDataGridView();
            this.IdCobrador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Apellidos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Direccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroTelefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Correo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Observaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Usuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Contraseña = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonRibbon1
            // 
            this.kryptonRibbon1.Name = "kryptonRibbon1";
            this.kryptonRibbon1.RibbonFileAppButton.FormCloseBoxVisible = true;
            this.kryptonRibbon1.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1});
            this.kryptonRibbon1.SelectedTab = this.kryptonRibbonTab1;
            this.kryptonRibbon1.Size = new System.Drawing.Size(1503, 136);
            this.kryptonRibbon1.TabIndex = 0;
            // 
            // kryptonRibbonTab1
            // 
            this.kryptonRibbonTab1.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
            this.kryptonRibbonGroup1,
            this.kryptonRibbonGroup2});
            this.kryptonRibbonTab1.Text = "Menú";
            // 
            // kryptonRibbonGroup1
            // 
            this.kryptonRibbonGroup1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple1});
            this.kryptonRibbonGroup1.TextLine1 = "Funciones";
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
            this.SalirRibbonGroupButton});
            // 
            // SalirRibbonGroupButton
            // 
            this.SalirRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.salir2;
            this.SalirRibbonGroupButton.TextLine1 = "Salir";
            this.SalirRibbonGroupButton.Click += new System.EventHandler(this.SalirRibbonGroupButton_Click);
            // 
            // CobradorDataGridView
            // 
            this.CobradorDataGridView.AllowUserToAddRows = false;
            this.CobradorDataGridView.AllowUserToDeleteRows = false;
            this.CobradorDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CobradorDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CobradorDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdCobrador,
            this.Nombres,
            this.Apellidos,
            this.Direccion,
            this.NumeroTelefono,
            this.Correo,
            this.Observaciones,
            this.Usuario,
            this.Contraseña});
            this.CobradorDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CobradorDataGridView.Location = new System.Drawing.Point(0, 136);
            this.CobradorDataGridView.Name = "CobradorDataGridView";
            this.CobradorDataGridView.ReadOnly = true;
            this.CobradorDataGridView.RowHeadersWidth = 51;
            this.CobradorDataGridView.RowTemplate.Height = 24;
            this.CobradorDataGridView.Size = new System.Drawing.Size(1503, 856);
            this.CobradorDataGridView.TabIndex = 1;
            // 
            // IdCobrador
            // 
            this.IdCobrador.DataPropertyName = "IdCobrador";
            this.IdCobrador.HeaderText = "Id Cobrador";
            this.IdCobrador.MinimumWidth = 6;
            this.IdCobrador.Name = "IdCobrador";
            this.IdCobrador.ReadOnly = true;
            this.IdCobrador.Width = 125;
            // 
            // Nombres
            // 
            this.Nombres.DataPropertyName = "Nombres";
            this.Nombres.HeaderText = "Nombres";
            this.Nombres.MinimumWidth = 6;
            this.Nombres.Name = "Nombres";
            this.Nombres.ReadOnly = true;
            this.Nombres.Width = 125;
            // 
            // Apellidos
            // 
            this.Apellidos.DataPropertyName = "Apellidos";
            this.Apellidos.HeaderText = "Apellidos";
            this.Apellidos.MinimumWidth = 6;
            this.Apellidos.Name = "Apellidos";
            this.Apellidos.ReadOnly = true;
            this.Apellidos.Width = 125;
            // 
            // Direccion
            // 
            this.Direccion.DataPropertyName = "Direccion";
            this.Direccion.HeaderText = "Direccion";
            this.Direccion.MinimumWidth = 6;
            this.Direccion.Name = "Direccion";
            this.Direccion.ReadOnly = true;
            this.Direccion.Width = 125;
            // 
            // NumeroTelefono
            // 
            this.NumeroTelefono.DataPropertyName = "NumeroTelefono";
            this.NumeroTelefono.HeaderText = "Telefono";
            this.NumeroTelefono.MinimumWidth = 6;
            this.NumeroTelefono.Name = "NumeroTelefono";
            this.NumeroTelefono.ReadOnly = true;
            this.NumeroTelefono.Width = 125;
            // 
            // Correo
            // 
            this.Correo.DataPropertyName = "Correo";
            this.Correo.HeaderText = "Correo";
            this.Correo.MinimumWidth = 6;
            this.Correo.Name = "Correo";
            this.Correo.ReadOnly = true;
            this.Correo.Width = 125;
            // 
            // Observaciones
            // 
            this.Observaciones.DataPropertyName = "Observaciones";
            this.Observaciones.HeaderText = "Observaciones";
            this.Observaciones.MinimumWidth = 6;
            this.Observaciones.Name = "Observaciones";
            this.Observaciones.ReadOnly = true;
            this.Observaciones.Width = 125;
            // 
            // Usuario
            // 
            this.Usuario.DataPropertyName = "USUARIO";
            this.Usuario.HeaderText = "Usuario";
            this.Usuario.MinimumWidth = 6;
            this.Usuario.Name = "Usuario";
            this.Usuario.ReadOnly = true;
            this.Usuario.Width = 125;
            // 
            // Contraseña
            // 
            this.Contraseña.DataPropertyName = "CONTRASEÑA";
            this.Contraseña.HeaderText = "Contraseña";
            this.Contraseña.MinimumWidth = 6;
            this.Contraseña.Name = "Contraseña";
            this.Contraseña.ReadOnly = true;
            this.Contraseña.Width = 125;
            // 
            // CobradoresForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1503, 992);
            this.Controls.Add(this.CobradorDataGridView);
            this.Controls.Add(this.kryptonRibbon1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CobradoresForms";
            this.Text = "CobradoresForms";
            this.Load += new System.EventHandler(this.CobradoresForms_Load);
            this.Shown += new System.EventHandler(this.CobradoresForms_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorDataGridView)).EndInit();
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
        private Krypton.Toolkit.KryptonDataGridView CobradorDataGridView;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirRibbonGroupButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCobrador;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombres;
        private System.Windows.Forms.DataGridViewTextBoxColumn Apellidos;
        private System.Windows.Forms.DataGridViewTextBoxColumn Direccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroTelefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn Correo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Observaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn Usuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Contraseña;
    }
}