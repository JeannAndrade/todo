using Domain.Hashtags;
using Domain.Tarefas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Mappings;

public class TarefaMapping : IEntityTypeConfiguration<Tarefa>
{
  public void Configure(EntityTypeBuilder<Tarefa> builder)
  {
    builder.ToTable("Tarefas");
    builder.HasKey(k => k.Id);
    builder.Property(e => e.Id).HasColumnName("TarefaId");
    builder.Property(e => e.Descricao).HasMaxLength(150).IsRequired();
    builder.Property(e => e.Finalizada).IsRequired();
    builder.Property(e => e.CategoriaId).HasColumnName("CategoriaId").IsRequired();
    builder.HasIndex(e => e.CategoriaId);

    builder
            .HasOne(e => e.Categoria)
            .WithMany(c => c.Tarefas)
            .HasForeignKey(e => e.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

    // N:N — Tarefa <-> Hashtag
    builder
        .HasMany(e => e.Hashtags)
        .WithMany(t => t.Tarefas)
        .UsingEntity<Dictionary<string, object>>(
            "TarefaHashtag",
            j => j
                .HasOne<Hashtag>()
                .WithMany()
                .HasForeignKey("HashtagId")
                .OnDelete(DeleteBehavior.Cascade),
            j => j
                .HasOne<Tarefa>()
                .WithMany()
                .HasForeignKey("TarefaId")
                .OnDelete(DeleteBehavior.Cascade),
            j =>
            {
              j.ToTable("TarefaHashtags");
              j.HasKey("TarefaId", "HashtagId");
              j.Property<Guid>("TarefaId").HasColumnName("TarefaId");
              j.Property<Guid>("HashtagId").HasColumnName("HashtagId");
              j.HasIndex("HashtagId");
            });
  }
}
