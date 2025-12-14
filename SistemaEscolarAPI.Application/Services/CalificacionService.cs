using SistemaEscolarAPI.Application.Interfaces;
using SistemaEscolarAPI.Domain.Entities;

namespace SistemaEscolarAPI.Application.Services
{
    public class CalificacionService
    {
        private readonly IGenericRepository<Calificacion> _repo;

        public CalificacionService(IGenericRepository<Calificacion> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Calificacion>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<Calificacion?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(Calificacion calificacion)
            => await _repo.AddAsync(calificacion);

        public void Update(Calificacion calificacion)
            => _repo.Update(calificacion);

        public void Delete(Calificacion calificacion)
            => _repo.Delete(calificacion);
    }
}
