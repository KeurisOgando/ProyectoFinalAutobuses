namespace ProyectoFinalAutobuses
{
    partial class FrmAutobuses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            txtPlaca = new TextBox();
            txtColor = new TextBox();
            txtAño = new TextBox();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(400, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(600, 300);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 30);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 1;
            label1.Text = "Marca:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 80);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 3;
            label2.Text = "Modelo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 130);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 5;
            label3.Text = "Placa:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 180);
            label4.Name = "label4";
            label4.Size = new Size(48, 20);
            label4.TabIndex = 7;
            label4.Text = "Color:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 230);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 9;
            label5.Text = "Año:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(120, 27);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(240, 27);
            txtMarca.TabIndex = 2;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(120, 77);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(240, 27);
            txtModelo.TabIndex = 4;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(120, 127);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(240, 27);
            txtPlaca.TabIndex = 6;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(120, 177);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(240, 27);
            txtColor.TabIndex = 8;
            // 
            // txtAño
            // 
            txtAño.Location = new Point(120, 227);
            txtAño.Name = "txtAño";
            txtAño.Size = new Size(240, 27);
            txtAño.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.HotTrack;
            btnGuardar.ForeColor = SystemColors.Control;
            btnGuardar.Location = new Point(30, 290);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(330, 52);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(400, 350);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(120, 35);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(880, 350);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 35);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FrmAutobuses
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 420);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtAño);
            Controls.Add(label5);
            Controls.Add(txtColor);
            Controls.Add(label4);
            Controls.Add(txtPlaca);
            Controls.Add(label3);
            Controls.Add(txtModelo);
            Controls.Add(label2);
            Controls.Add(txtMarca);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "FrmAutobuses";
            Text = "Gestión de Autobuses";
            Load += FrmAutobuses_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtAño;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
    }
}