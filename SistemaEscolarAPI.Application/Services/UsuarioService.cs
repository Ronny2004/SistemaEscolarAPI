using SistemaEscolarAPI.Application.Interfaces;
using SistemaEscolarAPI.Domain.Entities;

namespace SistemaEscolarAPI.Application.Services
{
    public class UsuarioService
    {
        private readonly IGenericRepository<Usuario> _repo;

        public UsuarioService(IGenericRepository<Usuario> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<Usuario?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(Usuario usuario)
            => await _repo.AddAsync(usuario);

        public void Update(Usuario usuario)
            => _repo.Update(usuario);

        public void Delete(Usuario usuario)
            => _repo.Delete(usuario);
    }
}
