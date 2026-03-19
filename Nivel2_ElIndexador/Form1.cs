using System;
using System.Windows.Forms;

namespace Nivel2_ElIndexador
{
    public partial class Form1 : Form
    {
        private GestorArchivosIndexado gestor = new GestorArchivosIndexado();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var c = new Ciudadano(int.Parse(txtId.Text), txtNombre.Text, int.Parse(txtEdad.Text));
                gestor.GuardarCiudadano(c);
                MessageBox.Show("Registro guardado e indexado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                var resultado = gestor.BuscarPorId(id);
                if (resultado.HasValue)
                {
                    txtNombre.Text = resultado.Value.Nombre;
                    txtEdad.Text = resultado.Value.Edad.ToString();
                }
                else
                {
                    MessageBox.Show("ID no encontrado en el índice.");
                }
            }
        }
    }
}