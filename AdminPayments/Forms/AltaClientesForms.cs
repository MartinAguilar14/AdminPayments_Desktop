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
using System.Xml.Linq;

namespace AdminPayments.Forms
{
    public partial class AltaClientesForms : KryptonForm
    {
        public string cadenaConexion;
        public DataTable dtCliente;
        public AltaClientesForms()
        {
            InitializeComponent();
            this.Text = "Alta Clientes";
        }

        private void AltaClientesForms_Load(object sender, EventArgs e)
        {
            try
            {
                if (dtCliente != null && dtCliente.Rows.Count == 1)
                {
                    DataRow row = dtCliente.Rows[0];

                    IdTextBox.Text = row["IDCLIENTE"].ToString();
                    NombrekryptonTextBox.Text = row["NOMBRES"].ToString();
                    AppelidoskryptonTextBox.Text = row["APELLIDOS"].ToString(); 
                    DireccionkryptonTextBox.Text = row["DIRECCION"].ToString();
                    TelefonokryptonTextBox.Text = row["TELEFONO"].ToString();
                    CorreokryptonTextBox.Text = row["CORREO"].ToString();
                    ReferenciakryptonTextBox.Text = row["REFERENCIA"].ToString();
                    ObservacioneskryptonTextBox.Text = row["OBSERVACIONES"].ToString();
                    ActivokryptonCheckBox.Checked = Convert.ToBoolean(row["ACTIVO"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaClientesForms_Load" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void AltaClientesForms_Shown(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaClientesForms_Shown" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void GuardarGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCampos())
                {
                    string nombre = NombrekryptonTextBox.Text;
                    string apellido = AppelidoskryptonTextBox.Text;
                    string direccion = DireccionkryptonTextBox.Text;
                    string telefono = TelefonokryptonTextBox.Text;
                    string Correo = CorreokryptonTextBox.Text;
                    string referencia = ReferenciakryptonTextBox.Text;
                    string observaciones = ObservacioneskryptonTextBox.Text;
                    bool Activo = ActivokryptonCheckBox.Checked;

                    if (string.IsNullOrEmpty(IdTextBox.Text))
                    {
                        using (SqlConnection con = new SqlConnection(cadenaConexion))
                        {
                            string sql = @"INSERT INTO CLIENTE (NOMBRES, APELLIDOS, DIRECCION, TELEFONO, CORREO, REFERENCIA, OBSERVACIONES, ACTIVO)
                           VALUES (@NOMBRE, @APELLIDO, @DIRECCION, @TELEFONO, @CORREO, @REFERENCIA, @OBSERVACIONES, @ACTIVO)";

                            SqlCommand cmd = new SqlCommand(sql, con);
                            cmd.Parameters.AddWithValue("@NOMBRE", nombre);
                            cmd.Parameters.AddWithValue("@APELLIDO", apellido);
                            cmd.Parameters.AddWithValue("@DIRECCION", direccion);
                            cmd.Parameters.AddWithValue("@TELEFONO", telefono);
                            cmd.Parameters.AddWithValue("@CORREO", Correo);
                            cmd.Parameters.AddWithValue("@REFERENCIA", referencia);
                            cmd.Parameters.AddWithValue("@OBSERVACIONES", observaciones);
                            cmd.Parameters.AddWithValue("@ACTIVO", Activo);

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Guardado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        limpiarCampos();
                    }
                    else
                    {
                        int idCliente = Convert.ToInt32(IdTextBox.Text);

                        using (SqlConnection con = new SqlConnection(cadenaConexion))
                        {
                            string sql = @"UPDATE CLIENTE SET NOMBRES = @NOMBRE, APELLIDOS = @APELLIDO, DIRECCION = @DIRECCION, TELEFONO = @TELEFONO, CORREO = @CORREO, REFERENCIA = @REFERENCIA, OBSERVACIONES = @OBSERVACIONES, ACTIVO = @ACTIVO
                            WHERE IDCLIENTE = @IDCLIENTE";

                            SqlCommand cmd = new SqlCommand(sql, con);
                            cmd.Parameters.AddWithValue("@NOMBRE", nombre);
                            cmd.Parameters.AddWithValue("@APELLIDO", apellido);
                            cmd.Parameters.AddWithValue("@DIRECCION", direccion);
                            cmd.Parameters.AddWithValue("@TELEFONO", telefono);
                            cmd.Parameters.AddWithValue("@CORREO", Correo);
                            cmd.Parameters.AddWithValue("@REFERENCIA", referencia);
                            cmd.Parameters.AddWithValue("@OBSERVACIONES", observaciones);
                            cmd.Parameters.AddWithValue("@ACTIVO", Activo);
                            cmd.Parameters.AddWithValue("@IDCLIENTE", idCliente);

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
                MessageBox.Show("GuardarGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                MessageBox.Show("SalirRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void limpiarCampos()
        {
            IdTextBox.Text = string.Empty;
            NombrekryptonTextBox.Text = string.Empty;
            AppelidoskryptonTextBox.Text = string.Empty;
            DireccionkryptonTextBox.Text = string.Empty;
            TelefonokryptonTextBox.Text = string.Empty;
            CorreokryptonTextBox.Text = string.Empty;
            ReferenciakryptonTextBox.Text = string.Empty;
            ObservacioneskryptonTextBox.Text = string.Empty;
            ActivokryptonCheckBox.Checked = false;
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

            if (string.IsNullOrEmpty(AppelidoskryptonTextBox.Text))
            {
                errorProvider1.SetError(AppelidoskryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(AppelidoskryptonTextBox, string.Empty);
            }

            if (string.IsNullOrEmpty(DireccionkryptonTextBox.Text))
            {
                errorProvider1.SetError(DireccionkryptonTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(DireccionkryptonTextBox, string.Empty);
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

            if (!ActivokryptonCheckBox.Checked)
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
    }
}
