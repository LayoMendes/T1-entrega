using ClinicaVet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicaVet.Infrastructure.Data.Mappings;

public class AnimalMapping : IEntityTypeConfiguration<Animal>
{
    public void Configure(EntityTypeBuilder<Animal> builder)
    {
        builder.ToTable("animais");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Nome).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Especie).IsRequired().HasMaxLength(50);
        builder.Property(a => a.DataNascimento).IsRequired();
        builder.Property(a => a.Peso).IsRequired().HasPrecision(6, 2);
        builder.Property(a => a.TutorId).IsRequired();
    }
}
