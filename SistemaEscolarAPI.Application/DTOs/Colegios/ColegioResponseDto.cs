using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolarAPI.Application.DTOs.Colegios
{
    public class ColegioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string TipoColegio { get; set; }
    }
}