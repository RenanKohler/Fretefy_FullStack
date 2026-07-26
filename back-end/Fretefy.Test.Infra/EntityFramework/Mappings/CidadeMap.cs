using Fretefy.Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Fretefy.Test.Infra.EntityFramework.Mappings
{
    public class CidadeMap : IEntityTypeConfiguration<Cidade>
    {
        public void Configure(EntityTypeBuilder<Cidade> builder)
        {
            builder.ToTable("Cidade");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasMaxLength(1024).IsRequired();
            builder.Property(p => p.UF).HasMaxLength(2).IsRequired();

            // Os ids da carga inicial são fixos de propósito: usar Guid.NewGuid() aqui faria o
            // modelo mudar a cada build, e toda nova migration recriaria as 27 cidades.
            builder.HasData(
                new Cidade(new Guid("afc12ff5-eacd-420a-835a-69e9b3b7821c"), "Rio Branco", "AC"),
                new Cidade(new Guid("a3fc3b39-3c3c-4a58-8c50-fdd19209777f"), "Maceió", "AL"),
                new Cidade(new Guid("ec8390ca-f9a5-4a9e-9654-9405ccbabc7c"), "Macapá", "AP"),
                new Cidade(new Guid("596df90c-e617-45cb-be33-826801519e46"), "Manaus", "AM"),
                new Cidade(new Guid("784647e2-5430-459e-898b-4c915ee4b412"), "Salvador", "BA"),
                new Cidade(new Guid("e3dcbced-4326-4007-94df-c33f8c77a204"), "Fortaleza", "CE"),
                new Cidade(new Guid("46698f17-4273-4e5c-a56d-dda97d426f26"), "Brasília", "DF"),
                new Cidade(new Guid("439a8192-2f0f-43a7-8a2c-ee9bbbd6c4d3"), "Vitória", "ES"),
                new Cidade(new Guid("bb824c5c-a427-4a95-a7b4-f8183f3f8e94"), "Goiânia", "GO"),
                new Cidade(new Guid("18e191f0-eef9-4451-bea1-de5f78d125f8"), "São Luís", "MA"),
                new Cidade(new Guid("588c12b7-703c-4944-b5ba-0fbed191eb02"), "Cuiabá", "MT"),
                new Cidade(new Guid("72b8cfd2-617d-435e-8f79-6e6e46aac155"), "Campo Grande", "MS"),
                new Cidade(new Guid("4b4077ab-47f7-44b6-bf44-56f03ca18532"), "Belo Horizonte", "MG"),
                new Cidade(new Guid("e7d03670-5d06-40dd-a4d8-41c4fe49a994"), "Belém", "PA"),
                new Cidade(new Guid("eff2ddee-6df9-4d52-80b7-1e4b1164e343"), "João Pessoa", "PB"),
                new Cidade(new Guid("dc5ff91b-68d1-4759-9dba-4ade4bd4740d"), "Curitiba", "PR"),
                new Cidade(new Guid("653fcdce-73b1-47ac-9e98-a5380bec8788"), "Recife", "PE"),
                new Cidade(new Guid("0a8e109c-ee00-40d6-9a01-040618746f2f"), "Teresina", "PI"),
                new Cidade(new Guid("6756d8f6-3f78-4886-91dd-e4753f9e72bc"), "Rio de Janeiro", "RJ"),
                new Cidade(new Guid("f8e6890f-e0d0-46ec-8f34-292de4b1f83b"), "Natal", "RN"),
                new Cidade(new Guid("ec209ffa-37ea-4587-8bc6-8afe7cd00042"), "Porto Alegre", "RS"),
                new Cidade(new Guid("0a8248d1-3b62-4fb7-afc8-955b1c8ebc61"), "Porto Velho", "RO"),
                new Cidade(new Guid("c04bb270-65a7-4577-bd4c-631fa931d0e2"), "Boa Vista", "RR"),
                new Cidade(new Guid("a71ac957-1859-49b7-aa65-cc9327f4a3ce"), "Florianópolis", "SC"),
                new Cidade(new Guid("c215fc2e-bcda-4404-8efb-4b23c4433c5b"), "São Paulo", "SP"),
                new Cidade(new Guid("7d73f17e-90d6-4230-a391-31520365ca67"), "Aracaju", "SE"),
                new Cidade(new Guid("6ab3cbd8-bcdf-4287-bee3-5885fb656d08"), "Palmas", "TO")
            );
        }
    }
}
