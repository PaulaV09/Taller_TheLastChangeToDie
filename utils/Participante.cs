using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Taller_TheLastChangeToDie
{
    public class Participante
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Documento { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public bool EsVip { get; set; }

        public override bool Equals(object obj)
        {
            var otro = obj as Participante;

            if (otro == null) return false;

            return Documento == otro.Documento ||
                   Email.Trim().ToLower() == otro.Email.Trim().ToLower();
        }

        public override int GetHashCode()
        {
            return Documento.GetHashCode();
        }
    }
}