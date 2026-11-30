using Academico.Dados.Contexto;
using Academico.Dados.Repositorios;
using Academico.Dominio.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Academico.Testes;

[TestClass]
public class DadosTestes
{
    private static AcademicoContext CriarContextoEmMemoria(string nomeBanco)
    {
        var options = new DbContextOptionsBuilder<AcademicoContext>()
            .UseInMemoryDatabase(databaseName: nomeBanco)
            .Options;

        return new AcademicoContext(options);
    }

    [TestMethod]
    public async Task InstituicaoRepositorio_AdicionarEListar_DevePersistirInstituicao()
    {
        using var context = CriarContextoEmMemoria(nameof(InstituicaoRepositorio_AdicionarEListar_DevePersistirInstituicao));
        var repo = new InstituicaoRepositorio(context);

        await repo.AdicionarAsync(new Instituicao("Universidade Sul", "Av. Brasil, 500"));
        var lista = await repo.ListarAsync();

        Assert.AreEqual(1, lista.Count);
        Assert.AreEqual("Universidade Sul", lista[0].Nome);
    }

    [TestMethod]
    public async Task DepartamentoRepositorio_AdicionarEListar_DeveVincularInstituicao()
    {
        using var context = CriarContextoEmMemoria(nameof(DepartamentoRepositorio_AdicionarEListar_DeveVincularInstituicao));
        var instituicaoRepo = new InstituicaoRepositorio(context);
        var departamentoRepo = new DepartamentoRepositorio(context);

        var instituicao = new Instituicao("Instituto Tecnológico", "Rua Central, 20");
        await instituicaoRepo.AdicionarAsync(instituicao);

        var departamento = new Departamento("Sistemas de Informação", instituicao.Id);
        await departamentoRepo.AdicionarAsync(departamento);

        var departamentos = await departamentoRepo.ListarAsync();

        Assert.AreEqual(1, departamentos.Count);
        Assert.AreEqual("Sistemas de Informação", departamentos[0].Nome);
        Assert.AreEqual("Instituto Tecnológico", departamentos[0].Instituicao?.Nome);
    }
    [TestMethod]
    public async Task DepartamentoRepositorio_BuscarPorIdAsync_DeveRetornarDepartamentoComInstituicao()
    {
        using var context = CriarContextoEmMemoria(nameof(DepartamentoRepositorio_BuscarPorIdAsync_DeveRetornarDepartamentoComInstituicao));
        var instRepo = new InstituicaoRepositorio(context);
        var deptRepo = new DepartamentoRepositorio(context);

        var instituicao = new Instituicao("Centro Universitário", "Av. Central");
        await instRepo.AdicionarAsync(instituicao);

        var dept = new Departamento("Administração", instituicao.Id);
        await deptRepo.AdicionarAsync(dept);

        var buscado = await deptRepo.BuscarPorIdAsync(dept.Id);

        Assert.IsNotNull(buscado);
        Assert.AreEqual("Administração", buscado.Nome);
        Assert.AreEqual("Centro Universitário", buscado.Instituicao?.Nome);
    }
}
