using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Veterinaria_3196324_20070401
{
    public partial class FrmRegistro_3196324_20070401 : Form
    {
        // Usamos la capa de Negocio, no Datos directamente
        private readonly NegocioMascota_3196324_20070401 _negocio =
            new NegocioMascota_3196324_20070401();
        public FrmRegistro_3196324_20070401()
        {
            InitializeComponent();
        }

        private void btnnGuardar_Click(object sender, EventArgs e)
        {

            // Validamos que el peso sea número antes de crear el objeto
            if (!double.TryParse(txtPeso.Text, out double peso))
            {
                MessageBox.Show("El peso debe ser un número. Ej: 4.5",
                    "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return;
            }

            // Creamos el objeto con los datos del formulario
            var mascota = new Mascota_3196324_20070401
            {
                NombreDueno = txtNombreDueno.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                NombreMascota = txtNombreMascota.Text.Trim(),
                Especie = txtEspecie.Text.Trim(),
                Raza = txtRaza.Text.Trim(),
                Color = txtColor.Text.Trim(),
                Peso = peso
            };

            // Enviamos a Negocio: él valida y llama a Datos
            string resultado = _negocio.Registrar(mascota);

            if (resultado == "OK")
            {
                MessageBox.Show("¡Mascota registrada exitosamente!", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(resultado, "No se pudo guardar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void LimpiarCampos()
        {
            txtNombreDueno.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtNombreMascota.Clear();
            txtEspecie.Clear();
            txtRaza.Clear();
            txtColor.Clear();
            txtPeso.Clear();
            txtNombreDueno.Focus();
        }

        private void btnnVerRegistros_Click(object sender, EventArgs e)
        {
            var frm = new FrmConsulta_3196324_20070401();
            frm.Show();
            this.Hide();
        }

        private void btnnRegresar_Click(object sender, EventArgs e)
        {
            var frm = new FrmBienvenida_3196324_20070401();
            frm.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
