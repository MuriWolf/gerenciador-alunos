using GerenciadorAlunos.Dto;
using GerenciadorAlunos.Interfaces.IServices;
using GerenciadorAlunos.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorAlunos.Controllers;

[ApiController] 
[Route("[controller]")]
public class AlunoController : ControllerBase
{
    private readonly IAlunoService _service; 
    
    public AlunoController(IAlunoService service)
    {
        _service = service;
    }

    [HttpGet("listAll")]
    public IActionResult List()
    {
        try
        {
            IEnumerable<Aluno> alunos = _service.ListAlunos();
            return Ok(alunos);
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
            Aluno? aluno = _service.GetAlunoById(id);

            return Ok(aluno);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }        
    }

    [HttpPost]
    public IActionResult Post(CreateAluno aluno)
    {
        try
        {
            _service.CreateAluno(aluno);

            return Created();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Put([FromRoute] Guid id, CreateAluno aluno)
    {
        try
        {
            _service.UpdateAluno(id, aluno);

            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPost("matricular/{alunoId}/{cursoId}")]
    public IActionResult Put([FromRoute] Guid alunoId, [FromRoute] Guid cursoId)
    {
        try
        {
            _service.Matricular(alunoId, cursoId);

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
            _service.DeleteAluno(id);

            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}