using SistemaEscolarAPI.Application.Interfaces;
using SistemaEscolarAPI.Domain.Entities;

namespace SistemaEscolarAPI.Application.Services
{
    public class MateriaService
    {
        private readonly IGenericRepository<Materia> _repo;

        public MateriaService(IGenericRepository<Materia> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Materia>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<Materia?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(Materia materia)
            => await _repo.AddAsync(materia);

        public void Update(Materia materia)
            => _repo.Update(materia);

        public void Delete(Materia materia)
            => _repo.Delete(materia);
    }
}
