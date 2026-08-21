using System;
using System.Windows.Forms;
using CapaNegocio;

namespace ProyectoFinalAutobuses
{
    public partial class FrmChoferes : Form
    {
        private CN_Choferes objetoCN = new CN_Choferes();
        private string idChofer = string.Empty;
        private bool Editar = false;

        public FrmChoferes()
        {
            InitializeComponent();
        }

        private void FrmChoferes_Load(object sender, EventArgs e)
        {
            MostrarChoferes();
            EstilarTabla();
        }

        private void MostrarChoferes()
        {
            CN_Choferes objeto = new CN_Choferes();
            dataGridView1.DataSource = objeto.MostrarChoferes();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtFechaNac.Clear();
            txtCedula.Clear();
            idChofer = string.Empty;
            Editar = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Editar)
                {
                    objetoCN.InsertarChofer(txtNombre.Text, txtApellido.Text, txtFechaNac.Text, txtCedula.Text);
                    MessageBox.Show("Chofer guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    objetoCN.EditarChofer(idChofer, txtNombre.Text, txtApellido.Text, txtFechaNac.Text, txtCedula.Text);
                    MessageBox.Show("Chofer editado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MostrarChoferes();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                Editar = true;
                txtNombre.Text = dataGridView1.CurrentRow?.Cells["Nombre"].Value?.ToString() ?? "";
                txtApellido.Text = dataGridView1.CurrentRow?.Cells["Apellido"].Value?.ToString() ?? "";
                txtCedula.Text = dataGridView1.CurrentRow?.Cells["Cedula"].Value?.ToString() ?? "";
                txtFechaNac.Text = dataGridView1.CurrentRow?.Cells["FechaNacimiento"].Value?.ToString() ?? "";
                idChofer = dataGridView1.CurrentRow?.Cells["IdChofer"].Value?.ToString() ?? "";
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                idChofer = dataGridView1.CurrentRow?.Cells["IdChofer"].Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(idChofer))
                {
                    objetoCN.EliminarChofer(idChofer);
                    MessageBox.Show("Chofer eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarChoferes();
                    LimpiarFormulario();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EstilarTabla()
        {
            dataGridView1.BackgroundColor = System.Drawing.Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            dataGridView1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            dataGridView1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        }
    }
}