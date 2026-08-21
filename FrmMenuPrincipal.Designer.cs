namespace ProyectoFinalAutobuses
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            choferesToolStripMenuItem = new ToolStripMenuItem();
            autobusesToolStripMenuItem = new ToolStripMenuItem();
            rutasToolStripMenuItem = new ToolStripMenuItem();
            asignacionesToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { choferesToolStripMenuItem, autobusesToolStripMenuItem, rutasToolStripMenuItem, asignacionesToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // choferesToolStripMenuItem
            // 
            choferesToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            choferesToolStripMenuItem.Name = "choferesToolStripMenuItem";
            choferesToolStripMenuItem.Size = new Size(102, 32);
            choferesToolStripMenuItem.Text = "Choferes";
            choferesToolStripMenuItem.Click += choferesToolStripMenuItem_Click;
            // 
            // autobusesToolStripMenuItem
            // 
            autobusesToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            autobusesToolStripMenuItem.Name = "autobusesToolStripMenuItem";
            autobusesToolStripMenuItem.Size = new Size(118, 32);
            autobusesToolStripMenuItem.Text = "Autobuses";
            autobusesToolStripMenuItem.Click += autobusesToolStripMenuItem_Click;
            // 
            // rutasToolStripMenuItem
            // 
            rutasToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            rutasToolStripMenuItem.Name = "rutasToolStripMenuItem";
            rutasToolStripMenuItem.Size = new Size(74, 32);
            rutasToolStripMenuItem.Text = "Rutas";
            rutasToolStripMenuItem.Click += rutasToolStripMenuItem_Click;
            // 
            // asignacionesToolStripMenuItem
            // 
            asignacionesToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            asignacionesToolStripMenuItem.Name = "asignacionesToolStripMenuItem";
            asignacionesToolStripMenuItem.Size = new Size(140, 32);
            asignacionesToolStripMenuItem.Text = "Asignaciones";
            asignacionesToolStripMenuItem.Click += asignacionesToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Font = new Font("Segoe UI", 12F);
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(64, 32);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMenuPrincipal";
            Text = "Menú Principal";
            Load += FrmMenuPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem choferesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autobusesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rutasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem asignacionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
    }
}