using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Veterinaria_3196324_20070401
{
    public class DatosMascotas_3196324_20070401
    {

        private static string RUTA =
        @"C:\Users\Alvaro Rivas\Downloads\VeterinariaNCapa_3196324_20070401\EntregaFinal\BaseDeDatos\Veterinaria_3196324_20070401.accdb";

        // Construye la cadena de conexión usando la ruta de arriba
        private static string Conexion =>
        "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + RUTA + ";";

        // ── INSERTAR ─────────────────────────────────────────
        // Recibe un objeto Mascota y lo guarda en la tabla.
        // Retorna true si se guardó, false si ocurrió un error.
        public bool Insertar(Mascota_3196324_20070401 m)
        {
            string sql =
                "INSERT INTO Mascotas_3196324_20070401 " +
                "(NombreDueno, Telefono, Correo, NombreMascota, Especie, Raza, Color, Peso) " +
                "VALUES (@nd, @tel, @cor, @nm, @esp, @raza, @col, @peso)";

            using (var con = new OleDbConnection(Conexion))
            using (var cmd = new OleDbCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nd", m.NombreDueno);
                cmd.Parameters.AddWithValue("@tel", m.Telefono);
                cmd.Parameters.AddWithValue("@cor", m.Correo);
                cmd.Parameters.AddWithValue("@nm", m.NombreMascota);
                cmd.Parameters.AddWithValue("@esp", m.Especie);
                cmd.Parameters.AddWithValue("@raza", m.Raza);
                cmd.Parameters.AddWithValue("@col", m.Color);
                cmd.Parameters.AddWithValue("@peso", m.Peso);
                try
                {
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar:\n" + ex.Message, "Error BD",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // ── OBTENER TODAS ─────────────────────────────────────
        // Lee todos los registros y los devuelve como lista.
        // El DataGridView del formulario de Consulta usa esta lista.
        public List<Mascota_3196324_20070401> ObtenerTodas()
        {
            var lista = new List<Mascota_3196324_20070401>();
            string sql = "SELECT * FROM Mascotas_3196324_20070401";

            using (var con = new OleDbConnection(Conexion))
            using (var cmd = new OleDbCommand(sql, con))
            {
                try
                {
                    con.Open();
                    var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        lista.Add(new Mascota_3196324_20070401
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            NombreDueno = r["NombreDueno"].ToString(),
                            Telefono = r["Telefono"].ToString(),
                            Correo = r["Correo"].ToString(),
                            NombreMascota = r["NombreMascota"].ToString(),
                            Especie = r["Especie"].ToString(),
                            Raza = r["Raza"].ToString(),
                            Color = r["Color"].ToString(),
                            Peso = Convert.ToDouble(r["Peso"])
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer datos:\n" + ex.Message, "Error BD",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return lista;
        }

        // ── BUSCAR POR ID ─────────────────────────────────────
        // Devuelve el objeto Mascota que tenga ese Id,
        // o null si no existe ninguno.
        public Mascota_3196324_20070401 BuscarPorId(int id)
        {
            string sql = "SELECT * FROM Mascotas_3196324_20070401 WHERE Id = @id";

            using (var con = new OleDbConnection(Conexion))
            using (var cmd = new OleDbCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    con.Open();
                    var r = cmd.ExecuteReader();
                    if (r.Read())
                        return new Mascota_3196324_20070401
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            NombreDueno = r["NombreDueno"].ToString(),
                            Telefono = r["Telefono"].ToString(),
                            Correo = r["Correo"].ToString(),
                            NombreMascota = r["NombreMascota"].ToString(),
                            Especie = r["Especie"].ToString(),
                            Raza = r["Raza"].ToString(),
                            Color = r["Color"].ToString(),
                            Peso = Convert.ToDouble(r["Peso"])
                        };
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar:\n" + ex.Message, "Error BD",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return null;
        }

        // ── ELIMINAR ──────────────────────────────────────────
        // Borra el registro con ese Id.
        // Retorna true si eliminó algo, false si no.
        public bool Eliminar(int id)
        {
            string sql = "DELETE FROM Mascotas_3196324_20070401 WHERE Id = @id";

            using (var con = new OleDbConnection(Conexion))
            using (var cmd = new OleDbCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar:\n" + ex.Message, "Error BD",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}