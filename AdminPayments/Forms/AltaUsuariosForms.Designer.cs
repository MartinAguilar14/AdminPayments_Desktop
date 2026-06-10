namespace AdminPayments.Forms
{
    partial class AltaUsuariosForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AltaUsuariosForms));
            this.kryptonRibbon1 = new Krypton.Ribbon.KryptonRibbon();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.GuardarkryptonRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple2 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.SalirkryptonRibbonGroupButton = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.UsuariokryptonTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.ContraseñakryptonTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.CorreokryptonTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            this.IdUsuariokryptonTextBox = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            this.ActivokryptonCheckBox = new Krypton.Toolkit.KryptonCheckBox();
            this.FechakryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.MostrarCheckBox = new Krypton.Toolkit.KryptonCheckBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).BeginInit();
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
            this.kryptonRibbon1.Size = new System.Drawing.Size(449, 136);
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
            this.GuardarkryptonRibbonGroupButton});
            // 
            // GuardarkryptonRibbonGroupButton
            // 
            this.GuardarkryptonRibbonGroupButton.ImageLarge = global::AdminPayments.Properties.Resources.save_32;
            this.GuardarkryptonRibbonGroupButton.TextLine1 = "Guardar";
            this.GuardarkryptonRibbonGroupButton.Click += new System.EventHandler(this.GuardarkryptonRibbonGroupButton_Click);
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
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(35, 210);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel1.TabIndex = 2;
            this.kryptonLabel1.Values.Text = "Usuario *";
            // 
            // UsuariokryptonTextBox
            // 
            this.UsuariokryptonTextBox.Location = new System.Drawing.Point(192, 210);
            this.UsuariokryptonTextBox.Name = "UsuariokryptonTextBox";
            this.UsuariokryptonTextBox.Size = new System.Drawing.Size(155, 27);
            this.UsuariokryptonTextBox.TabIndex = 3;
            // 
            // ContraseñakryptonTextBox
            // 
            this.ContraseñakryptonTextBox.Location = new System.Drawing.Point(192, 243);
            this.ContraseñakryptonTextBox.Name = "ContraseñakryptonTextBox";
            this.ContraseñakryptonTextBox.PasswordChar = '●';
            this.ContraseñakryptonTextBox.Size = new System.Drawing.Size(155, 27);
            this.ContraseñakryptonTextBox.TabIndex = 5;
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(35, 243);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(99, 25);
            this.kryptonLabel2.TabIndex = 4;
            this.kryptonLabel2.Values.Text = "Contraseña *";
            // 
            // CorreokryptonTextBox
            // 
            this.CorreokryptonTextBox.Location = new System.Drawing.Point(192, 274);
            this.CorreokryptonTextBox.Name = "CorreokryptonTextBox";
            this.CorreokryptonTextBox.Size = new System.Drawing.Size(155, 27);
            this.CorreokryptonTextBox.TabIndex = 7;
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(35, 274);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel3.TabIndex = 6;
            this.kryptonLabel3.Values.Text = "Correo";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(35, 307);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(147, 25);
            this.kryptonLabel4.TabIndex = 8;
            this.kryptonLabel4.Values.Text = "Fecha de Creacion *";
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(35, 340);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel5.TabIndex = 10;
            this.kryptonLabel5.Values.Text = "Activo *";
            // 
            // IdUsuariokryptonTextBox
            // 
            this.IdUsuariokryptonTextBox.Location = new System.Drawing.Point(175, 150);
            this.IdUsuariokryptonTextBox.Name = "IdUsuariokryptonTextBox";
            this.IdUsuariokryptonTextBox.ReadOnly = true;
            this.IdUsuariokryptonTextBox.Size = new System.Drawing.Size(52, 27);
            this.IdUsuariokryptonTextBox.TabIndex = 15;
            // 
            // kryptonLabel7
            // 
            this.kryptonLabel7.Location = new System.Drawing.Point(79, 150);
            this.kryptonLabel7.Name = "kryptonLabel7";
            this.kryptonLabel7.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel7.TabIndex = 14;
            this.kryptonLabel7.Values.Text = "IdUsuario";
            // 
            // ActivokryptonCheckBox
            // 
            this.ActivokryptonCheckBox.Location = new System.Drawing.Point(192, 340);
            this.ActivokryptonCheckBox.Name = "ActivokryptonCheckBox";
            this.ActivokryptonCheckBox.Size = new System.Drawing.Size(90, 25);
            this.ActivokryptonCheckBox.TabIndex = 16;
            this.ActivokryptonCheckBox.Values.Text = "";
            // 
            // FechakryptonDateTimePicker
            // 
            this.FechakryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FechakryptonDateTimePicker.Location = new System.Drawing.Point(192, 307);
            this.FechakryptonDateTimePicker.Name = "FechakryptonDateTimePicker";
            this.FechakryptonDateTimePicker.Size = new System.Drawing.Size(155, 25);
            this.FechakryptonDateTimePicker.TabIndex = 17;
            // 
            // MostrarCheckBox
            // 
            this.MostrarCheckBox.Location = new System.Drawing.Point(354, 243);
            this.MostrarCheckBox.Name = "MostrarCheckBox";
            this.MostrarCheckBox.Size = new System.Drawing.Size(90, 25);
            this.MostrarCheckBox.TabIndex = 18;
            this.MostrarCheckBox.Values.Text = "Mostrar";
            this.MostrarCheckBox.Click += new System.EventHandler(this.MostrarCheckBox_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // AltaUsuariosForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 564);
            this.Controls.Add(this.MostrarCheckBox);
            this.Controls.Add(this.FechakryptonDateTimePicker);
            this.Controls.Add(this.ActivokryptonCheckBox);
            this.Controls.Add(this.IdUsuariokryptonTextBox);
            this.Controls.Add(this.kryptonLabel7);
            this.Controls.Add(this.kryptonLabel5);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.CorreokryptonTextBox);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.ContraseñakryptonTextBox);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.UsuariokryptonTextBox);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.kryptonRibbon1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AltaUsuariosForms";
            this.Text = "AltaUsuariosForms";
            this.Load += new System.EventHandler(this.AltaUsuariosForms_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonRibbon1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon kryptonRibbon1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton GuardarkryptonRibbonGroupButton;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple2;
        private Krypton.Ribbon.KryptonRibbonGroupButton SalirkryptonRibbonGroupButton;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonTextBox UsuariokryptonTextBox;
        private Krypton.Toolkit.KryptonTextBox ContraseñakryptonTextBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonTextBox CorreokryptonTextBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonTextBox IdUsuariokryptonTextBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonCheckBox ActivokryptonCheckBox;
        private Krypton.Toolkit.KryptonDateTimePicker FechakryptonDateTimePicker;
        private Krypton.Toolkit.KryptonCheckBox MostrarCheckBox;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}