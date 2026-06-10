using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments.Forms
{
    public partial class Login : Form
    {
        private string cadenaConexion;

        public Login()
        {
            InitializeComponent();
            this.Text = "Login";
        }

        private void Login_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
                Application.Exit();
        }

        private void IniciarSesionButton_Click(object sender, EventArgs e)
        {
            try
            {       
                string usr = textBox1.Text;
                string pass = ContraseñatextBox.Text;

                if (string.IsNullOrEmpty(usr) || string.IsNullOrEmpty(pass))
                {
                    throw new Exception("Usuario y Contraseña OBLIGATORIO");
                }

                if (IsValidLogin(usr, pass))
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    throw new Exception("Usuario o ContraseÑa INCORRECTO");
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void kryptonPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void MostrarkryptonCheckBox_Click(object sender, EventArgs e)
        {
            try
            {
                if (MostrarkryptonCheckBox.Checked)
                {
                    ContraseñatextBox.PasswordChar = '\0'; // Muestra texto
                }
                else
                {
                    ContraseñatextBox.PasswordChar = '●'; // Oculta texto
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("MostrarkryptonCheckBox_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Salirbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool IsValidLogin(string username, string password)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM Usuarios where Usuario = @Usuario AND Contraseña = @Contraseña ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@Usuario", username);
                    cmd.Parameters.AddWithValue("@Contraseña", password);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            if (dt != null && dt.Rows.Count > 0)
            {
                string validUsername = dt.Rows[0]["Usuario"].ToString();
                string validPassword = dt.Rows[0]["Contraseña"].ToString();
                return username == validUsername && password == validPassword;
            }
            else
            {
                return false;
            }
            
        }

        
    }
}
