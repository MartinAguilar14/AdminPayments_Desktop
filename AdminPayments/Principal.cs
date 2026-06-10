using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminPayments
{
    public partial class Principal : KryptonForm
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            
        }

        private void Principal_Shown(object sender, EventArgs e)
        {
            AdminPayments.Forms.Login frm = new Forms.Login();
            frm.ShowDialog();
        }

        private void GenerarPagoGroupButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.GenerarPagosForms frm = new Forms.GenerarPagosForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void ClientesGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                AdminPayments.Forms.ClientesForms frm = new Forms.ClientesForms();

                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void PrestamosGroupButton6_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.PrestamosForms frm = new Forms.PrestamosForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void PagosRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.PagosForms frm = new Forms.PagosForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void kryptonRibbonGroupButton8_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.CobradoresForms frm = new Forms.CobradoresForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void kryptonRibbonGroupButton9_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.UsuariosForms frm = new Forms.UsuariosForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void kryptonRibbonGroupButton2_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.CorteDeCajaForms frm = new Forms.CorteDeCajaForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void CorteCajaRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.Reportes.ReporteDeCortesForms frm = new Forms.Reportes.ReporteDeCortesForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void kryptonRibbonGroupButton3_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.Reportes.ReporteClientesPrestamosForms frm = new Forms.Reportes.ReporteClientesPrestamosForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void PagoskryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.Reportes.ReportePagosRangoFechaForms frm = new Forms.Reportes.ReportePagosRangoFechaForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void kryptonRibbonGroupButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.GenerarPagosWebForms frm = new Forms.GenerarPagosWebForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void kryptonRibbonGroupButton4_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.CorteDeCajaWebForms frm = new Forms.CorteDeCajaWebForms();
                frm.ShowDialog();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
