using Academico.Domain.Entities;
using Academico.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Dominio.Entities
{
    public class Departamento
    {
        public long Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public long InstituicaoId { get; private set; }
        public Instituicao? Instituicao { get; private set; }

        private Departamento() { }

        public Departamento(string nome, long instituicaoId)
        {
            Atualizar(nome, instituicaoId);
        }

        public void Atualizar(string nome, long instituicaoId)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do departamento é obrigatório.");

            if (instituicaoId <= 0)
                throw new ArgumentException("Selecione uma instituição válida.");

            Nome = nome.Trim();
            InstituicaoId = instituicaoId;
        }
    }
}