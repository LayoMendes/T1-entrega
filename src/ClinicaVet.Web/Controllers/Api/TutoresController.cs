using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class TutoresController : ControllerBase
{
    private readonly ITutorService _service;

    public TutoresController(ITutorService service)
    {
        _service = service;
    }

    // GET api/tutores
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tutores = await _service.ListarAsync();
        return Ok(tutores.Select(TutorResponse.FromEntity));
    }

    // GET api/tutores/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tutor = await _service.ObterAsync(id);
        if (tutor == null)
            return NotFound(new { mensagem = "Tutor não encontrado." });

        return Ok(TutorResponse.FromEntity(tutor));
    }

    // POST api/tutores
    [HttpPost]
    public async Task<IActionResult> Post(TutorRequest request)
    {
        try
        {
            var tutor = await _service.CriarAsync(request.ToEntity());
            return CreatedAtAction(nameof(GetById), new { id = tutor.Id }, TutorResponse.FromEntity(tutor));
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // PUT api/tutores/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, TutorRequest request)
    {
        try
        {
            var tutor = await _service.AtualizarAsync(id, request.ToEntity());
            return Ok(TutorResponse.FromEntity(tutor));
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

    // DELETE api/tutores/5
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
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
