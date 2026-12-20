using Domain.Hashtags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Mappings
{
    public class HashtagMapping : IEntityTypeConfiguration<Hashtag>
    {
        public void Configure(EntityTypeBuilder<Hashtag> builder)
        {
            builder.ToTable("Hashtags");
            builder.HasKey(k => k.Id);
            builder.Property(e => e.Id).HasColumnName("HashtagId");
            builder.Property(e => e.Nome).HasMaxLength(80).IsRequired();
            builder.Property(e => e.NomeNormalizado).HasMaxLength(80).IsRequired();

            // Índice único no nome normalizado (evita tags duplicadas)
            builder.HasIndex(e => e.NomeNormalizado).IsUnique();

            // A relação N:N já foi configurada em TarefaMapping.
            // Não precisa repetir aqui — mas se quiser manter a
            // configuração dos dois lados, use o mesmo UsingEntity
            // com a mesma string "TarefaTag".
        }
    }
}