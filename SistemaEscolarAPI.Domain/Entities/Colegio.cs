using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolarAPI.Domain.Entities
{
    public class Colegio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string TipoColegio { get; set; } = null!;
    }
}
