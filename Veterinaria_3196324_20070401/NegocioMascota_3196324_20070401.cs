using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Veterinaria_3196324_20070401
{
     public class NegocioMascota_3196324_20070401
    {

        // Instancia de la capa de datos (solo esta clase la usa)
        private readonly DatosMascotas_3196324_20070401 _datos =
            new DatosMascotas_3196324_20070401();

        // ── REGISTRAR ─────────────────────────────────────────
        // Valida y luego guarda. Devuelve:
        //   "OK"             → todo salió bien
        //   Mensaje de texto → qué campo falta o está mal
        public string Registrar(Mascota_3196324_20070401 m)
        {
            if (string.IsNullOrWhiteSpace(m.NombreDueno))
                return "El nombre del dueño es obligatorio.";

            if (string.IsNullOrWhiteSpace(m.Telefono))
                return "El teléfono es obligatorio.";

            if (string.IsNullOrWhiteSpace(m.NombreMascota))
                return "El nombre de la mascota es obligatorio.";

            if (string.IsNullOrWhiteSpace(m.Especie))
                return "La especie es obligatoria.";

            if (m.Peso <= 0)
                return "El peso debe ser mayor a 0.";

            bool guardado = _datos.Insertar(m);
            return guardado ? "OK" : "No se pudo guardar. Revisa la conexión.";
        }

        // ── LISTAR TODAS ──────────────────────────────────────
        // Devuelve la lista completa para el DataGridView.
        public List<Mascota_3196324_20070401> ListarTodas()
        {
            return _datos.ObtenerTodas();
        }

        // ── BUSCAR ────────────────────────────────────────────
        // Devuelve la mascota con ese Id, o null si no existe.
        public Mascota_3196324_20070401 Buscar(int id)
        {
            return _datos.BuscarPorId(id);
        }

        // ── ELIMINAR ──────────────────────────────────────────
        // Retorna true si se eliminó, false si no.
        public bool Eliminar(int id)
        {
            return _datos.Eliminar(id);
        }
    }
}
