using Academico.Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Academico.Dados.Contexto;

public class AcademicoContext : DbContext
{
    public AcademicoContext(DbContextOptions<AcademicoContext> options) : base(options) { }

    public DbSet<Instituicao> Instituicoes => Set<Instituicao>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instituicao>()
            .HasMany(i => i.Departamentos)
            .WithOne(d => d.Instituicao)
            .HasForeignKey(d => d.InstituicaoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
/* 
sqllocaldb info
sqllocaldb create mssqllocaldb
sqllocaldb start mssqllocaldb
Update-Database
*/