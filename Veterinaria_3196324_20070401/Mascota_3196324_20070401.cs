using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Veterinaria_3196324_20070401
{
    public class Mascota_3196324_20070401
    {

        // ── Datos del dueño ──────────────────────────────────
        public int Id { get; set; }
        public string NombreDueno { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        // ── Datos de la mascota ──────────────────────────────
        public string NombreMascota { get; set; }
        public string Especie { get; set; }
        public string Raza { get; set; }
        public string Color { get; set; }
        public double Peso { get; set; }
    }
}
