using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolarAPI.Domain.Entities
{
    public class Calificacion
    {
        public int Id { get; set; }
        public int IdColegio { get; set; }
        public int IdMateria { get; set; }
        public int IdUsuario { get; set; }

        public decimal Valor { get; set; }
    }
}
