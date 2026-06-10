using AdminPayments.Classes;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Krypton.Toolkit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments.Forms
{
    public partial class GenerarPagosWebForms : KryptonForm
    {
        private string cadenaConexion;
        private readonly DriveService _service;

        public GenerarPagosWebForms()
        {
            InitializeComponent();
            this.Text = "Generar Pagos Web";
        }

        private void GenerarPagosWebForms_Load(object sender, EventArgs e)
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            CargarCobradores();
        }

        private async void GenerarkryptonButton_Click(object sender, EventArgs e)
        {
            LoandingForms frm = new LoandingForms();
            frm.Show();
            await Task.Delay(100);
            try
            {
                int IdCobrador = Convert.ToInt16(CobradorkryptonComboBox.SelectedValue);
                var datosjson = ObtenerPagos(IdCobrador);

                datosjson.NombreCobrador = CobradorkryptonComboBox.Text;

                await Task.Run(() =>
                {
                    string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                    string carpeta = Path.Combine(escritorio, $"PagosGenerados/{datosjson.NombreCobrador}");

                    if (!Directory.Exists(carpeta))
                    {
                        Directory.CreateDirectory(carpeta);
                    }

                    string json = JsonConvert.SerializeObject(datosjson, Formatting.Indented);

                    string lote = Guid.NewGuid().ToString().Substring(0, 8);
                    string nombreArchivo = $"Cartera_{IdCobrador}_{lote}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                    string FullPath = Path.Combine(carpeta, nombreArchivo);

                    File.WriteAllText(FullPath, json);

                    GoogleDriveService drive = new GoogleDriveService();

                    string rootFolderId = "1IchpQ13mZ6kQ2PSldBcEyiNqMw6M0ZGa";

                    string NombreCarpetaCobrador = $"Cartera_{IdCobrador}_{datosjson.NombreCobrador}";

                    string cobradorFolderId = drive.ObtenerOCrearCarpeta(NombreCarpetaCobrador, rootFolderId);

                    string pendientesFolderId = drive.ObtenerOCrearCarpeta("Pendientes", cobradorFolderId);
                    string importadasMovilFolderId = drive.ObtenerOCrearCarpeta("ImportadasMovil", cobradorFolderId);
                    string exportadasMovilFolderId = drive.ObtenerOCrearCarpeta("ExportadasMovil", cobradorFolderId);
                    string corteDeCajaFolderId = drive.ObtenerOCrearCarpeta("CorteDeCaja", cobradorFolderId);


                    string fileId = drive.SubirArchivo(FullPath, pendientesFolderId);
                });

                MessageBox.Show($"Archivo generado y subido correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("InsertPrestamo: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                frm.Close();
            }
        }

        public PagosPorCobrador ObtenerPagos(int IdCobrador)
        {
            PagosPorCobrador pagosPorCobrador = new PagosPorCobrador
            {
                IdCobrador = IdCobrador,
                FechaExportacion = DateTime.Now,
                Clientes = new List<Clientes>()
            };

            try
            {
                DateTime fechaInicio = FHAinikryptonDateTimePicker.Value.Date;
                DateTime fechaFin = FHAfinkryptonDateTimePicker.Value.Date;
                DataTable dtPagos = new DataTable();

                DataTable dt = new DataTable();

                string sql = "SELECT C.IdCobrador [CobradorIdCobrador], C.Nombres [CobradorNombres],C.Apellidos [CobradorApellidos], C.Usuario [Usuario], C.Contraseña [Contraseña], " +
                        "C.Direccion [CobradorDireccion], C.NumeroTelefono [CobradorNumeroTelefono], C.Correo [CobradorCorreo], C.Observaciones [CobradorObservaciones], " +
                        "P.*, PR.*, " +
                        "CL.IdCliente [IdCliente], CL.Nombres [ClienteNombres], CL.Apellidos [ClienteApellidos], CL.Direccion [ClienteDireccion], " +
                        "CL.Telefono [ClienteTelefono], CL.Correo [ClienteCorreo], CL.Referencia [ClienteReferencia], CL.Observaciones [ClienteObservaciones], CL.Activo [ClienteActivo] " +
                        "FROM Cobrador C " +
                       "INNER JOIN PAGOS P ON C.IDCOBRADOR = P.IDCOBRADOR " +
                       "INNER JOIN PRESTAMOS PR ON PR.IDPRESTAMO = P.IDPRESTAMO " +
                       "INNER JOIN CLIENTE CL ON PR.IDCLIENTE = CL.IDCLIENTE " +
                       "WHERE P.IDCOBRADOR = @IDCOBRADOR AND P.PAGADO = 0 AND P.FECHAPAGADO IS NULL ";
                //"AND CAST(P.FECHADELPAGO AS DATE) >= @fechaInicio AND CAST(P.FECHADELPAGO AS DATE) <= @fechaFin";

                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@IDCOBRADOR", IdCobrador);
                        cmd.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = fechaInicio;
                        cmd.Parameters.Add("@fechaFin", SqlDbType.Date).Value = fechaFin;

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                pagosPorCobrador.Usuario = dr["Usuario"].ToString();
                                pagosPorCobrador.Contraseña = dr["Contraseña"].ToString();

                                int clienteId = Convert.ToInt32(dr["IdCliente"]);

                                var cliente = pagosPorCobrador.Clientes.FirstOrDefault(c => c.IdCliente == clienteId);

                                if (cliente == null)
                                {
                                    cliente = new Clientes
                                    {
                                        IdCliente = clienteId,
                                        NombreCliente = dr["ClienteNombres"].ToString(),
                                        ApellidoCliente = dr["ClienteApellidos"].ToString(),
                                        Direccion = dr["ClienteDireccion"].ToString(),
                                        Telefono = dr["ClienteTelefono"].ToString(),
                                        Correo = dr["ClienteCorreo"].ToString(),
                                        Referencia = dr["ClienteReferencia"].ToString(),
                                        Observaciones = dr["ClienteObservaciones"].ToString(),
                                        Activo = Convert.ToBoolean(dr["ClienteActivo"]),
                                        Prestamos = new List<Prestamos>()
                                    };

                                    pagosPorCobrador.Clientes.Add(cliente);
                                }

                                var prestamo = cliente.Prestamos.FirstOrDefault(p => p.IdPrestamo == Convert.ToInt32(dr["IdPrestamo"]));

                                if (prestamo == null)
                                {
                                    prestamo = new Prestamos
                                    {
                                        IdPrestamo = Convert.ToInt32(dr["IdPrestamo"]),
                                        IdCliente = clienteId,
                                        MontoPrestamo = Convert.ToDecimal(dr["MontoPrestamo"]),
                                        TasaInteres = Convert.ToInt32(dr["TasaInteres"]),
                                        NumeroTotalPagos = Convert.ToInt32(dr["NumeroTotalPagos"]),
                                        ComicionAdicional = Convert.ToBoolean(dr["ComicionAdicional"]),
                                        Periodicidad = dr["Periodicidad"].ToString(),
                                        FechaInicio = Convert.ToDateTime(dr["FechaInicio"]),
                                        TotalAPagar = Convert.ToDecimal(dr["TotalAPagar"]),
                                        Pagos = new List<Pagos>()
                                    };

                                    cliente.Prestamos.Add(prestamo);
                                }

                                prestamo.Pagos.Add(new Pagos
                                {
                                    IdPago = Convert.ToInt32(dr["IdPago"]),
                                    IdPrestamo = Convert.ToInt32(dr["IdPrestamo"]),
                                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                    NumeroPago = Convert.ToDecimal(dr["NumeroPago"]),
                                    FechaPagado = dr["FechaPagado"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaPagado"]),
                                    total = Convert.ToDecimal(dr["Total"]),
                                    FechaDelPago = Convert.ToDateTime(dr["FechaDelPago"]),
                                    EsAtrasado = Convert.ToBoolean(dr["EsAtrasado"]),
                                    IdCobrador = Convert.ToInt32(dr["IdCobrador"]),
                                    Pagado = Convert.ToBoolean(dr["Pagado"])
                                });

                                //cliente.Prestamos.Add(new Prestamos
                                //{
                                //    IdPrestamo = Convert.ToInt32(dr["IdPrestamo"]),
                                //    IdCliente = clienteId,
                                //    MontoPrestamo = Convert.ToDecimal(dr["MontoPrestamo"]),
                                //    TasaInteres = Convert.ToInt32(dr["TasaInteres"]),
                                //    NumeroTotalPagos = Convert.ToInt32(dr["NumeroTotalPagos"]),
                                //    ComicionAdicional = Convert.ToBoolean(dr["ComicionAdicional"]),
                                //    Periodicidad = dr["Periodicidad"].ToString(),
                                //    FechaInicio = Convert.ToDateTime(dr["FechaInicio"]),
                                //    TotalAPagar = Convert.ToDecimal(dr["TotalAPagar"]),
                                //    Pagos = new List<Pagos>
                                //    {
                                //        new Pagos
                                //        {
                                //            IdPago = Convert.ToInt32(dr["IdPago"]),
                                //            IdPrestamo = Convert.ToInt32(dr["IdPrestamo"]),
                                //            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                //            NumeroPago = Convert.ToDecimal(dr["NumeroPago"]),
                                //            FechaPagado = dr["FechaPagado"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaPagado"]),
                                //            total = Convert.ToDecimal(dr["Total"]),
                                //            FechaDelPago = Convert.ToDateTime(dr["FechaDelPago"]),
                                //            EsAtrasado = Convert.ToBoolean(dr["EsAtrasado"]),
                                //            IdCobrador = Convert.ToInt32(dr["IdCobrador"]),
                                //            Pagado = Convert.ToBoolean(dr["Pagado"])
                                //        }
                                //    }
                                //});
                            }
                        }
                    }
                }

                return pagosPorCobrador;
            }
            catch (Exception)
            {
                throw;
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

    }
}
