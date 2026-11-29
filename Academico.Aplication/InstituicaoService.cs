using Academico.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Aplication
{
    public class InstituicaoService
    {
        private readonly IInstituicaoRepository _repo;
        public InstituicaoService(IInstituicaoRepository repo) => _repo = repo;

        public Task<List<Instituicao>> ListarAsync() => _repo.ListarAsync();
        public Task<Instituicao?> ObterAsync(long id) => _repo.ObterPorIdAsync(id);
        public Task CriarAsync(Instituicao i) => _repo.AdicionarAsync(i);
        public Task AtualizarAsync(Instituicao i) => _repo.AtualizarAsync(i);

        public async Task ExcluirAsync(long id)
        {
            var i = await _repo.ObterPorIdAsync(id);
            if (i != null) await _repo.RemoverAsync(i);
        }
    }
}
