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
    public partial class UsuariosForms : KryptonForm
    {
        private string cadenaConexion;

        public UsuariosForms()
        {
            InitializeComponent();
            this.Text = "Usuarios";
        }
        private void UsuariosForms_Load(object sender, EventArgs e)
        {
            try
            {
                cadenaConexion = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("UsuariosForms_Load: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private async void UsuariosForms_Shown(object sender, EventArgs e)
        {
            try
            {
                BloquearCampos(false);

                LoandingForms frm = new LoandingForms();
                frm.Show();
                frm.Refresh();

                // Cambiar la llamada a GetUsuarios para que sea asíncrona
                DataTable dt = await Task.Run(() => GetUsuarios());

                UsuarioskryptonDataGridView.DataSource = dt;

                frm.Close();

                BloquearCampos(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("UsuariosForms_Shown: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void AgregarRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                Forms.AltaUsuariosForms frm = new Forms.AltaUsuariosForms();
                frm.ShowDialog();

                UsuarioskryptonDataGridView.DataSource = GetUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("AgregarRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void ActualizarrkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (UsuarioskryptonDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = UsuarioskryptonDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdUsuario"].Value);

                    DataTable dt = GetUsuarios(id);

                    Forms.AltaUsuariosForms frm = new Forms.AltaUsuariosForms();
                    frm.dtUsuarios = dt;
                    frm.ShowDialog();

                    UsuarioskryptonDataGridView.DataSource = GetUsuarios();
                }
                else if (UsuarioskryptonDataGridView.SelectedRows.Count > 1)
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
                MessageBox.Show("ActualizarrkryptonRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void EliminarkryptonRibbonGroupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (UsuarioskryptonDataGridView.SelectedRows.Count == 1)
                {
                    DataGridViewRow row = UsuarioskryptonDataGridView.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["IdUsuario"].Value);
                    DialogResult result = MessageBox.Show("¿Está seguro de eliminar este cobrador?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        EliminarCobrador(id);

                        UsuarioskryptonDataGridView.DataSource = GetUsuarios();

                        MessageBox.Show("Cobrador Eliminado Correctamente", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (UsuarioskryptonDataGridView.SelectedRows.Count > 1)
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
                MessageBox.Show("EliminarkryptonRibbonGroupButton_Click: " + ex.Message, "Información", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        public DataTable GetUsuarios()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM Usuarios ";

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

        public DataTable GetUsuarios(int idusuario)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT * FROM Usuarios where idusuario = @idusuario";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public void EliminarCobrador(int IdUsuario)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                string sql = "DELETE FROM USUARIOS WHERE IDUSUARIO = @IdUsuario";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void BloquearCampos(bool activo)
        {
            AgregarRibbonGroupButton.Enabled = activo;
        }

        private void UsuariosForms_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }
}
