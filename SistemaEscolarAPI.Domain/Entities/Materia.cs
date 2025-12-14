using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolarAPI.Domain.Entities
{
    public class Materia
    {
        public int Id { get; set; }
        public int IdColegio { get; set; }

        public string Nombre { get; set; } = null!;
        public string Area { get; set; } = null!;
        public int NumeroEstudiantes { get; set; }
        public string DocenteAsignado { get; set; } = null!;
        public string Curso { get; set; } = null!;
        public string Paralelo { get; set; } = null!;
    }
}
