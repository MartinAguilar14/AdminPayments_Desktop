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
    public partial class ClientesForms : KryptonForm
    {
        private string cadenaConexion;

        public ClientesForms()
        {
            InitializeComponent();
            this.Text = "Clientes";
        }

        private void ClientesForms_Shown(object sender, EventArgs e)
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            ClientesDataGridView.DataSource = GetClient();
        }
        private void AgregarGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                AdminPayments.Forms.AltaClientesForms frm = new Forms.AltaClientesForms();
                frm.ShowDialog();

                ClientesDataGridView.DataSource = GetClient();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AgregarGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public DataTable GetClient()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM CLIENTE ";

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

        private void ActualizarGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ClientesDataGridView.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = ClientesDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdCliente"].Value);

                    DataTable dt = GetClientID(id);

                    Forms.AltaClientesForms frm = new Forms.AltaClientesForms();
                    frm.dtCliente = dt;
                    frm.ShowDialog();

                    ClientesDataGridView.DataSource = GetClient();
                }
                else
                {
                    MessageBox.Show("Seleccione un cliente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ActualizarGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public DataTable GetClientID(int Id)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM CLIENTE WHERE IDCLIENTE = @IDCLIENTE";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@IDCLIENTE", Id);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void EliminarGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (ClientesDataGridView.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = ClientesDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdCliente"].Value);

                    DialogResult result = MessageBox.Show("¿Está seguro de eliminar este cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        EliminarCliente(id);

                        ClientesDataGridView.DataSource = GetClient();

                        MessageBox.Show("Cliente Eliminado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un cliente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("EliminarGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void EliminarCliente(int Id)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "DELETE FROM CLIENTE WHERE IDCLIENTE = @IDCLIENTE";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IDCLIENTE", Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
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
