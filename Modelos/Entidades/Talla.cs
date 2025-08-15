using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public class Talla
    {
        private string tallazapato;
        private int idTa11a;
        private int idZapato;
        private int cantidad;
        public string Tallazapato { get => tallazapato; set => tallazapato = value; }
        public int IdTa11a { get => idTa11a; set => idTa11a = value; }
        public int IdZapato { get => idZapato; set => idZapato = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }

    }
}
