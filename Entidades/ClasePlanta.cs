using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// escenario es una foto de la encapsulacion

namespace DemoAlgoritmos.Entidades
{
    public class ClasePlanta
    {
        public ClasePlanta()
        {
        }
        public List<int> GenerarValores(int n)
        {
            List<int> listaSalida = new List<int>();
            for (int i = 0; i < n; i++)
            {
                listaSalida.Add(5*(i + 1));
            }
            return listaSalida;
        }

    }
}
