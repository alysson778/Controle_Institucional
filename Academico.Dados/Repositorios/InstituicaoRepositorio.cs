using Academico.Dados.Contexto;
using Academico.Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Academico.Dados.Repositorios;

public class InstituicaoRepositorio
{
    private readonly AcademicoContext _context;

    public InstituicaoRepositorio(AcademicoContext context)
    {
        _context = context;
    }

    public async Task<List<Instituicao>> ListarAsync()
        => await _context.Instituicoes.OrderBy(i => i.Nome).ToListAsync();

    public async Task<Instituicao?> BuscarPorIdAsync(long id)
        => await _context.Instituicoes.Include(i => i.Departamentos).FirstOrDefaultAsync(i => i.Id == id);

    public async Task AdicionarAsync(Instituicao instituicao)
    {
        await _context.Instituicoes.AddAsync(instituicao);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Instituicao instituicao)
    {
        _context.Instituicoes.Update(instituicao);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Instituicao instituicao)
    {
        _context.Instituicoes.Remove(instituicao);
        await _context.SaveChangesAsync();
    }
}