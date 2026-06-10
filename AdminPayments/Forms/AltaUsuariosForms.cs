using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments.Forms
{
    public partial class AltaUsuariosForms : KryptonForm
    {
        private string cadenaConexion;
        public DataTable dtUsuarios;

        public AltaUsuariosForms()
        {
            InitializeComponent();
            this.Text = "Alta Usuarios";
        }

        private void MostrarCheckBox_Click(object sender, EventArgs e)
        {
            try
            {
                if (MostrarCheckBox.Checked)
                {
                    ContraseñakryptonTextBox.PasswordChar = '\0'; // Muestra texto
                }
                else
                {
                    ContraseñakryptonTextBox.PasswordChar = '●'; // Oculta texto
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("MostrarCheckBox_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void GuardarkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCampos())
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("GuardarkryptonRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void Save()
        {
            try
            {
                string Usuario = UsuariokryptonTextBox.Text;
                string contraseña = ContraseñakryptonTextBox.Text;
                string Correo = CorreokryptonTextBox.Text;
                DateTime fecha = FechakryptonDateTimePicker.Value;
                bool Activo = ActivokryptonCheckBox.Checked;

                if (string.IsNullOrEmpty(IdUsuariokryptonTextBox.Text))
                {
                    using (SqlConnection con = new SqlConnection(cadenaConexion))
                    {
                        string sql = @"INSERT INTO USUARIOS (USUARIO, Correo, CONTRASEÑA, FECHACREACION, ACTIVO)
                        Values (@Usuario, @Correo, @contraseña, @fecha, @Activo)";

                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@Usuario", Usuario);
                        cmd.Parameters.AddWithValue("@contraseña", contraseña);
                        cmd.Parameters.AddWithValue("@Correo", Correo);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@Activo", Activo);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Guardado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();

                } else 
                {
                    int idusuario = Convert.ToInt16(IdUsuariokryptonTextBox.Text);

                    using (SqlConnection con = new SqlConnection(cadenaConexion))
                    {
                        string sql = @"UPDATE USUARIOS SET USUARIO = @USUARIO, CORREO = @Correo, CONTRASEÑA = @contraseña, FECHACREACION = @fecha, ACTIVO = @Activo 
                        WHERE IDUSUARIO = @idusuario";

                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@Usuario", Usuario);
                        cmd.Parameters.AddWithValue("@contraseña", contraseña);
                        cmd.Parameters.AddWithValue("@Correo", Correo);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@Activo", Activo);
                        cmd.Parameters.AddWithValue("@idusuario", idusuario);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Actualizado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }                

            }
            catch (Exception ex)
            {
                MessageBox.Show("Save: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void AltaUsuariosForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;

                if (cadenaConexion == null)
                {
                    MessageBox.Show("No se pudo obtener la cadena de conexión.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    this.Close();
                }

                if (dtUsuarios != null && dtUsuarios.Rows.Count == 1)
                {
                    DataRow row = dtUsuarios.Rows[0];
                    IdUsuariokryptonTextBox.Text = row["IdUsuario"].ToString();
                    UsuariokryptonTextBox.Text = row["Usuario"].ToString();
                    CorreokryptonTextBox.Text = row["correo"].ToString();
                    ContraseñakryptonTextBox.Text = row["Contraseña"].ToString();
                    FechakryptonDateTimePicker.Value = (DateTime)row["FechaCreacion"];
                    ActivokryptonCheckBox.Checked = (bool)row["Activo"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaCobradorForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public bool ValidarCampos()
        {
            bool correcto = true;
            if (string.IsNullOrEmpty(UsuariokryptonTextBox.Text))
            {
                errorProvider1.SetError(UsuariokryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(UsuariokryptonTextBox, string.Empty);
            }

            if (string.IsNullOrEmpty(ContraseñakryptonTextBox.Text))
            {
                errorProvider1.SetError(ContraseñakryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(ContraseñakryptonTextBox, string.Empty);
            }

            if (ActivokryptonCheckBox.Checked == false)
            {
                errorProvider1.SetError(ActivokryptonCheckBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(ActivokryptonCheckBox, string.Empty);
            }

            return correcto;
        }

        public void LimpiarCampos()
        {
            UsuariokryptonTextBox.Text = "";
            ContraseñakryptonTextBox.Text = "";
            CorreokryptonTextBox.Text = "";
            FechakryptonDateTimePicker.Value = DateTime.Now;
            ActivokryptonCheckBox.Checked = false;
            MostrarCheckBox.Checked = false;
        }

        private void SalirkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
