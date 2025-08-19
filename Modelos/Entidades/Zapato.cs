using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.ConexionDataBase;

namespace Modelos.Entidades
{
    public class Zapato
    {
        private int idZapato;
        private int idCategoria;
        private string nombreZapato;
        private double precio;
        private string imagenURL;
        private DateTime fechaCreación;

        public int IdZapato { get => idZapato; set => idZapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string NombreZapato { get => nombreZapato; set => nombreZapato = value; }
        public double Precio { get => precio; set => precio = value; }
        public string ImagenURL { get => imagenURL; set => imagenURL = value; }
        public DateTime FechaCreación { get => fechaCreación; set => fechaCreación = value; }

        public static DataTable CargarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string cadena = "select * from vistaCategoria;";
                SqlDataAdapter data = new SqlDataAdapter(cadena, conexion);
                DataTable tablavirtual = new DataTable();
                data.Fill(tablavirtual);
                return tablavirtual;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error a1 cargar datos" + ex);
                return null;
            }
        }
        public bool InsertarZapato()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string cadena = "INSERT INTO Zapatos (CategoriaId, Nombre, Precio, ImagenURL, FechaCreacion) VALUES (@IdCategoria, @NombreZapato, @Precio, @ImagenURL, @FechaCreación)";
                SqlCommand comando = new SqlCommand(cadena, conexion);
                comando.Parameters.AddWithValue("@IdCategoria", IdCategoria);
                comando.Parameters.AddWithValue("@NombreZapato", NombreZapato);
                comando.Parameters.AddWithValue("@Precio", Precio);
                comando.Parameters.AddWithValue("@ImagenURL", ImagenURL);
                comando.Parameters.AddWithValue("@FechaCreación", FechaCreación);
                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar datos" + ex, "Error al insertar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool EliminarZapato(int id)
        {
            try
            {
                SqlConnection conectar = ConexionDB.Conectar();
                string cadenaDelete = "DELETE FROM Zapatos WHERE IdZapato = @IdZapato";
                SqlCommand comando = new SqlCommand(cadenaDelete, conectar);
                comando.Parameters.AddWithValue("@IdZapato", id);
                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar datos." + ex, "Error al eliminar datos.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool ActualizarZapato()
        {
            try
            {
                SqlConnection conectar = ConexionDB.Conectar();
                StringBuilder queryUpdate = new StringBuilder();
                queryUpdate.Append("UPDATE Zapatos SET ");
                queryUpdate.Append("CategoriaId = @IdCategoria, ");
                queryUpdate.Append("Nombre = @NombreZapato, ");
                queryUpdate.Append("Precio = @Precio, ");
                queryUpdate.Append("ImagenURL = @ImagenURL, ");
                queryUpdate.Append("FechaCreacion = @FechaCreación ");
                queryUpdate.Append("WHERE IdZapato = @IdZapato");

                SqlCommand comando = new SqlCommand(queryUpdate.ToString(), conectar);
                comando.Parameters.AddWithValue("@IdCategoria", IdCategoria);
                comando.Parameters.AddWithValue("@NombreZapato", NombreZapato);
                comando.Parameters.AddWithValue("@Precio", Precio);
                comando.Parameters.AddWithValue("@ImagenURL", ImagenURL);
                comando.Parameters.AddWithValue("@FechaCreación", FechaCreación);
                comando.Parameters.AddWithValue("@IdZapato", IdZapato);
                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar datos\n" + ex, "Error al actualizar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        //Método para Buscar
        public static DataTable BuscarZapato(string termino)
        {
            SqlConnection conectar = ConexionDB.Conectar();
            string cadenaBuscar = "SELECT Z.IdZapato AS [N° de Registro], " +
                "Z.Nombre, " +
                "Z.Precio, " +
                "Z.ImagenURL, " +
                "Z.FechaCreacion AS [Fecha de registro], " +
                "C.IdCategoria, " +
                "C.NombreCategoria AS Categoría " +
                "FROM Zapatos Z " +
                "INNER JOIN Categorias C ON Z.CategoriaId = C.IdCategoria " +
                $"WHERE Z.Nombre LIKE '%{termino}%'";
            SqlDataAdapter data = new SqlDataAdapter(cadenaBuscar, conectar);
            DataTable tablaBuscar = new DataTable();
            data.Fill(tablaBuscar);
            return tablaBuscar;
        }
    }
}
