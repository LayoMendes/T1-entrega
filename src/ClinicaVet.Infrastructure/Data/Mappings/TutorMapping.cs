using ClinicaVet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicaVet.Infrastructure.Data.Mappings;

public class TutorMapping : IEntityTypeConfiguration<Tutor>
{
    public void Configure(EntityTypeBuilder<Tutor> builder)
    {
        builder.ToTable("tutores");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Nome).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Email).IsRequired().HasMaxLength(150);
        builder.Property(t => t.DataCadastro).IsRequired();

        // relacionamento 1:N, nao deixa apagar tutor que tem animal
        builder.HasMany(t => t.Animais)
               .WithOne(a => a.Tutor)
               .HasForeignKey(a => a.TutorId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
