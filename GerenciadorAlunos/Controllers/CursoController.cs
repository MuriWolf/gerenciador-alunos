using GerenciadorAlunos.Dto;
using GerenciadorAlunos.Interfaces.IServices;
using GerenciadorAlunos.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorAlunos.Controllers;    

[ApiController]
[Route("[controller]")] 
public class CursoController : ControllerBase
{
    private readonly ICursoService _service;

    public CursoController(ICursoService service)
    {
        _service = service;
    }

    [HttpGet("listAll")]
    public IActionResult List()
    {
        try
        {
            IEnumerable<Curso> cursos = _service.ListCursos();
            return Ok(cursos);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("{id}")]
    public IActionResult Get([FromRoute] Guid id)
    {
        try
        {
            Curso curso = _service.GetCursoById(id);

            return Ok(curso);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPost]
    public IActionResult Post(CreateCurso curso)
    {
        try
        {
            _service.CreateCurso(curso);

            return Created();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Put([FromRoute] Guid id, CreateCurso curso)
    {
        try
        {
            _service.UpdateCurso(id, curso);

            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] Guid id)
    {
        try
        {
            _service.DeleteCurso(id);

            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}