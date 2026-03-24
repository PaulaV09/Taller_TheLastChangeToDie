using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Taller_TheLastChangeToDie
{
    public class Taller
    {
        public string Nombre { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public int Capacidad { get; set; }
    }
}