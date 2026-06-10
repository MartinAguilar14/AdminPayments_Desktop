using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AdminPayments.Forms
{
    public partial class AltaPrestamos : KryptonForm
    {
        private string cadenaConexion;
        public DataTable dtPrestamos { get; set; }

        public AltaPrestamos()
        {
            InitializeComponent();
            this.Text = "Alta Prestamos";
        }

        private void kryptonLabel1_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel2_Click(object sender, EventArgs e)
        {

        }

        private void AltaPrestamos_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
                CargarClientes();
                CargarCobradores();

                if (dtPrestamos != null && dtPrestamos.Rows.Count > 0)
                {
                    DataRow row = dtPrestamos.Rows[0];

                    ClienteskryptonComboBox.SelectedValue = row["IDCLIENTE"];
                    PrestamoNumericUpDown.Value = Convert.ToDecimal(row["MontoPrestamo"]);
                    InteresNumericUpDown.Value = Convert.ToDecimal(row["TasaInteres"]);
                    PagosNumericUpDown.Value = Convert.ToInt16(row["NumeroTotalPagos"]);
                    AdicionalNumericUpDown.Value = Convert.ToDecimal(row["ComicionAdicional"]);
                    PeriodicidadComboBox.Text = row["Periodicidad"].ToString();
                    fhaInicioDateTimePicker.Value = Convert.ToDateTime(row["FechaInicio"]);
                    TotalTextBox.Text = row["TotalAPagar"].ToString();
                    CobradorComboBox.SelectedValue = row["IDCCobrador"];
                    PrimerPagokryptonDateTimePicker.Value = Convert.ToDateTime(row["FHAPrimerPago"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaPrestamos_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void CargarClientes()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "SELECT IDCliente, NOMBRES FROM Cliente";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }
            }

            ClienteskryptonComboBox.DataSource = dt;
            ClienteskryptonComboBox.DisplayMember = "NOMBRES"; // lo que ve el usuario
            ClienteskryptonComboBox.ValueMember = "IDCLIENTE";       // valor real
            ClienteskryptonComboBox.SelectedIndex = -1;
        }

        private void CargarCobradores()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "SELECT IDCobrador, NOMBRES, Apellidos FROM Cobrador";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }
            }

            CobradorComboBox.DataSource = dt;
            CobradorComboBox.DisplayMember = "NOMBRES"; // lo que ve el usuario
            CobradorComboBox.ValueMember = "IDCobrador";       // valor real
            CobradorComboBox.SelectedIndex = -1;
        }

        private void InteresNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                //decimal TotalPrestamo = PrestamoNumericUpDown.Value;
                //decimal interes = 0;
                //decimal Adicional = 0;
                //decimal.TryParse(PrestamoNumericUpDown.Value, out TotalPrestamo);

                GetTotalPrestado();

            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaPrestamos_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void GetTotalPrestado()
        {
            Decimal Total = (((PrestamoNumericUpDown.Value * (InteresNumericUpDown.Value / 100)) + PrestamoNumericUpDown.Value) + AdicionalNumericUpDown.Value);
            TotalTextBox.Text = Total.ToString();
        }

        private void PrestamoNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            GetTotalPrestado();
            //ValidarCampos();
        }

        private void AdicionalNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            GetTotalPrestado();
        }

        private void GuardarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCampos())
                {
                    if (string.IsNullOrEmpty(IdPrestamoTextBox.Text))
                    {
                        InsertPrestamo();
                        MessageBox.Show("Préstamo guardado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        limpiarCampos();
                    }
                    else
                    {
                        int id = Convert.ToInt32(IdPrestamoTextBox.Text);
                        EliminarPrestamo(id);
                        InsertPrestamo();
                        MessageBox.Show("Préstamo actualizado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AltaPrestamos_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void InsertPrestamo()
        {

            try
            {
                int IdCliente = Convert.ToInt16(ClienteskryptonComboBox.SelectedValue);
                Decimal Prestamo = PrestamoNumericUpDown.Value;
                Decimal Interes = InteresNumericUpDown.Value;
                int Pagos = Convert.ToInt16(PagosNumericUpDown.Value);
                decimal Adicional = AdicionalNumericUpDown.Value;
                string Periodicidad = PeriodicidadComboBox.Text;
                DateTime FechaIni = fhaInicioDateTimePicker.Value;
                decimal total = Convert.ToDecimal(TotalTextBox.Text);

                DateTime PrimerPago = PrimerPagokryptonDateTimePicker.Checked ? fhaInicioDateTimePicker.Value : PrimerPagokryptonDateTimePicker.Value;

                int IdCobrador = Convert.ToInt16(CobradorComboBox.SelectedValue);

                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        Decimal TotalPago = Math.Round(total / Pagos, 2);

                        int idPrestamo;
                        string sql = @"INSERT INTO Prestamos (IdCliente, MontoPrestamo, TasaInteres, NumeroTotalPagos, ComicionAdicional, Periodicidad, FechaInicio, TotalAPagar, FHAPrimerPago)
                               VALUES (@IdCliente, @Prestamo, @Interes, @Pagos, @Adicional, @Periodicidad, @FechaIni, @total, @FHAPrimerPago)
                               SELECT SCOPE_IDENTITY();";

                        using (SqlCommand cmd = new SqlCommand(sql, con, transaction))
                        {

                            cmd.Parameters.AddWithValue("@IdCliente", IdCliente);
                            cmd.Parameters.AddWithValue("@Prestamo", Prestamo);
                            cmd.Parameters.AddWithValue("@Interes", Interes);
                            cmd.Parameters.AddWithValue("@Pagos", Pagos);
                            cmd.Parameters.AddWithValue("@Adicional", Adicional);
                            cmd.Parameters.AddWithValue("@Periodicidad", Periodicidad);
                            cmd.Parameters.AddWithValue("@FechaIni", FechaIni);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@FHAPrimerPago", PrimerPago);

                            idPrestamo = Convert.ToInt32(cmd.ExecuteScalar());
                            //con.Open();
                            //cmd.ExecuteNonQuery();
                        }
                        DateTime fechaPago = PrimerPago;

                        if (!PrimerPagokryptonDateTimePicker.Checked)
                        {
                            // 🔥 NO eligió primer pago → calcular automático
                            if (Periodicidad == "Diario") fechaPago = FechaIni.AddDays(1);
                            else if (Periodicidad == "Semanal") fechaPago = FechaIni.AddDays(7);
                            else if (Periodicidad == "Quincenal") fechaPago = FechaIni.AddDays(15);
                            else if (Periodicidad == "Mensual") fechaPago = FechaIni.AddMonths(1);
                            else fechaPago = FechaIni;
                        }
                        else
                        {
                            // 🔥 Sí eligió → usar ese valor
                            fechaPago = PrimerPagokryptonDateTimePicker.Value;
                        }

                        for (int i = 1; i <= Pagos; i++)
                        {

                            if (i > 1)
                            {
                                if (Periodicidad == "Diario") fechaPago = fechaPago.AddDays(1);
                                if (Periodicidad == "Semanal") fechaPago = fechaPago.AddDays(7);
                                if (Periodicidad == "Quincenal") fechaPago = fechaPago.AddDays(15);
                                if (Periodicidad == "Mensual") fechaPago = fechaPago.AddMonths(1);
                            }

                            if (fechaPago.DayOfWeek == DayOfWeek.Sunday)
                            {
                                fechaPago = fechaPago.AddDays(1);
                            }

                            string sqlpagos = @"INSERT INTO PAGOS (IDPRESTAMO, IDCLIENTE, NUMEROPAGO, FECHAPAGADO, TOTAL, FECHADELPAGO, IDCOBRADOR)
                                    VALUES (@idPrestamo, @IdCliente, @NumeroDePago, null, @TotalPago, @fechaPago, @IdCobrador)";

                            using (SqlCommand cmdPago = new SqlCommand(sqlpagos, con, transaction))
                            {
                                cmdPago.Parameters.AddWithValue("@idPrestamo", idPrestamo);
                                cmdPago.Parameters.AddWithValue("@IdCliente", IdCliente);
                                cmdPago.Parameters.AddWithValue("@NumeroDePago", i);
                                cmdPago.Parameters.AddWithValue("@TotalPago", TotalPago);
                                cmdPago.Parameters.AddWithValue("@fechaPago", fechaPago);
                                //cmdPago.Parameters.AddWithValue("@fechaPago", fechaPago);
                                //cmdPago.Parameters.AddWithValue("@Estatus", "Pendiente");
                                cmdPago.Parameters.AddWithValue("@IdCobrador", IdCobrador);

                                cmdPago.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            catch (Exception ex)
            {
               throw new Exception("InsertPrestamo: " + ex.Message);
            }
        }

        public void EliminarPrestamo(int IdPrestamo)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "DELETE FROM PAGOS WHERE IDPRESTAMO = @IDPRESTAMO " +
                    "DELETE FROM Prestamos WHERE IDPRESTAMO = @IDPRESTAMO";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IDPRESTAMO", IdPrestamo);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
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
            if (ClienteskryptonComboBox.SelectedValue == null)
            {
                errorProvider1.SetError(ClienteskryptonComboBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(ClienteskryptonComboBox, string.Empty);
            }
            if (CobradorComboBox.SelectedValue == null)
            {
                errorProvider1.SetError(CobradorComboBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(CobradorComboBox, string.Empty);
            }
            if (PrestamoNumericUpDown.Value <= 0)
            {
                errorProvider1.SetError(PrestamoNumericUpDown, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(PrestamoNumericUpDown, string.Empty);
            }
            if (PagosNumericUpDown.Value <= 0)
            {
                errorProvider1.SetError(PagosNumericUpDown, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(PagosNumericUpDown, string.Empty);
            }
            if (string.IsNullOrEmpty(PeriodicidadComboBox.Text))
            {
                errorProvider1.SetError(PeriodicidadComboBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(PeriodicidadComboBox, string.Empty);
            }
            if (TotalTextBox.Text == "0" || string.IsNullOrEmpty(TotalTextBox.Text))
            {
                errorProvider1.SetError(TotalTextBox, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(TotalTextBox, string.Empty);
            }
            if (fhaInicioDateTimePicker.Value.Date == null)
            {
                errorProvider1.SetError(fhaInicioDateTimePicker, "Campo obligatorio");
                correcto = false;
            }
            else
            {
                errorProvider1.SetError(fhaInicioDateTimePicker, string.Empty);
            }

            return correcto;
            //if (errorProvider1.GetError(ClienteskryptonComboBox) == string.Empty &&
            //    errorProvider1.GetError(CobradorComboBox) == string.Empty &&
            //    errorProvider1.GetError(PrestamoNumericUpDown) == string.Empty &&
            //    errorProvider1.GetError(PagosNumericUpDown) == string.Empty &&
            //    errorProvider1.GetError(PeriodicidadComboBox) == string.Empty &&
            //    errorProvider1.GetError(TotalTextBox) == string.Empty &&
            //    errorProvider1.GetError(fhaInicioDateTimePicker) == string.Empty)
            //{
            //    GuardarRibbonGroupButton.Enabled = true;
            //}
            //else
            //{
            //    GuardarRibbonGroupButton.Enabled = false;
            //}
        }

        public void limpiarCampos()
        {
            ClienteskryptonComboBox.SelectedIndex = -1;
            CobradorComboBox.SelectedIndex = -1;
            PrestamoNumericUpDown.Value = 0;
            InteresNumericUpDown.Value = 0;
            PagosNumericUpDown.Value = 0;
            AdicionalNumericUpDown.Value = 0;
            PeriodicidadComboBox.SelectedIndex = -1;
            fhaInicioDateTimePicker.Value = DateTime.Now;
            TotalTextBox.Text = "0";
        }

        //private void PagosNumericUpDown_ValueChanged(object sender, EventArgs e)
        //{
        //    ValidarCampos();
        //}

        //private void PeriodicidadComboBox_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ValidarCampos();
        //}

        //private void fhaInicioDateTimePicker_ValueChanged(object sender, EventArgs e)
        //{
        //    ValidarCampos();
        //}

        //private void TotalTextBox_TextChanged(object sender, EventArgs e)
        //{
        //    ValidarCampos();
        //}

        //private void CobradorComboBox_TextChanged(object sender, EventArgs e)
        //{
        //    ValidarCampos();
        //}

        //private void ClienteskryptonComboBox_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ValidarCampos();
        //}
    }
}
