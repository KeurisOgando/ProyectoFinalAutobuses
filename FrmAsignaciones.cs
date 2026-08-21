#pragma warning disable CS8618, CS8600, CS8602, CS8604, CS0618

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace ProyectoFinalAutobuses
{
    public partial class FrmAsignaciones : Form
    {
        private CN_Asignaciones objetoCN = new CN_Asignaciones();
        private string idAsignacionStr = string.Empty;

        // Declaración manual de los controles
        private TextBox txtIdChofer;
        private TextBox txtIdAutobus;
        private TextBox txtIdRuta;
        private Button btnCrear;
        private Button btnLiberar;
        private Button btnEliminar;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;

        public FrmAsignaciones()
        {
            // Inicializa los controles por código directamente
            ConstruirInterfazManual();
        }

        private void ConstruirInterfazManual()
        {
            this.txtIdChofer = new TextBox();
            this.txtIdAutobus = new TextBox();
            this.txtIdRuta = new TextBox();
            this.btnCrear = new Button();
            this.btnLiberar = new Button();
            this.btnEliminar = new Button();
            this.dataGridView1 = new DataGridView();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new Point(30, 30);
            this.label1.Text = "ID Chofer:";

            this.txtIdChofer.Location = new Point(120, 27);
            this.txtIdChofer.Size = new Size(130, 25);

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new Point(30, 80);
            this.label2.Text = "ID Autobús:";

            this.txtIdAutobus.Location = new Point(120, 77);
            this.txtIdAutobus.Size = new Size(130, 25);

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new Point(30, 130);
            this.label3.Text = "ID Ruta:";

            this.txtIdRuta.Location = new Point(120, 127);
            this.txtIdRuta.Size = new Size(130, 25);

            // btnCrear
            this.btnCrear.Location = new Point(30, 180);
            this.btnCrear.Size = new Size(220, 35);
            this.btnCrear.Text = "Crear Asignación";

            // Estilo
            this.btnCrear.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnCrear.ForeColor = System.Drawing.SystemColors.Control; 
            this.btnCrear.FlatStyle = FlatStyle.Standard;
            this.btnCrear.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
           

            this.btnCrear.Click += new EventHandler(this.btnCrear_Click);

            // dataGridView1
            this.dataGridView1.Location = new Point(270, 27);
            this.dataGridView1.Size = new Size(490, 220);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // btnLiberar
            this.btnLiberar.Location = new Point(267, 262);
            this.btnLiberar.Size = new Size(135, 35);
            this.btnLiberar.Text = "Liberar";
            this.btnLiberar.Click += new EventHandler(this.btnLiberar_Click);

            // btnEliminar
            this.btnEliminar.Location = new Point(625, 260);
            this.btnEliminar.Size = new Size(135, 35);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);

            // FrmAsignaciones
            this.ClientSize = new Size(790, 320);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLiberar);
            this.Controls.Add(this.btnCrear);
            this.Controls.Add(this.txtIdRuta);
            this.Controls.Add(this.txtIdAutobus);
            this.Controls.Add(this.txtIdChofer);
            this.Name = "FrmAsignaciones";
            this.Text = "Gestión de Asignaciones";
            this.Load += new EventHandler(this.FrmAsignaciones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void FrmAsignaciones_Load(object sender, EventArgs e)
        {
            MostrarAsignaciones();
        }

        private void MostrarAsignaciones()
        {
            try
            {
                dataGridView1.DataSource = objetoCN.MostrarAsignaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las asignaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtIdChofer.Clear();
            txtIdAutobus.Clear();
            txtIdRuta.Clear();
            idAsignacionStr = string.Empty;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtIdChofer.Text, out int idChofer) &&
                    int.TryParse(txtIdAutobus.Text, out int idAutobus) &&
                    int.TryParse(txtIdRuta.Text, out int idRuta))
                {
                    objetoCN.InsertarAsignacion(idChofer, idAutobus, idRuta);
                    MessageBox.Show("Asignación creada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarAsignaciones();
                    LimpiarFormulario();
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese IDs válidos (números enteros)", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLiberar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                idAsignacionStr = dataGridView1.CurrentRow?.Cells[0].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(idAsignacionStr) && int.TryParse(idAsignacionStr, out int idAsignacionInt))
                {
                    objetoCN.EliminarAsignacion(idAsignacionInt);
                    MessageBox.Show("Asignación liberada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarAsignaciones();
                    LimpiarFormulario();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila de la tabla", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            btnLiberar_Click(sender, e);
        }
    }
}