using Krypton.Toolkit;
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
    public partial class AltaPagosForms : KryptonForm
    {
        private string cadenaConexion;
        public DataTable dtpagos;

        public AltaPagosForms()
        {
            InitializeComponent();
            this.Text = "Alta Pagos";
        }

        private void AltaPagosForms_Load(object sender, EventArgs e)
        {
            try
            {
                if (dtpagos != null && dtpagos.Rows.Count > 0)
                {
                    DataRow row = dtpagos.Rows[0];

                    IdPagokryptonTextBox.Text = row["IDPAGO"].ToString();
                    PrestamokryptonComboBox.SelectedValue = row["IDPRESTAMO"].ToString();
                    CobradorkryptonComboBox.SelectedValue = row["IDCOBRADOR"].ToString();
                    ClientekryptonComboBox.SelectedValue = row["IDCLIENTE"].ToString();
                    NumPagokryptonNumericUpDown.Value = Convert.ToDecimal(row["NUMEROPAGO"]);
                    TotalkryptonNumericUpDown.Value = Convert.ToDecimal(row["TOTAL"]);
                    if (row["FECHAPAGADO"] != DBNull.Value)
                        FechaPagadokryptonDateTimePicker.Value = Convert.ToDateTime(row["FECHAPAGADO"]);
                    else
                        FechaPagadokryptonDateTimePicker.Checked = false;

                    if (row["FECHADELPAGO"] != DBNull.Value)
                        FechaPagokryptonDateTimePicker.Value = Convert.ToDateTime(row["FECHADELPAGO"]);
                    else
                        FechaPagokryptonDateTimePicker.Checked = false;

                    AtrasadokryptonCheckBox.Checked = Convert.ToBoolean(row["ESATRASADO"]);
                    PagadokryptonCheckBox.Checked = Convert.ToBoolean(row["PAGADO"]);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaPagosForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
        }

        private void AltaPagosForms_Shown(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
                cargarClientes();
                cargarCobradores();
                cargarPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaPagosForms_Shown: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
        }

        private void GuardarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCampos())
                {
                    if (string.IsNullOrEmpty(IdPagokryptonTextBox.Text))
                    {
                        SavePagos();

                    }
                    else
                    {
                        int IdPago = Convert.ToInt16(IdPagokryptonTextBox.Text);
                        UpdatePagos(IdPago);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("GuardarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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


        private void SavePagos()
        {
            try
            {
                string idprestamo = PrestamokryptonComboBox.SelectedValue.ToString();
                string idcobrador = CobradorkryptonComboBox.SelectedValue.ToString();
                string idcliente = ClientekryptonComboBox.SelectedValue.ToString();
                decimal numeroPago = Convert.ToDecimal(NumPagokryptonNumericUpDown.Value);
                decimal totalPago = Convert.ToDecimal(TotalkryptonNumericUpDown.Value);

                DateTime? fechapagado, fechadelpago;
                if (FechaPagadokryptonDateTimePicker.Checked)
                    fechapagado = FechaPagadokryptonDateTimePicker.Value;
                else
                    fechapagado = null;
                
                if (FechaPagokryptonDateTimePicker.Checked)
                    fechadelpago = FechaPagokryptonDateTimePicker.Value;
                else
                    fechadelpago = null;

                bool esatrasado = AtrasadokryptonCheckBox.Checked;
                bool pagado = PagadokryptonCheckBox.Checked;

                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    string query = "INSERT INTO PAGOS (IDPRESTAMO, IDCOBRADOR, IDCLIENTE, NUMEROPAGO, TOTAL, FECHAPAGADO, FECHADELPAGO, ESATRASADO, PAGADO) " +
                                   "VALUES (@IDPRESTAMO, @IDCOBRADOR, @IDCLIENTE, @NUMEROPAGO, @TOTALPAGO, @FECHAPAGADO, @FECHADELPAGO, @ESATRASADO, @PAGADO)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IDPRESTAMO", idprestamo);
                        cmd.Parameters.AddWithValue("@IDCOBRADOR", idcobrador);
                        cmd.Parameters.AddWithValue("@IDCLIENTE", idcliente);
                        cmd.Parameters.AddWithValue("@NUMEROPAGO", numeroPago);
                        cmd.Parameters.AddWithValue("@TOTALPAGO", totalPago);
                        cmd.Parameters.Add("@FECHAPAGADO", SqlDbType.DateTime).Value = (object)fechapagado ?? DBNull.Value;
                        cmd.Parameters.Add("@FECHADELPAGO", SqlDbType.DateTime).Value = (object)fechadelpago ?? DBNull.Value;
                        cmd.Parameters.AddWithValue("@ESATRASADO", esatrasado);
                        cmd.Parameters.AddWithValue("@PAGADO", pagado);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Guardado Correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiarCampos();

            }
            catch (Exception)
            {
                throw;
            }
        }

        private void UpdatePagos(int IdPago)
        {
            try
            {
                string idprestamo = PrestamokryptonComboBox.SelectedValue.ToString();
                string idcobrador = CobradorkryptonComboBox.SelectedValue.ToString();
                string idcliente = ClientekryptonComboBox.SelectedValue.ToString();
                decimal numeroPago = Convert.ToDecimal(NumPagokryptonNumericUpDown.Value);
                decimal totalPago = Convert.ToDecimal(TotalkryptonNumericUpDown.Value);

                DateTime? fechapagado, fechadelpago;
                if (FechaPagadokryptonDateTimePicker.Checked)
                    fechapagado = FechaPagadokryptonDateTimePicker.Value;
                else
                    fechapagado = null;

                if (FechaPagokryptonDateTimePicker.Checked)
                    fechadelpago = FechaPagokryptonDateTimePicker.Value;
                else
                    fechadelpago = null;

                bool esatrasado = AtrasadokryptonCheckBox.Checked;
                bool pagado = PagadokryptonCheckBox.Checked;

                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    string query = "UPDATE PAGOS SET IDPRESTAMO = @IDPRESTAMO, IDCOBRADOR = @IDCOBRADOR, IDCLIENTE = @IDCLIENTE, NUMEROPAGO = @NUMEROPAGO, TOTAL = @TOTALPAGO, FECHAPAGADO = @FECHAPAGADO, FECHADELPAGO = @FECHADELPAGO, ESATRASADO = @ESATRASADO, PAGADO = @PAGADO " +
                                   "WHERE IdPago = @IdPago";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IDPRESTAMO", idprestamo);
                        cmd.Parameters.AddWithValue("@IDCOBRADOR", idcobrador);
                        cmd.Parameters.AddWithValue("@IDCLIENTE", idcliente);
                        cmd.Parameters.AddWithValue("@NUMEROPAGO", numeroPago);
                        cmd.Parameters.AddWithValue("@TOTALPAGO", totalPago);
                        cmd.Parameters.Add("@FECHAPAGADO", SqlDbType.DateTime).Value = (object)fechapagado ?? DBNull.Value;
                        cmd.Parameters.Add("@FECHADELPAGO", SqlDbType.DateTime).Value = (object)fechadelpago ?? DBNull.Value;
                        //cmd.Parameters.AddWithValue("@FECHADELPAGO", fechadelpago);
                        cmd.Parameters.AddWithValue("@ESATRASADO", esatrasado);
                        cmd.Parameters.AddWithValue("@PAGADO", pagado);
                        cmd.Parameters.AddWithValue("@IdPago", IdPago);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Actualizado Correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void cargarPrestamos()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    string query = "SELECT * FROM PRESTAMOS";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                PrestamokryptonComboBox.DataSource = dt;
                PrestamokryptonComboBox.DisplayMember = "IDPRESTAMO";
                PrestamokryptonComboBox.ValueMember = "IDPRESTAMO";
                PrestamokryptonComboBox.SelectedValue = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("cargarPrestamos: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void cargarCobradores()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    string query = "SELECT * FROM COBRADOR";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                CobradorkryptonComboBox.DataSource = dt;
                CobradorkryptonComboBox.DisplayMember = "NOMBRES";
                CobradorkryptonComboBox.ValueMember = "IDCOBRADOR";
                CobradorkryptonComboBox.SelectedValue = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("cargarCobradores: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void cargarClientes()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    string query = "SELECT * FROM CLIENTE";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                ClientekryptonComboBox.DataSource = dt;
                ClientekryptonComboBox.DisplayMember = "NOMBRES";
                ClientekryptonComboBox.ValueMember = "IDCLIENTE";
                ClientekryptonComboBox.SelectedValue = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("cargarClientes: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void limpiarCampos()
        {
            IdPagokryptonTextBox.Text = string.Empty;
            PrestamokryptonComboBox.SelectedIndex = -1;
            CobradorkryptonComboBox.SelectedIndex = -1;
            ClientekryptonComboBox.SelectedIndex = -1;
            NumPagokryptonNumericUpDown.Value = 0;
            TotalkryptonNumericUpDown.Value = 0;
            FechaPagadokryptonDateTimePicker.Value = DateTime.Now;
            FechaPagadokryptonDateTimePicker.Checked = false;   
            FechaPagokryptonDateTimePicker.Value = DateTime.Now;
            AtrasadokryptonCheckBox.Checked = false;
            PagadokryptonCheckBox.Checked = false;
        }

        public bool ValidarCampos()
        {
            bool correcto = true;
            if (PrestamokryptonComboBox.SelectedIndex == -1)
            {
                errorProvider1.SetError(PrestamokryptonComboBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(PrestamokryptonComboBox, string.Empty);
            }

            if (CobradorkryptonComboBox.SelectedIndex == -1)
            {
                errorProvider1.SetError(CobradorkryptonComboBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(CobradorkryptonComboBox, string.Empty);
            }

            if (ClientekryptonComboBox.SelectedIndex == -1)
            {
                errorProvider1.SetError(ClientekryptonComboBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(ClientekryptonComboBox, string.Empty);
            }

            if(NumPagokryptonNumericUpDown.Value <= 0)
            {
                errorProvider1.SetError(NumPagokryptonNumericUpDown, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(NumPagokryptonNumericUpDown, string.Empty);
            }

            if (TotalkryptonNumericUpDown.Value <= 0)
            {
                errorProvider1.SetError(TotalkryptonNumericUpDown, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(TotalkryptonNumericUpDown, string.Empty);
            }

            return correcto;
        }
    }
}
