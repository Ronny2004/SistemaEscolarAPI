using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolarAPI.Application.DTOs.Usuarios
{
    public class UsuarioCreateDto
    {
        public string NombreCompleto { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string CorreoElectronico { get; set; }
        public string Rol { get; set; }
    }
}