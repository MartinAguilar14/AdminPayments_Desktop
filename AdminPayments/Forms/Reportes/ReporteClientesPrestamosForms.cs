using AdminPayments.Classes;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Vml;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments.Forms.Reportes
{
    public partial class ReporteClientesPrestamosForms : KryptonForm
    {
        private string cadenaConexion;
        int porcentajeBarra = 0;
        bool bloqueandoEvento = false;
        bool enejecucion = false;
        public ReporteClientesPrestamosForms()
        {
            InitializeComponent();
            this.Text = "Reporte Historial por Cliente";
        }

        private void ReporteClientesPrestamosForms_Load(object sender, System.EventArgs e)
        {
            try
            {
                cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
                CargarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ReporteClientesPrestamosForms_Load" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void CargarClientes()
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT IdCliente, Nombres + ' ' + Apellidos AS Nombre
                    FROM CLIENTE
                    ", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ClientekryptonComboBox.DataSource = dt;
                ClientekryptonComboBox.DisplayMember = "Nombre";
                ClientekryptonComboBox.ValueMember = "IdCliente";
            }
        }

        private async Task CargarArbolCliente(int idCliente)
        {
            tvCartera.Nodes.Clear();
            TreeNode nodoCliente = null;
            TreeNode nodoPrestamo = null;
            await Task.Run(() =>
            {

            
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();

                    string query = @"SELECT 
                            C.IdCliente,
                            C.Nombres,
                            C.Apellidos,
                            C.Telefono,
                            c.Direccion,
                            P.IdPrestamo,
                            P.TotalAPagar,
                            p.periodicidad,
                            p.MontoPrestamo,
                            ISNULL(p.ComicionAdicional,0) AS ComisionAdicional,
                            PA.IdPago,
                            PA.NumeroPago,
                            PA.Total,
                            PA.Pagado,
                            PA.FechaDelPago
                        FROM CLIENTE C
                        INNER JOIN PRESTAMOS P ON C.IdCliente = P.IdCliente
                        INNER JOIN PAGOS PA ON P.IdPrestamo = PA.IdPrestamo
                        WHERE C.IdCliente = @IdCliente
                        ORDER BY P.IdPrestamo, PA.NumeroPago";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                    var reader = cmd.ExecuteReader();

                    int prestamoActual = -1;

                    while (reader.Read())
                    {
                        // 👤 CLIENTE
                        if (nodoCliente == null)
                        {
                            string nombre = reader["Nombres"] + " " + reader["Apellidos"];

                            nodoCliente = new TreeNode($"👤 {nombre}");

                            // 🔥 AQUÍ ESTABA EL ERROR
                            nodoCliente.Tag = new
                            {
                                IdCliente = reader["IdCliente"],
                                Nombre = nombre,
                                Telefono = reader["Telefono"],
                                Direccion = reader["Direccion"]
                            };
                        }

                        int idPrestamo = Convert.ToInt32(reader["IdPrestamo"]);

                        // 💰 PRÉSTAMO
                        if (idPrestamo != prestamoActual)
                        {
                            prestamoActual = idPrestamo;

                            decimal total = Convert.ToDecimal(reader["TotalAPagar"]);

                            nodoPrestamo = new TreeNode(
                                $"💰 Préstamo #{idPrestamo} - {total:C}"
                            );

                            // 🔥 TAG PRÉSTAMO
                            nodoPrestamo.Tag = new
                            {
                                IdPrestamo = idPrestamo,
                                Total = total,
                                Periodicidad = reader["periodicidad"],
                                MontoPrestamo = reader["MontoPrestamo"],
                                ComisionAdicional = reader["ComisionAdicional"]
                            };

                            nodoCliente.Nodes.Add(nodoPrestamo);
                        }

                        // 💳 PAGO
                        int numeroPago = Convert.ToInt32(reader["NumeroPago"]);
                        decimal monto = Convert.ToDecimal(reader["Total"]);
                        bool pagado = Convert.ToBoolean(reader["Pagado"]);
                        DateTime fecha = Convert.ToDateTime(reader["FechaDelPago"]);

                        string estado = "";
                        Color color = Color.Orange;

                        if (pagado)
                        {
                            estado = "PAGADO";
                            color = Color.Green;
                        }
                        else if (fecha < DateTime.Today)
                        {
                            estado = "ATRASADO";
                            color = Color.Red;
                        }
                        else if (fecha == DateTime.Today)
                        {
                            estado = "HOY";
                            color = Color.Orange;
                        }
                        else
                        {
                            estado = "PRÓXIMO";
                            color = Color.Gray;
                        }

                        TreeNode nodoPago = new TreeNode(
                            $"Pago #{numeroPago} | {fecha:dd/MM/yyyy} | {monto:C} | {estado}"
                        );

                        nodoPago.ForeColor = color;

                        // 🔥 TAG PAGO
                        nodoPago.Tag = new
                        {
                            IdPago = reader["IdPago"],
                            NumeroPago = numeroPago,
                            Monto = monto,
                            Fecha = fecha,
                            Estado = estado,
                            Pagado = pagado
                        };

                        nodoPrestamo.Nodes.Add(nodoPago);
                    }

                    reader.Close();

                    //if (nodoCliente != null)
                    //{
                    //    tvCartera.Nodes.Add(nodoCliente);
                    //    nodoCliente.Expand();
                    //}
                }
            });

            if (nodoCliente != null)
            {
                tvCartera.Nodes.Add(nodoCliente);
                nodoCliente.Expand();
            }
        }
        private async void BuscarkryptonButton_Click(object sender, EventArgs e)
        {
            try
            {
                enejecucion = true;

                ocultarTextos();

                var loading = new LoadingForm("Cargando Informacion del cliente...");
                loading.Show();

                if (ClientekryptonComboBox.SelectedValue == null)
                {
                    loading.Close();
                    return;
                }
                if (!(ClientekryptonComboBox.SelectedValue is int))
                {
                    loading.Close();
                    return;
                }

                int idCliente = (int)ClientekryptonComboBox.SelectedValue;

                await CargarArbolCliente(idCliente);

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

        private void ocultarTextos()
        {
            text1.Visible = false;
            text2.Visible = false;
            text3.Visible = false;
            text4.Visible = false;
            text5.Visible = false;
            kryptonTextBox1.Visible = false;
            kryptonTextBox2.Visible = false;
            kryptonTextBox3.Visible = false;
            kryptonTextBox4.Visible = false;
            kryptonTextBox5.Visible = false;
            kryptonTextBox6.Visible = false;
            kryptonTextBox7.Visible = false;
            kryptonTextBox8.Visible = false;
            kryptonTextBox9.Visible = false;
            kryptonTextBox10.Visible = false;
            kryptonTextBox11.Visible = false;
            kryptonTextBox12.Visible = false;
            kryptonTextBox13.Visible = false;
            kryptonTextBox14.Visible = false;
        }

        private void tvCartera_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                dynamic data = e.Node.Tag;

                if (data == null) return;

                // 👤 CLIENTE
                if (data.GetType().GetProperty("Telefono") != null)
                {
                    MostrarCliente(data);
                    CalcularTotalesDesdeTree(); // 🔥 GLOBAL
                }
                // 💰 PRÉSTAMO
                else if (data.GetType().GetProperty("Total") != null && data.GetType().GetProperty("IdPrestamo") != null)
                {
                    MostrarPrestamo(data);
                    CalcularTotalesPorPrestamo(e.Node); // 🔥 SOLO ESTE PRÉSTAMO
                }
                // 💳 PAGO
                else
                {
                    MostrarPago(data);

                    // 🔥 opcional: mostrar totales del préstamo al que pertenece
                    if (e.Node.Parent != null)
                    {
                        CalcularTotalesPorPrestamo(e.Node.Parent);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("tvCartera_AfterSelect" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void MostrarCliente(dynamic c)
        {
            text1.Visible = true;
            text1.Text = "CLIENTE";

            text2.Visible = true;
            text2.Text = c.Nombre;

            text3.Visible = true;
            text3.Text = $"Teléfono: {c.Telefono}";

            text4.Visible = true;
            text4.Text = $"Dirección: {c.Direccion}";

            CalcularTotalesDesdeTree();

        }

        private void MostrarPrestamo(dynamic p)
        {
            text1.Visible = true;
            text1.Text = "PRÉSTAMO";

            text2.Visible = true;
            text2.Text = $"Préstamo #{p.IdPrestamo}";

            text3.Visible = true;
            text3.Text = $"Total: {p.Total:C}";

            text4.Visible = true;
            text4.Text = $"Periodicidad: {p.Periodicidad}";

            CalcularTotalesDesdeTree();
        }

        private void MostrarPago(dynamic pago)
        {
            text1.Visible = true;
            text1.Text = "PAGO";

            text2.Visible = true;
            text2.Text = $"Pago #{pago.NumeroPago}";

            text3.Visible = true;
            text3.Text = $"Monto: {pago.Monto:C}";

            text4.Visible = true;
            text4.Text = $"Fecha: {pago.Fecha:dd/MM/yyyy}";

            text5.Visible = true;
            text5.Text = pago.Estado;

            if (pago.Estado == "ATRASADO")
                text2.ForeColor = Color.Red;
            else if (pago.Estado == "PAGADO")
                text2.ForeColor = Color.Green;
            else
                text2.ForeColor = Color.Orange;

            CalcularTotalesDesdeTree();
        }

        private void CalcularTotalesDesdeTree()
        {
            decimal total = 0;
            decimal totalPagado = 0;
            decimal atrasado = 0;

            decimal capitalTotal = 0;     // 🔥 NUEVO
            decimal comisionTotal = 0;    // 🔥 NUEVO

            if (tvCartera.Nodes.Count == 0) return;

            TreeNode nodoCliente = tvCartera.Nodes[0];

            foreach (TreeNode nodoPrestamo in nodoCliente.Nodes)
            {
                // 💰 DATOS DEL PRÉSTAMO
                dynamic prestamo = nodoPrestamo.Tag;

                if (prestamo != null)
                {
                    total += prestamo.Total;

                    // 🔥 NUEVO (FINANCIERO)
                    capitalTotal += prestamo.MontoPrestamo;
                    comisionTotal += prestamo.ComisionAdicional;
                }

                // 💳 PAGOS
                foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
                {
                    dynamic pago = nodoPago.Tag;
                    if (pago == null) continue;

                    decimal monto = pago.Monto;
                    bool pagado = pago.Pagado;
                    DateTime fecha = pago.Fecha;

                    if (pagado)
                        totalPagado += monto;

                    if (!pagado && fecha < DateTime.Today)
                        atrasado += monto;
                }
            }

            decimal pendiente = total - totalPagado;

            // 🔥 =========================
            // 🔥 CÁLCULOS FINANCIEROS
            // 🔥 =========================

            decimal interesTotal = total - capitalTotal - comisionTotal;
            decimal gananciaTotal = interesTotal + comisionTotal;

            decimal porcentajePagado = total == 0 ? 0 : (totalPagado / total);
            decimal gananciaReal = gananciaTotal * porcentajePagado;

            // 🖥️ MOSTRAR PRINCIPAL
            kryptonTextBox1.Text = $"💰 Total: {total:C}";
            kryptonTextBox2.Text = $"💵 Pagado: {totalPagado:C}";
            kryptonTextBox3.Text = $"⚠️ Pendiente: {pendiente:C}";
            kryptonTextBox4.Text = $"🔴 Atrasado: {atrasado:C}";

            decimal porcentaje = total == 0 ? 0 : (totalPagado / total) * 100;
            kryptonTextBox5.Text = $"📊 Progreso: {porcentaje:0.0}%";

            // =========================
            // 📊 CONTEO DE PAGOS
            // =========================

            int totalPagos = 0;
            int pagados = 0;
            int atrasadosCount = 0;
            int restantes = 0;

            foreach (TreeNode nodoPrestamo in nodoCliente.Nodes)
            {
                foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
                {
                    dynamic pago = nodoPago.Tag;
                    if (pago == null) continue;

                    totalPagos++;

                    if (pago.Pagado)
                    {
                        pagados++;
                    }
                    else if (pago.Fecha < DateTime.Today)
                    {
                        atrasadosCount++;
                    }
                    else
                    {
                        restantes++;
                    }
                }
            }

            kryptonTextBox6.Text = $"📅 Total Pagos: {totalPagos}";
            kryptonTextBox7.Text = $"✅ Pagados: {pagados}";
            kryptonTextBox8.Text = $"🔴 Atrasados: {atrasadosCount}";
            kryptonTextBox9.Text = $"⏳ Restantes: {restantes}";

            // =========================
            // 💰 NUEVOS CAMPOS FINANCIEROS
            // =========================

            kryptonTextBox10.Text = $"💰 Capital: {capitalTotal:C}";
            kryptonTextBox11.Text = $"📈 Interés: {interesTotal:C}";
            kryptonTextBox12.Text = $"💼 Comisión: {comisionTotal:C}";
            kryptonTextBox13.Text = $"🧾 Ganancia: {gananciaTotal:C}";
            kryptonTextBox14.Text = $"💸 Ganancia actual: {gananciaReal:C}";

            kryptonTextBox1.Visible = true;
            kryptonTextBox2.Visible = true;
            kryptonTextBox3.Visible = true;
            kryptonTextBox4.Visible = true;
            kryptonTextBox5.Visible = true;
            kryptonTextBox6.Visible = true;
            kryptonTextBox7.Visible = true;
            kryptonTextBox8.Visible = true;
            kryptonTextBox9.Visible = true;
            kryptonTextBox10.Visible = true;
            kryptonTextBox11.Visible = true;
            kryptonTextBox12.Visible = true;
            kryptonTextBox13.Visible = true;
            kryptonTextBox14.Visible = true;

            kryptonTextBox1.ReadOnly = true;
            kryptonTextBox2.ReadOnly = true;
            kryptonTextBox3.ReadOnly = true;
            kryptonTextBox4.ReadOnly = true;
            kryptonTextBox5.ReadOnly = true;
            kryptonTextBox6.ReadOnly = true;
            kryptonTextBox7.ReadOnly = true;
            kryptonTextBox8.ReadOnly = true;
            kryptonTextBox9.ReadOnly = true;
            kryptonTextBox10.ReadOnly = true;
            kryptonTextBox11.ReadOnly = true;
            kryptonTextBox12.ReadOnly = true;
            kryptonTextBox13.ReadOnly = true;
            kryptonTextBox14.ReadOnly = true;

            // 🎨 OPCIONAL: COLOR GANANCIA
            kryptonTextBox14.StateCommon.Content.Color1 =
                gananciaReal > 0 ? Color.Green : Color.Red;

            // 🔄 BARRA
            panelBarra.Paint += panelBarra_Paint;
            ActualizarBarra(total, totalPagado);
        }


        private void ActualizarBarra(decimal total, decimal pagado)
        {
            porcentajeBarra = total == 0 ? 0 : (int)((pagado / total) * 100);

            panelBarra.Invalidate(); // 🔥 redibuja
        }

        private void panelBarra_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;

                int width = panelBarra.Width;
                int height = panelBarra.Height;

                // 🔹 evitar valores inválidos
                int porcentaje = Math.Max(0, Math.Min(100, porcentajeBarra));

                // 🎨 color dinámico
                Color colorBarra;

                if (porcentaje < 30)
                    colorBarra = Color.FromArgb(220, 53, 69); // rojo
                else if (porcentaje < 70)
                    colorBarra = Color.FromArgb(255, 193, 7); // naranja
                else
                    colorBarra = Color.FromArgb(40, 167, 69); // verde

                // 🔹 fondo
                g.Clear(panelBarra.BackColor);

                using (Brush fondo = new SolidBrush(Color.FromArgb(230, 230, 230)))
                {
                    g.FillRectangle(fondo, 0, 0, width, height);
                }

                // 🔹 progreso REAL
                int progresoWidth = (width * porcentaje) / 100;

                using (Brush progreso = new SolidBrush(colorBarra))
                {
                    g.FillRectangle(progreso, 0, 0, progresoWidth, height);
                }

                // 🔹 TEXTO CENTRADO (🔥 PRO)
                string texto = $"{porcentaje}%";

                var size = g.MeasureString(texto, this.Font);

                g.DrawString(texto, this.Font, Brushes.Black,
                    (width - size.Width) / 2,
                    (height - size.Height) / 2);
            }
            catch (Exception ex)
            {
                MessageBox.Show("panelBarra_Paint" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void PagarkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                var pagos = ObtenerPagosSeleccionados();

                if (pagos.Count == 0)
                {
                    MessageBox.Show("Selecciona al menos un pago");
                    return;
                }

                var confirm = MessageBox.Show(
                    $"¿Desea realizar el pago de los {pagos.Count} seleccionados?",
                    "Confirmar",
                    MessageBoxButtons.YesNo
                );

                if (confirm == DialogResult.No) return;

                PagarMultiples(pagos);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PagarkryptonRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void PagarMultiples(List<dynamic> pagos)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                foreach (var pago in pagos)
                {
                    if (pago.Pagado) continue;

                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE PAGOS
                        SET Pagado = 1,
                            FechaPagado = GETDATE()
                        WHERE IdPago = @IdPago
                    ", conn);

                    cmd.Parameters.AddWithValue("@IdPago", pago.IdPago);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Pagos registrados correctamente");

            // 🔄 refrescar
            if (ClientekryptonComboBox.SelectedValue is int idCliente)
            {
                CargarArbolCliente(idCliente);
                CalcularTotalesDesdeTree();
                //tvCartera.ExpandAll();
            }
        }

        private void tvCartera_AfterCheck(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (bloqueandoEvento) return;

                bloqueandoEvento = true;

                try
                {
                    // solo permitir pagos (nodos hoja)
                    if (e.Node.Tag == null || e.Node.Nodes.Count > 0)
                    {
                        e.Node.Checked = false;
                    }
                }
                finally
                {
                    bloqueandoEvento = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("tvCartera_AfterCheck" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private List<dynamic> ObtenerPagosSeleccionados()
        {
            List<dynamic> pagos = new List<dynamic>();

            foreach (TreeNode nodoCliente in tvCartera.Nodes)
            {
                foreach (TreeNode nodoPrestamo in nodoCliente.Nodes)
                {
                    foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
                    {
                        if (nodoPago.Checked && nodoPago.Tag != null)
                        {
                            pagos.Add(nodoPago.Tag);
                        }
                    }
                }
            }

            return pagos;
        }

        private void CalcularTotalesPorPrestamo(TreeNode nodoPrestamo)
        {
            decimal total = 0;
            decimal totalPagado = 0;
            decimal atrasado = 0;

            dynamic prestamo = nodoPrestamo.Tag;

            decimal capital = 0;
            decimal comision = 0;

            if (prestamo != null)
            {
                total = prestamo.Total;
                capital = prestamo.MontoPrestamo;           // 🔥 NUEVO
                comision = prestamo.ComisionAdicional;      // 🔥 NUEVO
            }

            int totalPagos = 0;
            int pagados = 0;
            int atrasadosCount = 0;
            int restantes = 0;

            foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
            {
                dynamic pago = nodoPago.Tag;
                if (pago == null) continue;

                decimal monto = pago.Monto;
                bool esPagado = pago.Pagado;
                DateTime fecha = pago.Fecha;

                totalPagos++;

                if (esPagado)
                {
                    totalPagado += monto;
                    pagados++;
                }
                else if (fecha < DateTime.Today)
                {
                    atrasado += monto;
                    atrasadosCount++;
                }
                else
                {
                    restantes++;
                }
            }

            decimal pendiente = total - totalPagado;
            decimal porcentaje = total == 0 ? 0 : (totalPagado / total) * 100;

            // 🔥 =========================
            // 🔥 CÁLCULO FINANCIERO NUEVO
            // 🔥 =========================

            decimal interes = total - capital - comision;
            decimal gananciaTotal = interes + comision;

            decimal porcentajePagado = total == 0 ? 0 : (totalPagado / total);
            decimal gananciaReal = gananciaTotal * porcentajePagado;

            // 🖥️ MOSTRAR (EXISTENTE)
            kryptonTextBox1.Text = $"💰 Total: {total:C}";
            kryptonTextBox2.Text = $"💵 Pagado: {totalPagado:C}";
            kryptonTextBox3.Text = $"⚠️ Pendiente: {pendiente:C}";
            kryptonTextBox4.Text = $"🔴 Atrasado: {atrasado:C}";
            kryptonTextBox5.Text = $"📊 Progreso: {porcentaje:0.0}%";

            kryptonTextBox6.Text = $"📅 Total Pagos: {totalPagos}";
            kryptonTextBox7.Text = $"✅ Pagados: {pagados}";
            kryptonTextBox8.Text = $"🔴 Atrasados: {atrasadosCount}";
            kryptonTextBox9.Text = $"⏳ Restantes: {restantes}";

            // 🔥 =========================
            // 🔥 NUEVOS CAMPOS (AGREGAR UI)
            // 🔥 =========================

            kryptonTextBox10.Text = $"💰 Capital: {capital:C}";
            kryptonTextBox11.Text = $"📈 Interés: {interes:C}";
            kryptonTextBox12.Text = $"💼 Comisión: {comision:C}";
            kryptonTextBox13.Text = $"🧾 Ganancia: {gananciaTotal:C}";
            kryptonTextBox14.Text = $"💸 Ganancia real: {gananciaReal:C}";

            ActualizarBarra(total, totalPagado);
        }
        private void ExportarExcel()
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Reporte");

                int fila = 1;

                // ENCABEZADOS
                ws.Cell(fila, 1).Value = "Cliente";
                ws.Cell(fila, 2).Value = "Préstamo";
                ws.Cell(fila, 3).Value = "Pago";
                ws.Cell(fila, 4).Value = "Fecha";
                ws.Cell(fila, 5).Value = "Monto";
                ws.Cell(fila, 6).Value = "Estado";

                fila++;

                foreach (TreeNode nodoCliente in tvCartera.Nodes)
                {
                    string cliente = nodoCliente.Text;

                    foreach (TreeNode nodoPrestamo in nodoCliente.Nodes)
                    {
                        string prestamo = nodoPrestamo.Text;

                        foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
                        {
                            dynamic pago = nodoPago.Tag;

                            ws.Cell(fila, 1).Value = cliente;
                            ws.Cell(fila, 2).Value = prestamo;
                            ws.Cell(fila, 3).Value = pago.NumeroPago;
                            ws.Cell(fila, 4).Value = pago.Fecha;
                            ws.Cell(fila, 5).Value = pago.Monto;
                            ws.Cell(fila, 6).Value = pago.Pagado ? "Pagado" : "Pendiente";

                            fila++;
                        }
                    }
                }

                ws.Columns().AdjustToContents();

                wb.SaveAs("ReportePagos.xlsx");
            }

            MessageBox.Show("Excel generado correctamente");
        }

        private void ExportarExcelConResumen()
        {
            using (var wb = new XLWorkbook())
            {
                // =========================
                // 📊 HOJA 1: RESUMEN
                // =========================
                var wsResumen = wb.Worksheets.Add("Resumen");

                decimal total = 0;
                decimal totalPagado = 0;
                decimal atrasado = 0;

                int totalPagos = 0;
                int pagados = 0;
                int atrasadosCount = 0;
                int restantes = 0;

                TreeNode nodoCliente = tvCartera.Nodes[0];

                foreach (TreeNode nodoPrestamo in nodoCliente.Nodes)
                {
                    dynamic prestamo = nodoPrestamo.Tag;
                    if (prestamo != null)
                        total += prestamo.Total;

                    foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
                    {
                        dynamic pago = nodoPago.Tag;
                        if (pago == null) continue;

                        totalPagos++;

                        if (pago.Pagado)
                        {
                            totalPagado += pago.Monto;
                            pagados++;
                        }
                        else if (pago.Fecha < DateTime.Today)
                        {
                            atrasado += pago.Monto;
                            atrasadosCount++;
                        }
                        else
                        {
                            restantes++;
                        }
                    }
                }

                decimal pendiente = total - totalPagado;
                decimal porcentaje = total == 0 ? 0 : (totalPagado / total) * 100;

                // 🔹 TÍTULO
                wsResumen.Cell("A1").Value = "RESUMEN GENERAL";
                wsResumen.Range("A1:B1").Merge().Style.Font.Bold = true;

                // 🔹 DATOS
                wsResumen.Cell(3, 1).Value = "Total";
                wsResumen.Cell(3, 2).Value = total;

                wsResumen.Cell(4, 1).Value = "Pagado";
                wsResumen.Cell(4, 2).Value = totalPagado;

                wsResumen.Cell(5, 1).Value = "Pendiente";
                wsResumen.Cell(5, 2).Value = pendiente;

                wsResumen.Cell(6, 1).Value = "Atrasado";
                wsResumen.Cell(6, 2).Value = atrasado;

                wsResumen.Cell(8, 1).Value = "Total Pagos";
                wsResumen.Cell(8, 2).Value = totalPagos;

                wsResumen.Cell(9, 1).Value = "Pagados";
                wsResumen.Cell(9, 2).Value = pagados;

                wsResumen.Cell(10, 1).Value = "Atrasados";
                wsResumen.Cell(10, 2).Value = atrasadosCount;

                wsResumen.Cell(11, 1).Value = "Restantes";
                wsResumen.Cell(11, 2).Value = restantes;

                wsResumen.Cell(13, 1).Value = "Progreso (%)";
                wsResumen.Cell(13, 2).Value = porcentaje;

                wsResumen.Columns().AdjustToContents();

                // =========================
                // 📋 HOJA 2: DETALLE
                // =========================
                var wsDetalle = wb.Worksheets.Add("Detalle");

                int fila = 1;

                wsDetalle.Cell(fila, 1).Value = "Cliente";
                wsDetalle.Cell(fila, 2).Value = "Préstamo";
                wsDetalle.Cell(fila, 3).Value = "Pago";
                wsDetalle.Cell(fila, 4).Value = "Fecha";
                wsDetalle.Cell(fila, 5).Value = "Monto";
                wsDetalle.Cell(fila, 6).Value = "Estado";

                fila++;

                foreach (TreeNode nodoCliente2 in tvCartera.Nodes)
                {
                    string cliente = nodoCliente2.Text;

                    foreach (TreeNode nodoPrestamo in nodoCliente2.Nodes)
                    {
                        string prestamo = nodoPrestamo.Text;

                        foreach (TreeNode nodoPago in nodoPrestamo.Nodes)
                        {
                            dynamic pago = nodoPago.Tag;

                            wsDetalle.Cell(fila, 1).Value = cliente;
                            wsDetalle.Cell(fila, 2).Value = prestamo;
                            wsDetalle.Cell(fila, 3).Value = pago.NumeroPago;
                            wsDetalle.Cell(fila, 4).Value = pago.Fecha;
                            wsDetalle.Cell(fila, 5).Value = pago.Monto;
                            wsDetalle.Cell(fila, 6).Value = pago.Pagado ? "Pagado" : "Pendiente";

                            fila++;
                        }
                    }
                }

                wsDetalle.Columns().AdjustToContents();

                // =========================
                // 💾 GUARDAR
                // =========================
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                    sfd.Title = "Guardar reporte";
                    sfd.FileName = "ReportePagos.xlsx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Reporte generado correctamente");
                    }
                }
            }
        }

        private void ExcelkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                ExportarExcelConResumen();  
            }
            catch (Exception ex)
            {
                MessageBox.Show("ExcelkryptonRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                MessageBox.Show("SalirkryptonRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void RestablecerRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                var pagos = ObtenerPagosSeleccionados();

                if (pagos.Count == 0)
                {
                    MessageBox.Show("Selecciona al menos un pago");
                    return;
                }

                var confirm = MessageBox.Show(
                    $"¿Desea restablecer los pagos seleccionados?",
                    "Confirmar",
                    MessageBoxButtons.YesNo
                );

                if (confirm == DialogResult.No) return;

                DeshacerPagoMultiples(pagos);
            }
            catch (Exception ex)
            {
                MessageBox.Show("RestablecerRibbonGroupButton_Click" + ex.Message, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void DeshacerPagoMultiples(List<dynamic> pagos)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                foreach (var pago in pagos)
                {
                    if (!pago.Pagado) continue;

                    SqlCommand cmd = new SqlCommand(@"
                    UPDATE PAGOS
                    SET Pagado = 0,
                        FechaPagado = NULL
                    WHERE IdPago = @IdPago", conn);

                    cmd.Parameters.AddWithValue("@IdPago", pago.IdPago);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Pagos revertidos correctamente");

            // 🔄 refrescar
            if (ClientekryptonComboBox.SelectedValue is int idCliente)
            {
                CargarArbolCliente(idCliente);
                CalcularTotalesDesdeTree();
            }
        }
    }
}
