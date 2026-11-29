using Academico.Dados.Contexto;
using Academico.Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Academico.Dados.Repositorios;

public class DepartamentoRepositorio
{
    private readonly AcademicoContext _context;

    public DepartamentoRepositorio(AcademicoContext context)
    {
        _context = context;
    }

    public async Task<List<Departamento>> ListarAsync()
        => await _context.Departamentos.Include(d => d.Instituicao).OrderBy(d => d.Nome).ToListAsync();

    public async Task<Departamento?> BuscarPorIdAsync(long id)
        => await _context.Departamentos.Include(d => d.Instituicao).FirstOrDefaultAsync(d => d.Id == id);

    public async Task AdicionarAsync(Departamento departamento)
    {
        await _context.Departamentos.AddAsync(departamento);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Departamento departamento)
    {
        _context.Departamentos.Update(departamento);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Departamento departamento)
    {
        _context.Departamentos.Remove(departamento);
        await _context.SaveChangesAsync();
    }
}