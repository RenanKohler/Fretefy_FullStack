using Fretefy.Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fretefy.Test.Infra.EntityFramework.Mappings
{
    public class RegiaoMap : IEntityTypeConfiguration<Regiao>
    {
        public void Configure(EntityTypeBuilder<Regiao> builder)
        {
            builder.ToTable("Regiao");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome)
                .HasMaxLength(Regiao.TamanhoMaximoNome)
                .UseCollation("NOCASE")
                .IsRequired();

            builder.Property(p => p.Ativa).IsRequired();
            builder.Property(p => p.DataCriacao).IsRequired();
            builder.Property(p => p.DataAlteracao);

            // Garante no banco a regra de "não permitir duas regiões com o mesmo nome".
            // A collation NOCASE faz o índice ignorar diferença de maiúsculas/minúsculas.
            builder.HasIndex(p => p.Nome).IsUnique();

            builder.HasMany(p => p.Cidades)
                .WithOne(p => p.Regiao)
                .HasForeignKey(p => p.RegiaoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
