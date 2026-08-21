using System;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace ProyectoFinalAutobuses
{
    public partial class Form1 : Form
    {
        private CN_Usuarios objetoCN = new CN_Usuarios();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = objetoCN.IniciarSesion(txtUsuario.Text.Trim(), txtClave.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                string rol = dt.Rows[0]["Rol"].ToString();

                // 1. Ocultar la pantalla de Login
                this.Hide();

                // 2. Abrir el Menú Principal
                FrmMenuPrincipal menu = new FrmMenuPrincipal(rol);
                menu.ShowDialog();

                // 3. Cerrar el Login cuando salgas del menú
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o clave incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}