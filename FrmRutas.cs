#pragma warning disable CS0618, CS8618, CS8600, CS8602, CS8604

using System;
using System.Windows.Forms;
using CapaNegocio;

namespace ProyectoFinalAutobuses
{
    public partial class FrmRutas : Form
    {
        private CN_Rutas objetoCN = new CN_Rutas();
        private string idRuta = string.Empty;
        private bool Editar = false;

        private TextBox txtOrigen = null!;
        private TextBox txtDestino = null!;
        private Button btnGuardar = null!;
        private Button btnEditar = null!;
        private Button btnEliminar = null!;
        private DataGridView dataGridView1 = null!;
        private Label label1 = null!;
        private Label label2 = null!;

        public FrmRutas()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtOrigen = new TextBox();
            txtDestino = new TextBox();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtOrigen
            // 
            txtOrigen.Location = new Point(118, 65);
            txtOrigen.Name = "txtOrigen";
            txtOrigen.Size = new Size(125, 27);
            txtOrigen.TabIndex = 7;
            // 
            // txtDestino
            // 
            txtDestino.Location = new Point(118, 134);
            txtDestino.Name = "txtDestino";
            txtDestino.Size = new Size(125, 27);
            txtDestino.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.HotTrack;
            btnGuardar.ForeColor = SystemColors.Control;
            btnGuardar.Location = new Point(40, 210);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(234, 45);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(305, 300);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 37);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(622, 300);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(98, 37);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Location = new Point(305, 68);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(415, 206);
            dataGridView1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 68);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 1;
            label1.Text = "Origen";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 141);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 0;
            label2.Text = "Estado";
            label2.Click += label2_Click;
            // 
            // FrmRutas
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDestino);
            Controls.Add(txtOrigen);
            Name = "FrmRutas";
            Text = "FrmRutas - Gestión de Rutas";
            Load += FrmRutas_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void FrmRutas_Load(object? sender, EventArgs e)
        {
            MostrarRutas();
        }

        private void MostrarRutas()
        {
            dataGridView1.DataSource = objetoCN.MostrarRutas();
        }

        private void LimpiarFormulario()
        {
            txtOrigen.Clear();
            txtDestino.Clear();
            idRuta = string.Empty;
            Editar = false;
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!Editar)
                {
                    objetoCN.InsertarRuta(txtOrigen.Text, txtDestino.Text);
                    MessageBox.Show("Ruta guardada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    objetoCN.EditarRuta(idRuta, txtOrigen.Text, txtDestino.Text);
                    MessageBox.Show("Ruta editada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MostrarRutas();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                Editar = true;
                txtOrigen.Text = dataGridView1.CurrentRow?.Cells["Nombre"].Value?.ToString() ?? "";
                txtDestino.Text = dataGridView1.CurrentRow?.Cells["Estado"].Value?.ToString() ?? "";
                idRuta = dataGridView1.CurrentRow?.Cells["IdRuta"].Value?.ToString() ?? "";
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                idRuta = dataGridView1.CurrentRow?.Cells["IdRuta"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(idRuta))
                {
                    objetoCN.EliminarRuta(idRuta);
                    MessageBox.Show("Ruta eliminada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarRutas();
                    LimpiarFormulario();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}