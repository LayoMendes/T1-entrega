using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Interfaces;
using ClinicaVet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVet.Infrastructure.Repositories;

public class AnimalRepository : Repository<Animal>, IAnimalRepository
{
    public AnimalRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Animal>> GetAllWithTutorAsync() =>
        await DbSet.AsNoTracking()
                   .Include(a => a.Tutor)
                   .OrderBy(a => a.Nome)
                   .ToListAsync();

    public async Task<Animal?> GetByIdWithTutorAsync(int id) =>
        await DbSet.Include(a => a.Tutor)
                   .FirstOrDefaultAsync(a => a.Id == id);
}
