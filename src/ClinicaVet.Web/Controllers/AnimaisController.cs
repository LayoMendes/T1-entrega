using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicaVet.Web.Controllers;

public class AnimaisController : Controller
{
    private readonly IAnimalService _animalService;
    private readonly ITutorService _tutorService;

    public AnimaisController(IAnimalService animalService, ITutorService tutorService)
    {
        _animalService = animalService;
        _tutorService = tutorService;
    }

    // GET: /Animais
    public async Task<IActionResult> Index()
    {
        var animais = await _animalService.ListarAsync();
        return View(animais);
    }

    // GET: /Animais/Create
    public async Task<IActionResult> Create()
    {
        var vm = new AnimalViewModel();
        await CarregarTutoresAsync(vm);
        return View(vm);
    }

    // POST: /Animais/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AnimalViewModel vm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _animalService.CriarAsync(vm.ToEntity());
                TempData["Sucesso"] = "Animal cadastrado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarTutoresAsync(vm);
        return View(vm);
    }

    // GET: /Animais/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var animal = await _animalService.ObterAsync(id);
        if (animal is null) return NotFound();

        var vm = AnimalViewModel.FromEntity(animal);
        await CarregarTutoresAsync(vm);
        return View(vm);
    }

    // POST: /Animais/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AnimalViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                await _animalService.AtualizarAsync(id, vm.ToEntity());
                TempData["Sucesso"] = "Animal atualizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarTutoresAsync(vm);
        return View(vm);
    }

    // GET: /Animais/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var animal = await _animalService.ObterAsync(id);
        if (animal is null) return NotFound();
        return View(animal);
    }

    // POST: /Animais/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _animalService.ExcluirAsync(id);
            TempData["Sucesso"] = "Animal excluído com sucesso.";
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarTutoresAsync(AnimalViewModel vm)
    {
        var tutores = await _tutorService.ListarAsync();
        vm.Tutores = new SelectList(tutores, "Id", "Nome", vm.TutorId);
    }
}
