using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolarAPI.Application.DTOs.Calificaciones
{
    public class CalificacionResponseDto
    {
        public int Id { get; set; }
        public int IdColegio { get; set; }
        public int IdMateria { get; set; }
        public int IdUsuario { get; set; }
        public decimal Calificacion { get; set; }
    }
}