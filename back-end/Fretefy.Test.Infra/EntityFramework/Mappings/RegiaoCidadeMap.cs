using Fretefy.Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fretefy.Test.Infra.EntityFramework.Mappings
{
    public class RegiaoCidadeMap : IEntityTypeConfiguration<RegiaoCidade>
    {
        public void Configure(EntityTypeBuilder<RegiaoCidade> builder)
        {
            builder.ToTable("RegiaoCidade");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.RegiaoId).IsRequired();
            builder.Property(p => p.CidadeId).IsRequired();

            builder.HasOne(p => p.Cidade)
                .WithMany()
                .HasForeignKey(p => p.CidadeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Garante no banco a regra de "não repetir a mesma cidade dentro da região".
            builder.HasIndex(p => new { p.RegiaoId, p.CidadeId }).IsUnique();
        }
    }
}
