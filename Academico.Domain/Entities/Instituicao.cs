using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Domain.Entities
{
    public class Instituicao
    {
        public long InstituicaoID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Endereco { get; set; }= string.Empty;
    }
    public class Departamento
    {
        public long DepartamentoID { get; set; }
        public string Nome { get; set; } = string.Empty;
    }

    public interface IInstituicaoRepository
    {
       Task<List<Instituicao>> ListarAsync();
       Task<Instituicao?> ObterPorIdAsync(long id);
       Task AdicionarAsync(Instituicao instituicao);
       Task AtualizarAsync(Instituicao instituicao);
       Task RemoverAsync(Instituicao instituicao);
    }
}

   