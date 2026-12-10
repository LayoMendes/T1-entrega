using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AnimaisController : ControllerBase
{
    private readonly IAnimalService _service;

    public AnimaisController(IAnimalService service)
    {
        _service = service;
    }

    // GET api/animais
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var animais = await _service.ListarAsync();
        return Ok(animais.Select(AnimalResponse.FromEntity));
    }

    // GET api/animais/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var animal = await _service.ObterAsync(id);
        if (animal == null)
            return NotFound(new { mensagem = "Animal não encontrado." });

        return Ok(AnimalResponse.FromEntity(animal));
    }

    // POST api/animais
    [HttpPost]
    public async Task<IActionResult> Post(AnimalRequest request)
    {
        try
        {
            var animal = await _service.CriarAsync(request.ToEntity());
            return CreatedAtAction(nameof(GetById), new { id = animal.Id }, AnimalResponse.FromEntity(animal));
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // PUT api/animais/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, AnimalRequest request)
    {
        try
        {
            var animal = await _service.AtualizarAsync(id, request.ToEntity());
            return Ok(AnimalResponse.FromEntity(animal));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // DELETE api/animais/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }
}
