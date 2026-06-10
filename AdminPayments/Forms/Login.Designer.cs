namespace AdminPayments.Forms
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.ContraseñatextBox = new System.Windows.Forms.TextBox();
            this.IniciarSesionButton = new System.Windows.Forms.Button();
            this.kryptonPictureBox1 = new Krypton.Toolkit.KryptonPictureBox();
            this.Salirbutton = new System.Windows.Forms.Button();
            this.MostrarkryptonCheckBox = new Krypton.Toolkit.KryptonCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(106, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(106, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Contraseña";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(188, 53);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(121, 22);
            this.textBox1.TabIndex = 2;
            // 
            // ContraseñatextBox
            // 
            this.ContraseñatextBox.Location = new System.Drawing.Point(188, 92);
            this.ContraseñatextBox.Name = "ContraseñatextBox";
            this.ContraseñatextBox.PasswordChar = '●';
            this.ContraseñatextBox.Size = new System.Drawing.Size(121, 22);
            this.ContraseñatextBox.TabIndex = 3;
            // 
            // IniciarSesionButton
            // 
            this.IniciarSesionButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.IniciarSesionButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IniciarSesionButton.Location = new System.Drawing.Point(203, 139);
            this.IniciarSesionButton.Name = "IniciarSesionButton";
            this.IniciarSesionButton.Size = new System.Drawing.Size(152, 36);
            this.IniciarSesionButton.TabIndex = 5;
            this.IniciarSesionButton.Text = "Iniciar Sesión";
            this.IniciarSesionButton.UseVisualStyleBackColor = false;
            this.IniciarSesionButton.Click += new System.EventHandler(this.IniciarSesionButton_Click);
            // 
            // kryptonPictureBox1
            // 
            this.kryptonPictureBox1.BackgroundImage = global::AdminPayments.Properties.Resources._272456;
            this.kryptonPictureBox1.Image = global::AdminPayments.Properties.Resources._272456;
            this.kryptonPictureBox1.Location = new System.Drawing.Point(-4, 42);
            this.kryptonPictureBox1.Name = "kryptonPictureBox1";
            this.kryptonPictureBox1.Size = new System.Drawing.Size(104, 72);
            this.kryptonPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.kryptonPictureBox1.TabIndex = 6;
            this.kryptonPictureBox1.TabStop = false;
            this.kryptonPictureBox1.Click += new System.EventHandler(this.kryptonPictureBox1_Click);
            // 
            // Salirbutton
            // 
            this.Salirbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.Salirbutton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Salirbutton.Location = new System.Drawing.Point(45, 139);
            this.Salirbutton.Name = "Salirbutton";
            this.Salirbutton.Size = new System.Drawing.Size(152, 36);
            this.Salirbutton.TabIndex = 7;
            this.Salirbutton.Text = "Cancelar";
            this.Salirbutton.UseVisualStyleBackColor = false;
            this.Salirbutton.Click += new System.EventHandler(this.Salirbutton_Click);
            // 
            // MostrarkryptonCheckBox
            // 
            this.MostrarkryptonCheckBox.Location = new System.Drawing.Point(315, 92);
            this.MostrarkryptonCheckBox.Name = "MostrarkryptonCheckBox";
            this.MostrarkryptonCheckBox.Size = new System.Drawing.Size(90, 25);
            this.MostrarkryptonCheckBox.TabIndex = 8;
            this.MostrarkryptonCheckBox.Values.Text = "Mostrar";
            this.MostrarkryptonCheckBox.Click += new System.EventHandler(this.MostrarkryptonCheckBox_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 225);
            this.Controls.Add(this.MostrarkryptonCheckBox);
            this.Controls.Add(this.Salirbutton);
            this.Controls.Add(this.kryptonPictureBox1);
            this.Controls.Add(this.IniciarSesionButton);
            this.Controls.Add(this.ContraseñatextBox);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Login_FormClosing);
            this.Load += new System.EventHandler(this.Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox ContraseñatextBox;
        private System.Windows.Forms.Button IniciarSesionButton;
        private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox1;
        private System.Windows.Forms.Button Salirbutton;
        private Krypton.Toolkit.KryptonCheckBox MostrarkryptonCheckBox;
    }
}