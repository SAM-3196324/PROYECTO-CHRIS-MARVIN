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
    public partial class FrmConsulta_3196324_20070401 : Form
    {
        private readonly NegocioMascota_3196324_20070401 _negocio =
            new NegocioMascota_3196324_20070401();

        public FrmConsulta_3196324_20070401()
        {
            InitializeComponent();
        }

        private void FrmConsulta_3196324_20070401_Load(object sender, EventArgs e) => CargarTabla();

        private void CargarTabla()
        {
            dgvMascotas.DataSource = _negocio.ListarTodas();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(txtBuscarId.Text, out int id))
            {
                MessageBox.Show("Escribe un ID numérico válido.", "Aviso");
                return;
            }

            var m = _negocio.Buscar(id);
            if (m != null)
            {
                // Mostramos el resultado en los campos de detalle
                txtDetNombreDueno.Text = m.NombreDueno;
                txtDetTelefono.Text = m.Telefono;
                txtDetCorreo.Text = m.Correo;
                txtDetNombreMascota.Text = m.NombreMascota;
                txtDetEspecie.Text = m.Especie;
                txtDetRaza.Text = m.Raza;
                txtDetColor.Text = m.Color;
                txtDetPeso.Text = m.Peso.ToString();
            }
            else
            {
                MessageBox.Show("No se encontró ninguna mascota con ID: " + id, "Sin resultado");
            }


        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarTabla();

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(txtBuscarId.Text, out int id))
            {
                MessageBox.Show("Escribe el ID del registro a eliminar.", "Aviso");
                return;
            }

            var confirmar = MessageBox.Show(
                "¿Eliminar la mascota con ID " + id + "? Esta acción no se puede deshacer.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmar == DialogResult.Yes)
            {
                bool ok = _negocio.Eliminar(id);
                if (ok)
                {
                    MessageBox.Show("Registro eliminado.", "Éxito");
                    LimpiarDetalle();
                    CargarTabla();
                }
                else
                    MessageBox.Show("No se pudo eliminar. Verifica el ID.", "Error");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarDetalle();

        private void LimpiarDetalle()
        {
            txtBuscarId.Clear();
            txtDetNombreDueno.Clear();
            txtDetTelefono.Clear();
            txtDetCorreo.Clear();
            txtDetNombreMascota.Clear();
            txtDetEspecie.Clear();
            txtDetRaza.Clear();
            txtDetColor.Clear();
            txtDetPeso.Clear();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            var frm = new FrmRegistro_3196324_20070401();
            frm.Show();
            this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e) => Application.Exit();
    }
}
