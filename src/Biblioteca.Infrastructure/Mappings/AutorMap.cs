using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Biblioteca.Infrastructure.Mappings;

public class AutorMap : IEntityTypeConfiguration<Autor>
{
    public void Configure(EntityTypeBuilder<Autor> builder)
    {
        builder.ToTable("Autores");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(a => a.Nacionalidade)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(a => a.DataNascimento)
            .HasColumnType("date");

        // Relacionamento 1:N — Autor (1) -> Livros (N)
        builder.HasMany(a => a.Livros)
            .WithOne(l => l.Autor)
            .HasForeignKey(l => l.AutorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
