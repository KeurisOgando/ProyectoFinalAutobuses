

using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace ProyectoFinalAutobuses
{
    public partial class FrmAutobuses : Form
    {
        private CN_Autobuses objetoCN = new CN_Autobuses();
        private string idAutobus = string.Empty;
        private bool Editar = false;

        public FrmAutobuses()
        {
            InitializeComponent();
        }

        private void FrmAutobuses_Load(object sender, EventArgs e)
        {
            MostrarAutobuses();
            EstilarTabla();
        }

        private void MostrarAutobuses()
        {
            CN_Autobuses objeto = new CN_Autobuses();
            dataGridView1.DataSource = objeto.MostrarAutobuses();
        }

        private void LimpiarFormulario()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();
            txtColor.Clear();
            txtAño.Clear();
            idAutobus = string.Empty;
            Editar = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Editar)
                {
                    objetoCN.InsertarAutobus(txtMarca.Text, txtModelo.Text, txtPlaca.Text, txtColor.Text, txtAño.Text);
                    MessageBox.Show("Autobús guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    objetoCN.EditarAutobus(idAutobus, txtMarca.Text, txtModelo.Text, txtPlaca.Text, txtColor.Text, txtAño.Text);
                    MessageBox.Show("Autobús editado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MostrarAutobuses();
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
                txtMarca.Text = dataGridView1.CurrentRow?.Cells["Marca"].Value?.ToString() ?? "";
                txtModelo.Text = dataGridView1.CurrentRow?.Cells["Modelo"].Value?.ToString() ?? "";
                txtPlaca.Text = dataGridView1.CurrentRow?.Cells["Placa"].Value?.ToString() ?? "";
                txtColor.Text = dataGridView1.CurrentRow?.Cells["Color"].Value?.ToString() ?? "";
                txtAño.Text = dataGridView1.CurrentRow?.Cells["Anio"].Value?.ToString() ?? "";
                idAutobus = dataGridView1.CurrentRow?.Cells["IdAutobus"].Value?.ToString() ?? "";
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
                idAutobus = dataGridView1.CurrentRow?.Cells["IdAutobus"].Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(idAutobus))
                {
                    objetoCN.EliminarAutobus(idAutobus);
                    MessageBox.Show("Autobús eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarAutobuses();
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
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 65, 85);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }
    }
}