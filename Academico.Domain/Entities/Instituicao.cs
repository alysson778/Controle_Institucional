using System;
using System.Collections.Generic;
using System.Text;


namespace Academico.Dominio.Entities;

    public class Instituicao
    {
        public long Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public string Endereco { get; private set; } = string.Empty;
        public List<Departamento> Departamentos { get; private set; } = new();

        private Instituicao() { }

        public Instituicao(string nome, string endereco)
        {
            Atualizar(nome, endereco);
        }

        public void Atualizar(string nome, string endereco)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da instituição é obrigatório.");

            Nome = nome.Trim();
            Endereco = endereco?.Trim() ?? string.Empty;
        }
    
}

    
    

   