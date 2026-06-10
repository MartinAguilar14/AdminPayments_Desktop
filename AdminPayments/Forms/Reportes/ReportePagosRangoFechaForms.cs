using ClosedXML.Excel;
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

namespace AdminPayments.Forms.Reportes
{
    public partial class ReportePagosRangoFechaForms : KryptonForm
    {
        private string cadenaConexion;
        private bool enejecucion = false;

        public ReportePagosRangoFechaForms()
        {
            InitializeComponent();
            this.Text = "Reporte de Pagos por rango de fecha";
        }

        private void ReportePagosRangoFechaForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ExportarExcelRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            
        }

        private async void BuscarkryptonButton_Click(object sender, EventArgs e)
        {
            try
            {
                enejecucion = true;

                var loading = new LoadingForm("Cargando pagos...");
                loading.Show();

                var dt = await ObtenerDetalle(FechaInicialDateTimePicker.Value, FechaFinalDateTimePicker.Value);

                PagoskryptonDataGridView.DataSource = dt;

                CalcularResumen(dt);

                loading.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("BuscarkryptonButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                enejecucion = false;
            }
        }

        private async Task<DataTable> ObtenerDetalle(DateTime inicio, DateTime fin)
        {
            DataTable dt = new DataTable();

            await Task.Run(() => {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                        SELECT 
                            C.Nombres + ' ' + C.Apellidos AS Cliente,
                            P.IdPrestamo,
                            PA.IdPago,
                            PA.NumeroPago,
                            PA.Total,
                            PA.FechaPagado,
                            P.MontoPrestamo,
                            P.NumeroTotalPagos,
                            (P.MontoPrestamo / P.NumeroTotalPagos) AS CapitalPorPago,
                            ((P.TotalAPagar - P.MontoPrestamo - ISNULL(P.ComicionAdicional,0)) / P.NumeroTotalPagos) AS InteresPorPago,
                            (ISNULL(P.ComicionAdicional,0) / P.NumeroTotalPagos) AS ComisionPorPago
                        FROM PAGOS PA
                        INNER JOIN PRESTAMOS P ON PA.IdPrestamo = P.IdPrestamo
                        INNER JOIN CLIENTE C ON P.IdCliente = C.IdCliente
                        WHERE 
                            PA.Pagado = 1
                            AND PA.FechaPagado BETWEEN @Inicio AND @Fin
                        ORDER BY PA.FechaPagado
                    ", conn);

                    cmd.Parameters.AddWithValue("@Inicio", inicio.Date);
                    cmd.Parameters.AddWithValue("@Fin", fin.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            });

            return dt;
        }


        private void CalcularResumen(DataTable dt)
        {
            decimal totalCobrado = 0;
            decimal capital = 0;
            decimal interes = 0;
            decimal comisiones = 0;

            foreach (DataRow row in dt.Rows)
            {
                totalCobrado += Convert.ToDecimal(row["Total"]);
                capital += Convert.ToDecimal(row["CapitalPorPago"]);
                interes += Convert.ToDecimal(row["InteresPorPago"]);
                comisiones += Convert.ToDecimal(row["ComisionPorPago"]);
            }

            decimal ganancia = interes;
            int cantidad = dt.Rows.Count;

            kryptonLabel3.Text = $"💵 Cobrado: {totalCobrado:C}";
            kryptonLabel4.Text = $"💰 Capital: {capital:C}";
            kryptonLabel5.Text = $"📈 Interés: {interes:C}";
            kryptonLabel6.Text = $"📈 Comisión: {comisiones:C}";
            kryptonLabel7.Text = $"🧾 Ganancia: {ganancia:C}";
            kryptonLabel8.Text = $"📊 Pagos: {cantidad}";

            kryptonLabel3.Visible = true;
            kryptonLabel4.Visible = true;
            kryptonLabel5.Visible = true;
            kryptonLabel6.Visible = true;
            kryptonLabel7.Visible = true;
            kryptonLabel8.Visible = true;
        }

        private void ExportarExcelRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {            
                var dt = (DataTable)PagoskryptonDataGridView.DataSource;

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos");
                    return;
                }

                ExportarExcel(dt);

            }
            catch (Exception ex)
            {
                MessageBox.Show("ExportarExcelRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void ExportarExcel(DataTable dt)
        {
            using (var wb = new XLWorkbook())
            {
                // =====================
                // 📊 HOJA RESUMEN
                // =====================
                var wsResumen = wb.Worksheets.Add("Resumen");

                decimal totalCobrado = dt.AsEnumerable().Sum(r => r.Field<decimal>("Total"));
                decimal capital = dt.AsEnumerable().Sum(r => r.Field<decimal>("CapitalPorPago"));
                decimal interes = dt.AsEnumerable().Sum(r => r.Field<decimal>("InteresPorPago"));
                decimal comicion = dt.AsEnumerable().Sum(r => r.Field<decimal>("ComisionPorPago"));

                wsResumen.Cell(1, 1).Value = "RESUMEN";
                wsResumen.Cell(3, 1).Value = "Cobrado";
                wsResumen.Cell(3, 2).Value = totalCobrado;

                wsResumen.Cell(4, 1).Value = "Capital";
                wsResumen.Cell(4, 2).Value = capital;

                wsResumen.Cell(5, 1).Value = "Interés";
                wsResumen.Cell(5, 2).Value = interes;

                wsResumen.Cell(6, 1).Value = "Comicion";
                wsResumen.Cell(6, 2).Value = comicion;

                wsResumen.Cell(7, 1).Value = "Ganancia";
                wsResumen.Cell(7, 2).Value = interes;

                wsResumen.Columns().AdjustToContents();

                // =====================
                // 📋 HOJA DETALLE
                // =====================
                var wsDetalle = wb.Worksheets.Add("Detalle");

                wsDetalle.Cell(1, 1).InsertTable(dt);

                wsDetalle.Columns().AdjustToContents();

                // =====================
                // 💾 GUARDAR
                // =====================
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                    sfd.FileName = "ReportePagos.xlsx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Reporte generado correctamente");
                    }
                }
            }
        }

        private void SalirkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
