

using System;
using System.Windows.Forms;

namespace ProyectoFinalAutobuses
{
    public partial class FrmMenuPrincipal : Form
    {
        private string rolUsuario;

        public FrmMenuPrincipal(string rol = "")
        {
            InitializeComponent();
            rolUsuario = rol ?? "";
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            AplicarPermisos();
        }

        private void AplicarPermisos()
        {
            // Si el usuario es un usuario genérico, se ocultan las opciones de registro
            if (rolUsuario.Equals("Usuario", StringComparison.OrdinalIgnoreCase) ||
                rolUsuario.Equals("Usuario generico", StringComparison.OrdinalIgnoreCase))
            {
                choferesToolStripMenuItem.Visible = false;
                autobusesToolStripMenuItem.Visible = false;
                rutasToolStripMenuItem.Visible = false;
            }
        }

        private void choferesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmChoferes frm = new FrmChoferes();
            frm.ShowDialog();
        }

        private void autobusesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAutobuses frm = new FrmAutobuses();
            frm.ShowDialog();
        }

        private void rutasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRutas frm = new FrmRutas();
            frm.ShowDialog();
        }

        private void asignacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAsignaciones frm = new FrmAsignaciones();
            frm.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            DialogResult resultado = MessageBox.Show("¿Está seguro que desea cerrar sesión?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                
                Form1 login = new Form1();
                login.Show();

                this.Close();
            }
        }
    }
}