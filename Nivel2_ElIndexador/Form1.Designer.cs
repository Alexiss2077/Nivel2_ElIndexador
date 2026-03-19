namespace Nivel2_ElIndexador
{
    partial class Form1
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

        private void InitializeComponent()
        {
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            lblId = new Label();
            lblNombre = new Label();
            lblEdad = new Label();
            btnGuardar = new Button();
            btnBuscar = new Button();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(100, 27);
            txtId.Name = "txtId";
            txtId.Size = new Size(209, 27);
            txtId.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(100, 67);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(209, 27);
            txtNombre.TabIndex = 3;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(100, 107);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(209, 27);
            txtEdad.TabIndex = 2;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(30, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(27, 20);
            lblId.TabIndex = 7;
            lblId.Text = "ID:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 70);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre:";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(30, 110);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(46, 20);
            lblEdad.TabIndex = 5;
            lblEdad.Text = "Edad:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(30, 150);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(159, 74);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar Nuevo";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(229, 150);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(159, 74);
            btnBuscar.TabIndex = 0;
            btnBuscar.Text = "Buscar por ID";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(473, 318);
            Controls.Add(btnBuscar);
            Controls.Add(btnGuardar);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Controls.Add(txtId);
            Controls.Add(lblEdad);
            Controls.Add(lblNombre);
            Controls.Add(lblId);
            Name = "Form1";
            Text = "Nivel 2: El Indexador";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnBuscar;
    }
}