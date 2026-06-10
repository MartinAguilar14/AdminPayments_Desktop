namespace AdminPayments.Forms
{
    partial class GenerarPagosForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerarPagosForms));
            this.CobradorkryptonComboBox = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.GenerarkryptonButton = new Krypton.Toolkit.KryptonButton();
            this.FHAfinkryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.FHAinikryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorkryptonComboBox)).BeginInit();
            this.SuspendLayout();
            // 
            // CobradorkryptonComboBox
            // 
            this.CobradorkryptonComboBox.DropDownWidth = 252;
            this.CobradorkryptonComboBox.Location = new System.Drawing.Point(179, 56);
            this.CobradorkryptonComboBox.Name = "CobradorkryptonComboBox";
            this.CobradorkryptonComboBox.Size = new System.Drawing.Size(252, 26);
            this.CobradorkryptonComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.CobradorkryptonComboBox.TabIndex = 0;
            this.CobradorkryptonComboBox.SelectedIndexChanged += new System.EventHandler(this.CobradorkryptonComboBox_SelectedIndexChanged);
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(45, 57);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel1.TabIndex = 1;
            this.kryptonLabel1.Values.Text = "Cobrador";
            this.kryptonLabel1.Click += new System.EventHandler(this.kryptonLabel1_Click);
            // 
            // GenerarkryptonButton
            // 
            this.GenerarkryptonButton.ButtonStyle = Krypton.Toolkit.ButtonStyle.Gallery;
            this.GenerarkryptonButton.Location = new System.Drawing.Point(125, 195);
            this.GenerarkryptonButton.Name = "GenerarkryptonButton";
            this.GenerarkryptonButton.Size = new System.Drawing.Size(199, 38);
            this.GenerarkryptonButton.TabIndex = 2;
            this.GenerarkryptonButton.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.GenerarkryptonButton.Values.Text = "Generar Pagos";
            this.GenerarkryptonButton.Click += new System.EventHandler(this.GenerarkryptonButton_Click);
            // 
            // FHAfinkryptonDateTimePicker
            // 
            this.FHAfinkryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FHAfinkryptonDateTimePicker.Location = new System.Drawing.Point(179, 120);
            this.FHAfinkryptonDateTimePicker.Name = "FHAfinkryptonDateTimePicker";
            this.FHAfinkryptonDateTimePicker.Size = new System.Drawing.Size(252, 25);
            this.FHAfinkryptonDateTimePicker.TabIndex = 3;
            this.FHAfinkryptonDateTimePicker.ValueChanged += new System.EventHandler(this.FHAfinkryptonDateTimePicker_ValueChanged);
            // 
            // FHAinikryptonDateTimePicker
            // 
            this.FHAinikryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FHAinikryptonDateTimePicker.Location = new System.Drawing.Point(179, 89);
            this.FHAinikryptonDateTimePicker.Name = "FHAinikryptonDateTimePicker";
            this.FHAinikryptonDateTimePicker.Size = new System.Drawing.Size(252, 25);
            this.FHAinikryptonDateTimePicker.TabIndex = 4;
            this.FHAinikryptonDateTimePicker.ValueChanged += new System.EventHandler(this.FHAinikryptonDateTimePicker_ValueChanged);
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(45, 89);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(92, 25);
            this.kryptonLabel3.TabIndex = 6;
            this.kryptonLabel3.Values.Text = "Fecha Inicio ";
            this.kryptonLabel3.Click += new System.EventHandler(this.kryptonLabel3_Click);
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(45, 120);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(92, 25);
            this.kryptonLabel4.TabIndex = 7;
            this.kryptonLabel4.Values.Text = "Fecha Final";
            this.kryptonLabel4.Click += new System.EventHandler(this.kryptonLabel4_Click);
            // 
            // GenerarPagosForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 308);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.FHAinikryptonDateTimePicker);
            this.Controls.Add(this.FHAfinkryptonDateTimePicker);
            this.Controls.Add(this.GenerarkryptonButton);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.CobradorkryptonComboBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GenerarPagosForms";
            this.Text = "GenerarPagosForms";
            this.Load += new System.EventHandler(this.GenerarPagosForms_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CobradorkryptonComboBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox CobradorkryptonComboBox;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonButton GenerarkryptonButton;
        private Krypton.Toolkit.KryptonDateTimePicker FHAfinkryptonDateTimePicker;
        private Krypton.Toolkit.KryptonDateTimePicker FHAinikryptonDateTimePicker;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
    }
}