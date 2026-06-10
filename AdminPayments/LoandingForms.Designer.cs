namespace AdminPayments
{
    partial class LoandingForms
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
            this.kryptonProgressBar1 = new Krypton.Toolkit.KryptonProgressBar();
            this.SuspendLayout();
            // 
            // kryptonProgressBar1
            // 
            this.kryptonProgressBar1.Location = new System.Drawing.Point(12, 12);
            this.kryptonProgressBar1.Name = "kryptonProgressBar1";
            this.kryptonProgressBar1.Size = new System.Drawing.Size(197, 26);
            this.kryptonProgressBar1.StateCommon.Back.Color1 = System.Drawing.Color.Fuchsia;
            this.kryptonProgressBar1.StateDisabled.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            this.kryptonProgressBar1.StateNormal.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.OneNote;
            this.kryptonProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.kryptonProgressBar1.TabIndex = 0;
            this.kryptonProgressBar1.TextBackdropColor = System.Drawing.Color.Empty;
            this.kryptonProgressBar1.TextShadowColor = System.Drawing.Color.Empty;
            this.kryptonProgressBar1.ValueBackColorStyle = Krypton.Toolkit.PaletteColorStyle.GlassPressedFull;
            this.kryptonProgressBar1.Values.Text = "";
            // 
            // LoandingForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(222, 51);
            this.ControlBox = false;
            this.Controls.Add(this.kryptonProgressBar1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoandingForms";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LoandingForms";
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonProgressBar kryptonProgressBar1;
    }
}