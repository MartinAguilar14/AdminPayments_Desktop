using System;
using System.Collections.Generic;

namespace AdminPayments.Classes
{
    public class PagosPorCobrador
    {
        public int IdCobrador { get; set; }
        public string NombreCobrador { get; set; }
        public decimal TotalPagos { get; set; }
        public int CantidadPagos { get; set; }
        public DateTime FechaExportacion { get; set; }

        public string Usuario { get; set; }
        public string Contraseña { get; set; }


        public List<Clientes> Clientes { get; set; }
    }

    public class Clientes
    {
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public string ApellidoCliente { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Referencia { get; set; }
        public string Observaciones { get; set; }
        public bool Activo { get; set; }

        public List<Prestamos> Prestamos { get; set; }
    }

    public class Prestamos
    {
        public int IdPrestamo { get; set; }
        public int IdCliente { get; set; }
        public decimal MontoPrestamo { get; set; }
        public int TasaInteres { get; set; }
        public int NumeroTotalPagos { get; set; }
        public bool ComicionAdicional { get; set; }
        public string Periodicidad { get; set; }
        public DateTime FechaInicio { get; set; }
        public decimal TotalAPagar { get; set; }
        public List<Pagos> Pagos { get; set; }
    }

    public class Pagos
    {
        public int IdPago { get; set; }
        public int IdPrestamo { get; set; }
        public int IdCliente { get; set; }
        public decimal NumeroPago { get; set; }
        public DateTime? FechaPagado { get; set; }
        public decimal total { get; set; }
        public DateTime FechaDelPago { get; set; }
        public bool EsAtrasado { get; set; }
        public int IdCobrador { get; set; }
        public bool Pagado { get; set; }
    }
}


