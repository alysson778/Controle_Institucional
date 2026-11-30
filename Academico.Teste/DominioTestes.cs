using Academico.Dominio.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Academico.Testes;

[TestClass]
public class DominioTestes
{
    [TestMethod]
    public void CriarInstituicao_ComDadosValidos_DeveCriarComSucesso()
    {
        var instituicao = new Instituicao("  Faculdade Central  ", "  Rua das Flores, 100  ");

        Assert.AreEqual("Faculdade Central", instituicao.Nome);
        Assert.AreEqual("Rua das Flores, 100", instituicao.Endereco);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void CriarInstituicao_ComNomeInvalido_DeveLancarExcecao(string? nomeInvalido)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            new Instituicao(nomeInvalido!, "Rua A, 10"));
    }

    [TestMethod]
    public void AtualizarInstituicao_ComDadosValidos_DeveAtualizarNomeEEndereco()
    {
        var instituicao = new Instituicao("Campus Norte", "Av. Principal");

        instituicao.Atualizar("  Campus Sul  ", "  Av. Secundária, 200  ");

        Assert.AreEqual("Campus Sul", instituicao.Nome);
        Assert.AreEqual("Av. Secundária, 200", instituicao.Endereco);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void AtualizarInstituicao_ComNomeInvalido_DeveLancarExcecao(string? nomeInvalido)
    {
        var instituicao = new Instituicao("Campus Norte", "Av. Principal");

        Assert.ThrowsExactly<ArgumentException>(() =>
            instituicao.Atualizar(nomeInvalido!, "Av. Principal"));
    }

    [TestMethod]
    public void CriarDepartamento_ComDadosValidos_DeveCriarComSucesso()
    {
        var departamento = new Departamento("  Computação  ", 1);

        Assert.AreEqual("Computação", departamento.Nome);
        Assert.AreEqual(1, departamento.InstituicaoId);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void CriarDepartamento_ComNomeInvalido_DeveLancarExcecao(string? nomeInvalido)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            new Departamento(nomeInvalido!, 1));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-5)]
    public void CriarDepartamento_ComInstituicaoIdInvalido_DeveLancarExcecao(long instituicaoIdInvalido)
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            new Departamento("Engenharia", instituicaoIdInvalido));
    }

    [TestMethod]
    public void AtualizarDepartamento_ComDadosValidos_DeveAtualizarNomeEInstituicaoId()
    {
        var departamento = new Departamento("Física", 1);

        departamento.Atualizar("  Matemática  ", 2);

        Assert.AreEqual("Matemática", departamento.Nome);
        Assert.AreEqual(2, departamento.InstituicaoId);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-2)]
    public void AtualizarDepartamento_ComInstituicaoIdInvalido_DeveLancarExcecao(long instituicaoIdInvalido)
    {
        var departamento = new Departamento("Física", 1);

        Assert.ThrowsExactly<ArgumentException>(() =>
            departamento.Atualizar("Física", instituicaoIdInvalido));
    }
}