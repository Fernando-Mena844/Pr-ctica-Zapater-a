using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using Modelos.ConexionDataBase;

namespace Modelos.Entidades
{
    public class Categoria
    {
        private string nombreCategoria;
        private int idCategoria;

        public string NombreCategoria { get => nombreCategoria; set => nombreCategoria = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }

        public static DataTable CargarCategoria()
        {
            SqlConnection conexion = ConexionDB.Conectar();
            string consultaQuery = "select IdCategoria, NombreCategoria from Categorias";
            SqlDataAdapter add = new SqlDataAdapter(consultaQuery, conexion);
            DataTable tablaCarga = new DataTable();
            add.Fill(tablaCarga);
            return tablaCarga;

        }
    }
}
