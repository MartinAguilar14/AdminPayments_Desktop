using AdminPayments.Classes;
using Krypton.Toolkit;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments.Forms
{
    public partial class CorteDeCajaWebForms : KryptonForm
    {
        private PagosPorCobrador dataGlobal;
        private string cadenaConexion;
        public CorteDeCajaWebForms()
        {
            InitializeComponent();
        }

        private void CorteDeCajaWebForms_Load(object sender, EventArgs e)
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            CargarCobradores();
        }

        private void CargarDatos(string json)
        {
            try
            {
                dataGlobal = JsonConvert.DeserializeObject<PagosPorCobrador>(json);

                if (dataGlobal == null) return;

                // 🔹 KPIs
                FechaCortekryptonDateTimePicker.Value = dataGlobal.FechaExportacion;
                CobradorkryptonComboBox.SelectedValue = dataGlobal.IdCobrador;
                TotalCobradokryptonTextBox.Text = dataGlobal.TotalPagos.ToString("C");
                TotalPagoskryptonTextBox1.Text = dataGlobal.CantidadPagos.ToString();

                // 🔹 DETALLE DE PAGOS (GRID ABAJO)
                var detalle = dataGlobal.Clientes
                    .SelectMany(c => c.Prestamos
                        .SelectMany(p => p.Pagos
                            .Where(x => x.Pagado)
                            .Select(x => new
                            {
                                Cliente = c.NombreCliente + " " + c.ApellidoCliente,
                                x.IdCliente,
                                x.IdPrestamo,
                                x.NumeroPago,
                                Fecha = x.FechaPagado,
                                Total = x.total,
                                x.Pagado
                            })
                        )
                    )
                    .ToList();

                DetalleskryptonDataGridView.DataSource = detalle;

                // 🔹 RESUMEN POR CLIENTE (GRID ARRIBA)
                var resumen = dataGlobal.Clientes
                    .SelectMany(c => c.Prestamos
                        .SelectMany(p => p.Pagos
                            .Where(x => x.Pagado)
                            .Select(x => new
                            {
                                IdCliente = c.IdCliente,
                                Nombre = c.NombreCliente + " " + c.ApellidoCliente,
                                Pago = x
                            })
                        )
                    )
                    .GroupBy(x => new { x.IdCliente, x.Nombre })
                    .Select(g => new
                    {
                        Cliente = g.Key.Nombre,
                        Pagos = g.Count(),
                        Total = g.Sum(x => x.Pago.total)
                    })
                    .ToList();

                ResumenkryptonDataGridView.DataSource = resumen;

                // 🔹 TOTAL CLIENTES
                TotalClienteskryptonTextBox.Text = " " + resumen.Count.ToString();

                //MessageBox.Show("Cargado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer JSON: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void FinalizarkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                ProcesarCorte(dataGlobal);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void ProcesarCorte(PagosPorCobrador dataGlobal)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 🔹 1. ACTUALIZAR PAGOS
                    ActualizarPagos(dataGlobal, conn, tran);

                    // 🔹 2. GUARDAR CORTE
                    GuardarCorteInterno(dataGlobal, conn, tran);

                    tran.Commit();

                    MessageBox.Show("Corte procesado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ActualizarPagos(PagosPorCobrador dataGlobal, SqlConnection conn, SqlTransaction tran)
        {
            var pagos = dataGlobal.Clientes
                .SelectMany(c => c.Prestamos)
                .SelectMany(p => p.Pagos)
                .Where(x => x.Pagado)
                .ToList();

            foreach (var pago in pagos)
            {
                SqlCommand cmd = new SqlCommand(@"
                    UPDATE PAGOS
                    SET 
                        Pagado = 1,
                        FechaPagado = @FechaPagado
                    WHERE IdPago = @IdPago AND Pagado = 0
                    ", conn, tran);

                cmd.Parameters.AddWithValue("@IdPago", pago.IdPago);

                DateTime fecha;
                if (DateTime.TryParse(pago.FechaPagado.ToString(), out fecha))
                    cmd.Parameters.AddWithValue("@FechaPagado", fecha);
                else
                    cmd.Parameters.AddWithValue("@FechaPagado", DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void GuardarCorteInterno(PagosPorCobrador dataGlobal, SqlConnection conn, SqlTransaction tran)
        {
            DateTime fecha = FechaCortekryptonDateTimePicker.Value;

            // VALIDAR DUPLICADO
            SqlCommand validar = new SqlCommand(@"
                IF EXISTS (
                    SELECT 1 FROM CORTE_CAJA 
                    WHERE FECHA = @FECHA AND ID_COBRADOR = @ID_COBRADOR
                )
                SELECT 1 ELSE SELECT 0
                ", conn, tran);

            validar.Parameters.AddWithValue("@FECHA", fecha.Date);
            validar.Parameters.AddWithValue("@ID_COBRADOR", dataGlobal.IdCobrador);

            int existe = (int)validar.ExecuteScalar();

            if (existe == 1)
                throw new Exception("Ya existe un corte para este cobrador con la misma fecha: " + fecha.ToShortDateString());

            // INSERT CORTE
            SqlCommand insert = new SqlCommand(@"
                INSERT INTO CORTE_CAJA
                (FECHA, ID_COBRADOR, NOMBRE_COBRADOR, TOTAL_COBRADO, TOTAL_PAGOS, TOTAL_CLIENTES)
                OUTPUT INSERTED.ID_CORTE
                VALUES
                (@FECHA, @ID_COBRADOR, @NOMBRE, @TOTAL, @PAGOS, @CLIENTES)
                ", conn, tran);

            insert.Parameters.AddWithValue("@FECHA", fecha);
            insert.Parameters.AddWithValue("@ID_COBRADOR", dataGlobal.IdCobrador);
            insert.Parameters.AddWithValue("@NOMBRE", dataGlobal.NombreCobrador);
            insert.Parameters.AddWithValue("@TOTAL", dataGlobal.TotalPagos);
            insert.Parameters.AddWithValue("@PAGOS", dataGlobal.CantidadPagos);

            int totalClientes = dataGlobal.Clientes
                .SelectMany(c => c.Prestamos)
                .SelectMany(p => p.Pagos)
                .Where(x => x.Pagado)
                .Select(x => x.IdCliente)
                .Distinct()
                .Count();

            insert.Parameters.AddWithValue("@CLIENTES", totalClientes);

            int idCorte = (int)insert.ExecuteScalar();

            // DETALLE
            var resumen = dataGlobal.Clientes
                .SelectMany(c => c.Prestamos
                    .SelectMany(p => p.Pagos
                        .Where(x => x.Pagado)
                        .Select(x => new
                        {
                            c.IdCliente,
                            Nombre = c.NombreCliente + " " + c.ApellidoCliente,
                            x.total
                        })
                    )
                )
                .GroupBy(x => new { x.IdCliente, x.Nombre })
                .Select(g => new
                {
                    g.Key.IdCliente,
                    g.Key.Nombre,
                    Pagos = g.Count(),
                    Total = g.Sum(x => x.total)
                })
                .ToList();

            foreach (var r in resumen)
            {
                SqlCommand detalle = new SqlCommand(@"
                    INSERT INTO CORTE_CAJA_DETALLE
                    (ID_CORTE, ID_CLIENTE, NOMBRE_CLIENTE, PAGOS, TOTAL)
                    VALUES
                    (@ID_CORTE, @ID_CLIENTE, @NOMBRE, @PAGOS, @TOTAL)
                    ", conn, tran);

                detalle.Parameters.AddWithValue("@ID_CORTE", idCorte);
                detalle.Parameters.AddWithValue("@ID_CLIENTE", r.IdCliente);
                detalle.Parameters.AddWithValue("@NOMBRE", r.Nombre);
                detalle.Parameters.AddWithValue("@PAGOS", r.Pagos);
                detalle.Parameters.AddWithValue("@TOTAL", r.Total);

                detalle.ExecuteNonQuery();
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

            CobradorkryptonComboBox.DataSource = dt;
            CobradorkryptonComboBox.DisplayMember = "NOMBRES"; // lo que ve el usuario
            CobradorkryptonComboBox.ValueMember = "IDCobrador";       // valor real
            CobradorkryptonComboBox.SelectedIndex = -1;
        }

        private async void SincronizarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            LoandingForms frm = new LoandingForms();
            try
            {
                frm.Show();
                await Task.Delay(100);

                if (CobradorkryptonComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un cobrador");
                }
                else
                {
                    String nombreCobrador = CobradorkryptonComboBox.Text;
                    string idCobrador = CobradorkryptonComboBox.SelectedValue.ToString();
                    await Task.Run(() =>
                    {

                        var drive = new GoogleDriveService();

                        //----------------------------------------
                        // CARPETA COBRADOR
                        //----------------------------------------

                        string carpetaCobrador = $"Cartera_{idCobrador}_{nombreCobrador}";
                        string folderId = drive.BuscarCarpeta(carpetaCobrador);

                        if (string.IsNullOrEmpty(folderId))
                        {
                            MessageBox.Show("Carpeta de cobrador no encontrada");
                            return;
                        }

                        //----------------------------------------
                        // EXPORTADASMOVIL
                        //----------------------------------------

                        string exportadasId = drive.BuscarCarpeta("ExportadasMovil", folderId);

                        if (string.IsNullOrEmpty(exportadasId))
                        {
                            MessageBox.Show("Carpeta de exportadas movil no encontrada");
                            return;
                        }

                        //----------------------------------------
                        // IMPORTADASDESKTOP
                        //----------------------------------------

                        string importadasId = drive.ObtenerOCrearCarpeta("CorteDeCaja", folderId);

                        //----------------------------------------
                        // ÚLTIMO JSON
                        //----------------------------------------

                        var archivo = drive.ObtenerUltimoArchivoJson(exportadasId);

                        if (archivo == null)
                        {
                            MessageBox.Show("No hay archivos pendientes");
                            return;
                        }

                        //----------------------------------------
                        // DESCARGAR JSON
                        //----------------------------------------

                        string json = drive.DescargarArchivoTexto(archivo.Id);

                        //----------------------------------------
                        // CARGAR
                        //----------------------------------------

                        this.Invoke(new Action(() =>
                        {
                            CargarDatos(json);
                        }));

                        //----------------------------------------
                        // MOVER ARCHIVO
                        //----------------------------------------

                        drive.MoverArchivo(archivo.Id, exportadasId, importadasId);
                    });

                    MessageBox.Show("Sincronización completada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer JSON: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                frm.Close();
            }
        }

        private void kryptonRibbonGroupButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cerrar " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private async void FinalizarRibbonGroupButton2_Click(object sender, EventArgs e)
        {
            LoandingForms frm = new LoandingForms();
            try
            {
                frm.Show();
                await Task.Delay(100);

                await Task.Run(() => ProcesarCorte(dataGlobal));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error finalizar corte " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                frm.Close();
            }
        }
    }
}
