namespace AdminPayments.Forms
{
    partial class UsuariosForms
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsuariosForms));
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.AgregarRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.ActualizarrkryptonRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.EliminarkryptonRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirkryptonRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.UsuarioskryptonDataGridView = new Krypton.Toolkit.KryptonDataGridView();
            this.IdUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Usuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Correo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Contraseña = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaCreacion = new Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn();
            this.Activo = new Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioskryptonDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonRibbon1
            // 
            this.kryptonRibbon1.Name = "kryptonRibbon1";
            this.kryptonRibbon1.RibbonFileAppButton.FormCloseBoxVisible = true;
            this.kryptonRibbon1.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1});
            this.kryptonRibbon1.SelectedTab = this.kryptonRibbonTab1;
            this.kryptonRibbon1.Size = new System.Drawing.Size(1704, 136);
            this.kryptonRibbon1.TabIndex = 1;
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
            this.kryptonRibbonGroup1.TextLine1 = "Opciones";
            // 
            // kryptonRibbonGroupTriple1
            // 
            this.kryptonRibbonGroupTriple1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.AgregarRibbonGroupButton,
            this.ActualizarrkryptonRibbonGroupButton,
            this.EliminarkryptonRibbonGroupButton});
            // 
            // AgregarRibbonGroupButton
            // 
            this.AgregarRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Agregar;
            this.AgregarRibbonGroupButton.TextLine1 = "Agregar";
            this.AgregarRibbonGroupButton.Click += new System.EventHandler(this.AgregarRibbonGroupButton_Click);
            // 
            // ActualizarrkryptonRibbonGroupButton
            // 
            this.ActualizarrkryptonRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Actualizar;
            this.ActualizarrkryptonRibbonGroupButton.TextLine1 = "Actualizar";
            this.ActualizarrkryptonRibbonGroupButton.Click += new System.EventHandler(this.ActualizarrkryptonRibbonGroupButton_Click);
            // 
            // EliminarkryptonRibbonGroupButton
            // 
            this.EliminarkryptonRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.Salir;
            this.EliminarkryptonRibbonGroupButton.TextLine1 = "Eliminar";
            this.EliminarkryptonRibbonGroupButton.Click += new System.EventHandler(this.EliminarkryptonRibbonGroupButton_Click);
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
            this.SalirkryptonRibbonGroupButton});
            // 
            // SalirkryptonRibbonGroupButton
            // 
            this.SalirkryptonRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.salir2;
            this.SalirkryptonRibbonGroupButton.TextLine1 = "Salir";
            this.SalirkryptonRibbonGroupButton.Click += new System.EventHandler(this.SalirkryptonRibbonGroupButton_Click);
            // 
            // UsuarioskryptonDataGridView
            // 
            this.UsuarioskryptonDataGridView.AllowUserToAddRows = false;
            this.UsuarioskryptonDataGridView.AllowUserToDeleteRows = false;
            this.UsuarioskryptonDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.UsuarioskryptonDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.UsuarioskryptonDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IdUsuario,
            this.Usuario,
            this.Correo,
            this.Contraseña,
            this.FechaCreacion,
            this.Activo});
            this.UsuarioskryptonDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UsuarioskryptonDataGridView.Location = new System.Drawing.Point(0, 136);
            this.UsuarioskryptonDataGridView.Name = "UsuarioskryptonDataGridView";
            this.UsuarioskryptonDataGridView.ReadOnly = true;
            this.UsuarioskryptonDataGridView.RowHeadersWidth = 51;
            this.UsuarioskryptonDataGridView.RowTemplate.Height = 24;
            this.UsuarioskryptonDataGridView.Size = new System.Drawing.Size(1704, 991);
            this.UsuarioskryptonDataGridView.TabIndex = 2;
            // 
            // IdUsuario
            // 
            this.IdUsuario.DataPropertyName = "IdUsuario";
            this.IdUsuario.HeaderText = "IdUsuario";
            this.IdUsuario.MinimumWidth = 6;
            this.IdUsuario.Name = "IdUsuario";
            this.IdUsuario.ReadOnly = true;
            this.IdUsuario.Width = 125;
            // 
            // Usuario
            // 
            this.Usuario.DataPropertyName = "Usuario";
            this.Usuario.HeaderText = "Usuario";
            this.Usuario.MinimumWidth = 6;
            this.Usuario.Name = "Usuario";
            this.Usuario.ReadOnly = true;
            this.Usuario.Width = 125;
            // 
            // Correo
            // 
            this.Correo.DataPropertyName = "Email";
            this.Correo.HeaderText = "Correo";
            this.Correo.MinimumWidth = 6;
            this.Correo.Name = "Correo";
            this.Correo.ReadOnly = true;
            this.Correo.Width = 125;
            // 
            // Contraseña
            // 
            this.Contraseña.DataPropertyName = "Contraseña";
            this.Contraseña.HeaderText = "Contraseña";
            this.Contraseña.MinimumWidth = 6;
            this.Contraseña.Name = "Contraseña";
            this.Contraseña.ReadOnly = true;
            this.Contraseña.Width = 125;
            // 
            // FechaCreacion
            // 
            this.FechaCreacion.CalendarTodayDate = new System.DateTime(2026, 2, 23, 0, 0, 0, 0);
            this.FechaCreacion.Checked = false;
            this.FechaCreacion.DataPropertyName = "FechaCreacion";
            this.FechaCreacion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FechaCreacion.HeaderText = "Fecha de Creacion";
            this.FechaCreacion.MinimumWidth = 6;
            this.FechaCreacion.Name = "FechaCreacion";
            this.FechaCreacion.ReadOnly = true;
            this.FechaCreacion.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.FechaCreacion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.FechaCreacion.Width = 125;
            // 
            // Activo
            // 
            this.Activo.DataPropertyName = "Activo";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.NullValue = false;
            this.Activo.DefaultCellStyle = dataGridViewCellStyle1;
            this.Activo.FalseValue = null;
            this.Activo.HeaderText = "Activo";
            this.Activo.IndeterminateValue = null;
            this.Activo.MinimumWidth = 6;
            this.Activo.Name = "Activo";
            this.Activo.ReadOnly = true;
            this.Activo.TrueValue = null;
            this.Activo.Width = 125;
            // 
            // UsuariosForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1704, 1127);
            this.Controls.Add(this.UsuarioskryptonDataGridView);
            this.Controls.Add(this.kryptonRibbon1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UsuariosForms";
            this.Text = "UsuariosForms";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UsuariosForms_FormClosing);
            this.Load += new System.EventHandler(this.UsuariosForms_Load);
            this.Shown += new System.EventHandler(this.UsuariosForms_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioskryptonDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon kryptonRibbon1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton AgregarRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton ActualizarrkryptonRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroupButton EliminarkryptonRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirkryptonRibbonGroupButton;
        private Krypton.Toolkit.KryptonDataGridView UsuarioskryptonDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Usuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Correo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Contraseña;
        private Krypton.Toolkit.KryptonDataGridViewDateTimePickerColumn FechaCreacion;
        private Krypton.Toolkit.KryptonDataGridViewCheckBoxColumn Activo;
    }
}