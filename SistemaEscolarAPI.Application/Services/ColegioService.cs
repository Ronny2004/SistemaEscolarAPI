using SistemaEscolarAPI.Application.Interfaces;
using SistemaEscolarAPI.Domain.Entities;

public class ColegioService
{
    private readonly IGenericRepository<Colegio> _repository;

    public ColegioService(IGenericRepository<Colegio> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Colegio>> GetAllAsync()
        => await _repository.GetAllAsync();

    public async Task<Colegio?> GetByIdAsync(int id)
        => await _repository.GetByIdAsync(id);

    public async Task CreateAsync(Colegio colegio)
    {
        await _repository.AddAsync(colegio);
    }

    public void Update(Colegio colegio)
    {
        _repository.Update(colegio);
    }

    public void Delete(Colegio colegio)
    {
        _repository.Delete(colegio);
    }
}
