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

namespace AdminPayments.Forms
{
    public partial class PrestamosForms : KryptonForm
    {
        private string cadenaConexion;

        public PrestamosForms()
        {
            InitializeComponent();
            this.Text = "Prestamos";
        }

        private void PrestamosForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;

                if (string.IsNullOrEmpty(cadenaConexion))
                {
                    MessageBox.Show("No se pudo obtener la cadena de conexión. Verifique la configuración.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PrestamosForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void PrestamosForms_Shown(object sender, EventArgs e)
        {
            try
            {
                PrestamoskryptonDataGridView.DataSource = GetPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("PrestamosForms_Shown: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void AgregarRibbonGroupButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.AltaPrestamos frm = new AltaPrestamos();
                frm.ShowDialog();

                PrestamoskryptonDataGridView.DataSource = GetPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AgregarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public DataTable GetPrestamos()
        {
            DataTable dt = new DataTable();
            
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "SELECT * FROM Prestamos";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private void AztualizarRibbonGroupButton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (PrestamoskryptonDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = PrestamoskryptonDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdPrestamo"].Value);

                    DataTable dt = GetPrestamos(id);

                    Forms.AltaPrestamos frm = new Forms.AltaPrestamos();
                    frm.dtPrestamos = dt;
                    frm.ShowDialog();

                    PrestamoskryptonDataGridView.DataSource = GetPrestamos();
                }
                else if (PrestamoskryptonDataGridView.SelectedRows.Count > 1)
                {
                    MessageBox.Show("Seleccione solo un cobrador para actualizar", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Seleccione un cobrador", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                PrestamoskryptonDataGridView.DataSource = GetPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AztualizarRibbonGroupButton2_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public DataTable GetPrestamos(int IdPrestamo)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM PRESTAMOS WHERE IDPRESTAMO = @IdPrestamo";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IDPRESTAMO", IdPrestamo);
                    con.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void EliminarRibbonGroupButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (PrestamoskryptonDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = PrestamoskryptonDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdPrestamo"].Value);
                    DialogResult result = MessageBox.Show("¿Está seguro de eliminar este préstamo?, Se eliminará hasta los pagos", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection con = new SqlConnection(cadenaConexion))
                        {
                            string query = "DELETE FROM PAGOS WHERE IDPRESTAMO = @IdPrestamo " +
                                "DELETE FROM PRESTAMOS WHERE IDPRESTAMO = @IdPrestamo";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@IDPRESTAMO", id);
                                con.Open();
                                cmd.ExecuteNonQuery();
                            }
                        }
                        PrestamoskryptonDataGridView.DataSource = GetPrestamos();
                    }
                }
                else if (PrestamoskryptonDataGridView.SelectedRows.Count > 1)
                {
                    MessageBox.Show("Seleccione solo un préstamo para eliminar", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Seleccione un préstamo", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EliminarRibbonGroupButton3_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
    }
}
