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
    public partial class PagosForms : KryptonForm
    {
        public string cadenaConexion;
        public PagosForms()
        {
            InitializeComponent();
            this.Text = "Pagos";
        }

        private void PagosForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("PagosForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void PagosForms_Shown(object sender, EventArgs e)
        {
            try
            {
                PagoskryptonDataGridView.DataSource = GetPagos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("PagosForms_Shown: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void AgregarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.AltaPagosForms frm = new AltaPagosForms();
                frm.Show();
                PagoskryptonDataGridView.DataSource = GetPagos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AgregarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void ActualizarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (PagoskryptonDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = PagoskryptonDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdPago"].Value);

                    Forms.AltaPagosForms frm = new AltaPagosForms();
                    frm.dtpagos = GetPagos(id);
                    frm.ShowDialog();

                    PagoskryptonDataGridView.DataSource = GetPagos();
                }
                else if (PagoskryptonDataGridView.SelectedRows.Count > 1)
                {
                    MessageBox.Show("Seleccione solo un cobrador para actualizar", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Seleccione un cobrador", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("ActualizarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void EliminarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (PagoskryptonDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = PagoskryptonDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdPago"].Value);
                    DialogResult result = MessageBox.Show("¿Está seguro de eliminar este Pago?, Esto afecta al Prestamo", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        EliminarPago(id);
                        PagoskryptonDataGridView.DataSource = GetPagos();
                    }
                }
                else if (PagoskryptonDataGridView.SelectedRows.Count > 1)
                {
                    MessageBox.Show("Seleccione solo un pago para eliminar", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Seleccione un pago", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EliminarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void SalirRibbonGroupButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("SalirRibbonGroupButton1_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public DataTable GetPagos()
        {
            DataTable dt = new DataTable();

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM PAGOS";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                {
                    con.Open();
                    using (System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable GetPagos(int id)
        {
            DataTable dt = new DataTable();

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM PAGOS WHERE IDPAGO = @ID";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@ID", id);
                    using (System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public void EliminarPago(int idPago)
        {
            try
            {
                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(cadenaConexion))
                {
                    string query = "DELETE FROM PAGOS WHERE IDPAGO = @IDPAGO";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IDPAGO", idPago);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EliminarPago: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

    }
}
