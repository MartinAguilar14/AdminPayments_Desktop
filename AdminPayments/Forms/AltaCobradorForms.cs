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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AdminPayments.Forms
{
    public partial class AltaCobradorForms : KryptonForm
    {
        private string cadenaConexion;
        public DataTable dtCobrador;

        public AltaCobradorForms()
        {
            InitializeComponent();
            this.Text = "Alta Cobrador";
        }

        private void AltaCobradorForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;

                if (cadenaConexion == null)
                {
                    MessageBox.Show("No se pudo obtener la cadena de conexión.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    this.Close();
                }

                if (dtCobrador != null && dtCobrador.Rows.Count == 1)
                {
                    DataRow row = dtCobrador.Rows[0];
                    IdCobradorkryptonTextBox.Text = row["IDCOBRADOR"].ToString();
                    NombrekryptonTextBox.Text = row["NOMBRES"].ToString();
                    ApellidoskryptonTextBox.Text = row["APELLIDOS"].ToString();
                    DireccionkryptonTextBox.Text = row["DIRECCION"].ToString();
                    TelefonokryptonTextBox.Text = row["NUMEROTELEFONO"].ToString();
                    CorreokryptonTextBox.Text = row["CORREO"].ToString();
                    ObservacioneskryptonTextBox.Text = row["OBSERVACIONES"].ToString();
                    UsuarioKryptonTextBox.Text = row["Usuario"].ToString();
                    PassKryptonTextBox.Text = row["Contraseña"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaCobradorForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void GuardarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCampos())
                {
                    string nombre = NombrekryptonTextBox.Text;
                    string apellido = ApellidoskryptonTextBox.Text;
                    string direccion = DireccionkryptonTextBox.Text;
                    string telefono = TelefonokryptonTextBox.Text;
                    string Correo = CorreokryptonTextBox.Text;
                    string observaciones = ObservacioneskryptonTextBox.Text;
                    string Usuario = UsuarioKryptonTextBox.Text;
                    string pass = PassKryptonTextBox.Text;
                    

                    if (string.IsNullOrEmpty(IdCobradorkryptonTextBox.Text))
                    {
                        using (SqlConnection con = new SqlConnection(cadenaConexion))
                        {
                            string sql = @"INSERT INTO Cobrador (NOMBRES, APELLIDOS, DIRECCION, NUMEROTELEFONO, CORREO, OBSERVACIONES, USUARIO, CONTRASEÑA)
                           VALUES (@NOMBRE, @APELLIDO, @DIRECCION, @TELEFONO, @CORREO, @OBSERVACIONES, @USUARIO, @PASS)";

                            SqlCommand cmd = new SqlCommand(sql, con);
                            cmd.Parameters.AddWithValue("@NOMBRE", nombre);
                            cmd.Parameters.AddWithValue("@APELLIDO", apellido);
                            cmd.Parameters.AddWithValue("@DIRECCION", direccion);
                            cmd.Parameters.AddWithValue("@TELEFONO", telefono);
                            cmd.Parameters.AddWithValue("@CORREO", Correo);
                            cmd.Parameters.AddWithValue("@OBSERVACIONES", observaciones);
                            cmd.Parameters.AddWithValue("@USUARIO", Usuario);
                            cmd.Parameters.AddWithValue("@PASS", pass);

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Guardado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                    }
                    else
                    {
                        int IdCobrador = Convert.ToInt32(IdCobradorkryptonTextBox.Text);

                        using (SqlConnection con = new SqlConnection(cadenaConexion))
                        {
                            string sql = @"UPDATE COBRADOR SET NOMBRES = @NOMBRE, APELLIDOS = @APELLIDO, DIRECCION = @DIRECCION, NUMEROTELEFONO = @TELEFONO, CORREO = @CORREO, OBSERVACIONES = @OBSERVACIONES,
                            USUARIO = @USUARIO, CONTRASEÑA = @PASS 
                            WHERE IdCobrador = @IdCobrador";

                            SqlCommand cmd = new SqlCommand(sql, con);
                            cmd.Parameters.AddWithValue("@NOMBRE", nombre);
                            cmd.Parameters.AddWithValue("@APELLIDO", apellido);
                            cmd.Parameters.AddWithValue("@DIRECCION", direccion);
                            cmd.Parameters.AddWithValue("@TELEFONO", telefono);
                            cmd.Parameters.AddWithValue("@CORREO", Correo);
                            cmd.Parameters.AddWithValue("@OBSERVACIONES", observaciones);
                            cmd.Parameters.AddWithValue("@USUARIO", Usuario);
                            cmd.Parameters.AddWithValue("@PASS", pass);

                            cmd.Parameters.AddWithValue("@IdCobrador", IdCobrador);

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Actualizado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
      
            }
            catch (Exception ex)
            {
                MessageBox.Show("GuardarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void LimpiarCampos()
        {
            try
            {
                IdCobradorkryptonTextBox.Text = string.Empty;
                NombrekryptonTextBox.Text = string.Empty;
                ApellidoskryptonTextBox.Text = string.Empty;
                DireccionkryptonTextBox.Text = string.Empty;
                TelefonokryptonTextBox.Text = string.Empty;
                CorreokryptonTextBox.Text = string.Empty;
                ObservacioneskryptonTextBox.Text = string.Empty;
                UsuarioKryptonTextBox.Text = string.Empty;
                PassKryptonTextBox.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("LimpiarCampos: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void SalirRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("SalirRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public bool ValidarCampos()
        {
            bool correcto = true;
            if (string.IsNullOrEmpty(NombrekryptonTextBox.Text))
            {
                errorProvider1.SetError(NombrekryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(NombrekryptonTextBox, string.Empty);
            }

            if (string.IsNullOrEmpty(ApellidoskryptonTextBox.Text))
            {
                errorProvider1.SetError(ApellidoskryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(ApellidoskryptonTextBox, string.Empty);
            }

            if (string.IsNullOrEmpty(TelefonokryptonTextBox.Text))
            {
                errorProvider1.SetError(TelefonokryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(TelefonokryptonTextBox, string.Empty);
            }

            if (string.IsNullOrEmpty(UsuarioKryptonTextBox.Text))
            {
                errorProvider1.SetError(UsuarioKryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(UsuarioKryptonTextBox, string.Empty);
            }

            if (string.IsNullOrEmpty(PassKryptonTextBox.Text))
            {
                errorProvider1.SetError(PassKryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(PassKryptonTextBox, string.Empty);
            }

            return correcto;
        }
    }
}
