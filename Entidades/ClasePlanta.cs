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
        public long? id { get; set; }
        public string nombre { get; set; }
        public string tipoPlanta { get; set; }

        public ClasePlanta(ClasePlanta planta)
        {
            id = planta.id;
            nombre = planta.nombre;
            tipoPlanta = planta.tipoPlanta;
        }

    }
}
