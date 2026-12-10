using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Interfaces;
using ClinicaVet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVet.Infrastructure.Repositories;

public class TutorRepository : Repository<Tutor>, ITutorRepository
{
    public TutorRepository(AppDbContext context) : base(context) { }

    public override async Task<IEnumerable<Tutor>> GetAllAsync() =>
        await DbSet.AsNoTracking().OrderBy(t => t.Nome).ToListAsync();

    public async Task<bool> PossuiAnimaisAsync(int tutorId) =>
        await Context.Animais.AnyAsync(a => a.TutorId == tutorId);

    public async Task<bool> EmailEmUsoAsync(string email, int? ignorarTutorId = null)
    {
        var emailNormalizado = email.Trim().ToLower();
        return await DbSet.AnyAsync(t =>
            t.Email.ToLower() == emailNormalizado &&
            (ignorarTutorId == null || t.Id != ignorarTutorId));
    }

    public async Task<bool> ExisteAsync(int tutorId) =>
        await DbSet.AnyAsync(t => t.Id == tutorId);
}
