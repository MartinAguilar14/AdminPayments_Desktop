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
    public partial class CobradoresForms : KryptonForm
    {
        private string cadenaConexion;

        public CobradoresForms()
        {
            InitializeComponent();
            this.Text = "Cobradores";
        }

        private void AgregarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.AltaCobradorForms frm = new AltaCobradorForms();
                frm.ShowDialog();

                CobradorDataGridView.DataSource = GetCobrador();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AgregarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void CobradoresForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("CobradoresForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void CobradoresForms_Shown(object sender, EventArgs e)
        {
            try
            {
                CobradorDataGridView.DataSource = GetCobrador();
            }
            catch (Exception ex)
            {
                MessageBox.Show("CobradoresForms_Shown: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        public DataTable GetCobrador()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM COBRADOR ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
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

        private void ActualizarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (CobradorDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = CobradorDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdCobrador"].Value);

                    DataTable dt = GetCobradorId(id);

                    Forms.AltaCobradorForms frm = new Forms.AltaCobradorForms();
                    frm.dtCobrador = dt;
                    frm.ShowDialog();

                    CobradorDataGridView.DataSource = GetCobrador();
                }
                else if (CobradorDataGridView.SelectedRows.Count > 1)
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

        public DataTable GetCobradorId(int IdCobrador)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM COBRADOR WHERE IDCOBRADOR = @IDCOBRADOR";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IDCOBRADOR", IdCobrador);
                    con.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void EliminarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (CobradorDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = CobradorDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdCobrador"].Value);
                    DialogResult result = MessageBox.Show("¿Está seguro de eliminar este cobrador?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        EliminarCobrador(id);

                        CobradorDataGridView.DataSource = GetCobrador();

                        MessageBox.Show("Cobrador Eliminado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (CobradorDataGridView.SelectedRows.Count > 1)
                {
                    MessageBox.Show("Seleccione solo un cobrador para eliminar", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Seleccione un Cobrador", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EliminarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void EliminarCobrador(int IdCobrador)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "DELETE FROM COBRADOR WHERE IDCOBRADOR = @IDCOBRADOR";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IDCOBRADOR", IdCobrador);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
