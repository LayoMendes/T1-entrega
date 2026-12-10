using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers;

public class TutoresController : Controller
{
    private readonly ITutorService _service;

    public TutoresController(ITutorService service)
    {
        _service = service;
    }

    // GET: /Tutores
    public async Task<IActionResult> Index()
    {
        var tutores = await _service.ListarAsync();
        return View(tutores);
    }

    // GET: /Tutores/Create
    public IActionResult Create() => View(new TutorViewModel());

    // POST: /Tutores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TutorViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _service.CriarAsync(vm.ToEntity());
            TempData["Sucesso"] = "Tutor cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    // GET: /Tutores/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var tutor = await _service.ObterAsync(id);
        if (tutor is null) return NotFound();
        return View(TutorViewModel.FromEntity(tutor));
    }

    // POST: /Tutores/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TutorViewModel vm)
    {
        if (id != vm.Id) return BadRequest();
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _service.AtualizarAsync(id, vm.ToEntity());
            TempData["Sucesso"] = "Tutor atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    // GET: /Tutores/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var tutor = await _service.ObterAsync(id);
        if (tutor is null) return NotFound();
        return View(tutor);
    }

    // POST: /Tutores/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Tutor excluído com sucesso.";
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
