using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Taller_TheLastChangeToDie
{
    public class Estudiante
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public override bool Equals(object obj)
        {
            var otro = obj as Estudiante;

            if (otro == null) return false;

            return Codigo == otro.Codigo;
        }

        public override int GetHashCode()
        {
            return Codigo.GetHashCode();
        }
    }
}