using Academico.Dados.Repositorios;
using Academico.Dominio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Web.Controllers;

public class InstituicaoController : Controller
{
    private readonly InstituicaoRepositorio _repositorio;

    public InstituicaoController(InstituicaoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _repositorio.ListarAsync();
        return View(lista);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string nome, string endereco)
    {
        try
        {
            var instituicao = new Instituicao(nome, endereco);
            await _repositorio.AdicionarAsync(instituicao);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Nome = nome;
            ViewBag.Endereco = endereco;
            return View();
        }
    }

    public async Task<IActionResult> Edit(long id)
    {
        var instituicao = await _repositorio.BuscarPorIdAsync(id);
        if (instituicao == null)
            return NotFound();

        return View(instituicao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, string nome, string endereco)
    {
        var instituicao = await _repositorio.BuscarPorIdAsync(id);
        if (instituicao == null)
            return NotFound();

        try
        {
            instituicao.Atualizar(nome, endereco);
            await _repositorio.AtualizarAsync(instituicao);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(instituicao);
        }
    }

    public async Task<IActionResult> Delete(long id)
    {
        var instituicao = await _repositorio.BuscarPorIdAsync(id);
        if (instituicao == null)
            return NotFound();

        return View(instituicao);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var instituicao = await _repositorio.BuscarPorIdAsync(id);
        if (instituicao != null)
            await _repositorio.RemoverAsync(instituicao);

        return RedirectToAction(nameof(Index));
    }
}