using ClosedXML.Excel;
using Krypton.Toolkit;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments.Forms.Reportes
{
    public partial class ReporteDeCortesForms : KryptonForm
    {
        private string cadenaConexion;
        private bool enejecucion = false;

        public ReporteDeCortesForms()
        {
            InitializeComponent();
            this.Text = "Reporte Corte de Caja";
        }

        private async void BuscarkryptonButton_Click(object sender, System.EventArgs e)
        {
            try
            {
                enejecucion = true;

                if (CobradorkryptonComboBox.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecciona un cobrador", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var loading = new LoadingForm("Cargando cortes de caja...");
                    loading.Show();

                    DataTable dt = await BuscarCortes();

                    DetallekryptonDataGridView.DataSource = null;

                    CorteskryptonDataGridView.DataSource = dt;

                    CalcularTotales(dt);

                    loading.Close();
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                enejecucion = false;
            }
        }

        private void ReporteDeCortesForms_Load(object sender, System.EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        private void ReporteDeCortesForms_Shown(object sender, System.EventArgs e)
        {
            try
            {
                cargarCobradores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ReporteDeCortesForms_Shown: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        private async Task<DataTable> BuscarCortes()
        {
            DataTable dt = new DataTable();

            DateTime fechaInicio = FechaIniciokryptonDateTimePicker.Value.Date;
            DateTime fechaFin = FechaFinalkryptonDateTimePicker.Value.Date;
            var cobrador = CobradorkryptonComboBox.SelectedValue ?? 0;

            await Task.Run(() =>
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                        SELECT 
                            ID_CORTE,
                            FECHA,
                            NOMBRE_COBRADOR,
                            TOTAL_COBRADO,
                            TOTAL_PAGOS,
                            TOTAL_CLIENTES
                        FROM CORTE_CAJA
                        WHERE FECHA BETWEEN @INI AND @FIN
                        AND (@COBRADOR = 0 OR ID_COBRADOR = @COBRADOR)
                        ORDER BY FECHA DESC
                        ", conn);

                    cmd.Parameters.AddWithValue("@INI", fechaInicio);
                    cmd.Parameters.AddWithValue("@FIN", fechaFin);
                    cmd.Parameters.AddWithValue("@COBRADOR", cobrador);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                
                    da.Fill(dt);                
                }
            });

            return dt;
        }

        private void CalcularTotales(DataTable dt)
        {
            int totalCortes = dt.Rows.Count;

            decimal totalCobrado = dt.AsEnumerable()
                .Sum(x => x.Field<decimal>("TOTAL_COBRADO"));

            int totalPagos = dt.AsEnumerable()
                .Sum(x => x.Field<int>("TOTAL_PAGOS"));

            TotalCorteskryptonTextBox.Text = totalCortes.ToString();
            TotalkryptonTextBox.Text = totalCobrado.ToString("C");
            PagoskryptonTextBox.Text = totalPagos.ToString();
        }

        private void CargarDetalle(int idCorte)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        NOMBRE_CLIENTE,
                        PAGOS,
                        TOTAL
                    FROM CORTE_CAJA_DETALLE
                    WHERE ID_CORTE = @ID
                    ", conn);

                cmd.Parameters.AddWithValue("@ID", idCorte);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DetallekryptonDataGridView.DataSource = dt;
            }
        }

        private void CorteskryptonDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int idCorte = Convert.ToInt32(
                CorteskryptonDataGridView.Rows[e.RowIndex].Cells["ID_CORTE"].Value);

            CargarDetalle(idCorte);
        }

        private void ExportarDataGrid(DataGridView dgv)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Cortes");

                    // 🔹 Encabezados
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                    }

                    // 🔹 Datos
                    for (int i = 0; i < dgv.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgv.Columns.Count; j++)
                        {
                            ws.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    // 🔥 Ajustar columnas
                    ws.Columns().AdjustToContents();

                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Archivo exportado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ExportarReporteCompleto(DataGridView dgvCortes, DataGridView dgvDetalle)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (var wb = new XLWorkbook())
            {
                // 📊 HOJA 1: RESUMEN
                var ws1 = wb.Worksheets.Add("Cortes");

                ws1.Cell("A1").Value = "REPORTE DE CORTES";
                ws1.Cell("A2").Value = "Fecha:";
                ws1.Cell("B2").Value = DateTime.Now;

                // KPIs
                ws1.Cell("A4").Value = "Total Cobrado:";
                ws1.Cell("B4").Value = TotalkryptonTextBox.Text;

                ws1.Cell("A5").Value = "Total Pagos:";
                ws1.Cell("B5").Value = PagoskryptonTextBox.Text;

                ws1.Cell("A6").Value = "Total Cortes:";
                ws1.Cell("B6").Value = TotalCorteskryptonTextBox.Text;

                // Tabla cortes
                ws1.Cell(8, 1).InsertTable(GetDataTable(dgvCortes));

                ws1.Columns().AdjustToContents();

                // 📋 HOJA 2: DETALLE
                var ws2 = wb.Worksheets.Add("Detalle");

                ws2.Cell(1, 1).Value = "DETALLE DE CORTE";

                ws2.Cell(3, 1).InsertTable(GetDataTable(dgvDetalle));

                ws2.Columns().AdjustToContents();

                wb.SaveAs(sfd.FileName);
            }

            MessageBox.Show("Reporte exportado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private DataTable GetDataTable(DataGridView dgv)
        {
            DataTable dt = new DataTable();

            foreach (DataGridViewColumn col in dgv.Columns)
                dt.Columns.Add(col.HeaderText);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    DataRow dr = dt.NewRow();

                    for (int i = 0; i < dgv.Columns.Count; i++)
                        dr[i] = row.Cells[i].Value;

                    dt.Rows.Add(dr);
                }
            }

            return dt;
        }

        private void ExportarExcelRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtcortes = GetDataTable(CorteskryptonDataGridView);

                if (dtcortes != null && dtcortes.Rows.Count <= 0)
                {
                    throw new Exception("No hay datos para exportar");
                }
                else
                {
                    ExportarReporteCompleto(CorteskryptonDataGridView, DetallekryptonDataGridView);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ExportarExcel: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SalirkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("SalirkryptonRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
