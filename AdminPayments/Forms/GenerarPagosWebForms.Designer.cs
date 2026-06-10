namespace AdminPayments.Forms
{
    partial class GenerarPagosWebForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerarPagosWebForms));
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.FHAinikryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.FHAfinkryptonDateTimePicker = new Krypton.Toolkit.KryptonDateTimePicker();
            this.GenerarkryptonButton = new Krypton.Toolkit.KryptonButton();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.CobradorkryptonComboBox = new Krypton.Toolkit.KryptonComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.CobradorkryptonComboBox)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(66, 158);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(92, 25);
            this.kryptonLabel4.TabIndex = 14;
            this.kryptonLabel4.Values.Text = "Fecha Final";
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(66, 127);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(92, 25);
            this.kryptonLabel3.TabIndex = 13;
            this.kryptonLabel3.Values.Text = "Fecha Inicio ";
            // 
            // FHAinikryptonDateTimePicker
            // 
            this.FHAinikryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FHAinikryptonDateTimePicker.Location = new System.Drawing.Point(200, 127);
            this.FHAinikryptonDateTimePicker.Name = "FHAinikryptonDateTimePicker";
            this.FHAinikryptonDateTimePicker.Size = new System.Drawing.Size(252, 25);
            this.FHAinikryptonDateTimePicker.TabIndex = 12;
            // 
            // FHAfinkryptonDateTimePicker
            // 
            this.FHAfinkryptonDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.FHAfinkryptonDateTimePicker.Location = new System.Drawing.Point(200, 158);
            this.FHAfinkryptonDateTimePicker.Name = "FHAfinkryptonDateTimePicker";
            this.FHAfinkryptonDateTimePicker.Size = new System.Drawing.Size(252, 25);
            this.FHAfinkryptonDateTimePicker.TabIndex = 11;
            // 
            // GenerarkryptonButton
            // 
            this.GenerarkryptonButton.ButtonStyle = Krypton.Toolkit.ButtonStyle.Gallery;
            this.GenerarkryptonButton.Location = new System.Drawing.Point(146, 233);
            this.GenerarkryptonButton.Name = "GenerarkryptonButton";
            this.GenerarkryptonButton.Size = new System.Drawing.Size(199, 38);
            this.GenerarkryptonButton.TabIndex = 10;
            this.GenerarkryptonButton.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.GenerarkryptonButton.Values.Text = "Generar Pagos";
            this.GenerarkryptonButton.Click += new System.EventHandler(this.GenerarkryptonButton_Click);
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(66, 95);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(90, 25);
            this.kryptonLabel1.TabIndex = 9;
            this.kryptonLabel1.Values.Text = "Cobrador";
            // 
            // CobradorkryptonComboBox
            // 
            this.CobradorkryptonComboBox.DropDownWidth = 252;
            this.CobradorkryptonComboBox.Location = new System.Drawing.Point(200, 94);
            this.CobradorkryptonComboBox.Name = "CobradorkryptonComboBox";
            this.CobradorkryptonComboBox.Size = new System.Drawing.Size(252, 26);
            this.CobradorkryptonComboBox.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.CobradorkryptonComboBox.TabIndex = 8;
            // 
            // GenerarPagosWebForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 365);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.FHAinikryptonDateTimePicker);
            this.Controls.Add(this.FHAfinkryptonDateTimePicker);
            this.Controls.Add(this.GenerarkryptonButton);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.CobradorkryptonComboBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GenerarPagosWebForms";
            this.Text = "GenerarPagosWebForms";
            this.Load += new System.EventHandler(this.GenerarPagosWebForms_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CobradorkryptonComboBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonDateTimePicker FHAinikryptonDateTimePicker;
        private Krypton.Toolkit.KryptonDateTimePicker FHAfinkryptonDateTimePicker;
        private Krypton.Toolkit.KryptonButton GenerarkryptonButton;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonComboBox CobradorkryptonComboBox;
    }
}