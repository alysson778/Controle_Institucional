using Academico.Dados.Repositorios;
using Academico.Dominio.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academico.Web.Controllers;

public class DepartamentoController : Controller
{
    private readonly DepartamentoRepositorio _departamentoRepo;
    private readonly InstituicaoRepositorio _instituicaoRepo;

    public DepartamentoController(
        DepartamentoRepositorio departamentoRepo,
        InstituicaoRepositorio instituicaoRepo)
    {
        _departamentoRepo = departamentoRepo;
        _instituicaoRepo = instituicaoRepo;
    }

    private async Task CarregarInstituicoesAsync(long? selecionadaId = null)
    {
        var instituicoes = await _instituicaoRepo.ListarAsync();
        ViewBag.Instituicoes = new SelectList(instituicoes, "Id", "Nome", selecionadaId);
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _departamentoRepo.ListarAsync();
        return View(lista);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarInstituicoesAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string nome, long instituicaoId)
    {
        try
        {
            var departamento = new Departamento(nome, instituicaoId);
            await _departamentoRepo.AdicionarAsync(departamento);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Nome = nome;
            await CarregarInstituicoesAsync(instituicaoId);
            return View();
        }
    }

    public async Task<IActionResult> Edit(long id)
    {
        var departamento = await _departamentoRepo.BuscarPorIdAsync(id);
        if (departamento == null)
            return NotFound();

        await CarregarInstituicoesAsync(departamento.InstituicaoId);
        return View(departamento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, string nome, long instituicaoId)
    {
        var departamento = await _departamentoRepo.BuscarPorIdAsync(id);
        if (departamento == null)
            return NotFound();

        try
        {
            departamento.Atualizar(nome, instituicaoId);
            await _departamentoRepo.AtualizarAsync(departamento);
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarInstituicoesAsync(instituicaoId);
            return View(departamento);
        }
    }

    public async Task<IActionResult> Delete(long id)
    {
        var departamento = await _departamentoRepo.BuscarPorIdAsync(id);
        if (departamento == null)
            return NotFound();

        return View(departamento);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var departamento = await _departamentoRepo.BuscarPorIdAsync(id);
        if (departamento != null)
            await _departamentoRepo.RemoverAsync(departamento);

        return RedirectToAction(nameof(Index));
    }
}