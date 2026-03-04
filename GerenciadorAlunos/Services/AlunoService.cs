using GerenciadorAlunos.Dto;
using GerenciadorAlunos.Interfaces.IRepositories;
using GerenciadorAlunos.Interfaces.IServices;
using GerenciadorAlunos.Models;

namespace GerenciadorAlunos.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _repository;
    private readonly ICursoService _cursoService;

    public AlunoService(IAlunoRepository repository, ICursoService cursoService)
    {
        _repository = repository;
        _cursoService = cursoService;
    }
    
    public List<Aluno> ListAlunos()
    {
        return _repository.ListAlunos();
    }

    public Aluno? GetAlunoById(Guid id)
    {
        return _repository.GetAlunoById(id);
    }

    public void CreateAluno(CreateAluno alunoDto)
    { 
        if (alunoDto.FirstName is null || alunoDto.FirstName == "")
        {
            throw new ArgumentException("Nome de aluno não pode ser vazio!");
        }

        if (alunoDto.FirstName.Length > 50)
        {
            throw new ArgumentException("Nome de aluno não pode exceder 50 caracteres!");
        }

        if (!(alunoDto.Email.EndsWith("@faculdade.edu")))
        {
            throw new ArgumentException("Email do aluno deve terminar em \"@faculdade.edu\"!");
        }

        Aluno? alunoByEmail = _repository.GetAlunoByEmail(alunoDto.Email);

        if (alunoByEmail is not null) {
            throw new ArgumentException("Aluno com email informado já existe!");
        }

        Aluno aluno = new()
        {
            Id = Guid.NewGuid(),
            FirstName = alunoDto.FirstName,
            LastName = alunoDto.LastName,
            Email = alunoDto.Email
        };

        _repository.CreateAluno(aluno);
    }

    public void UpdateAluno(Guid id, CreateAluno alunoDto)
    {
        Aluno aluno = new()
        {
            Id = id,
            FirstName = alunoDto.FirstName,
            LastName = alunoDto.LastName,
            Email = alunoDto.Email
        };

        _repository.UpdateAluno(id, aluno);
    }

    public void DeleteAluno(Guid id)
    {
        _repository.DeleteAluno(id);
    }

    public void Matricular(Guid idAluno, Guid idCurso)
    {
        Aluno? aluno = _repository.GetAlunoById(idAluno);
        Curso? curso = _cursoService.GetCursoById(idCurso);

        if (curso is not null && aluno is not null)
        {
            if (!aluno.Cursos.Contains(curso.Id))
            {
                aluno.Cursos.Add(curso.Id);
                _repository.UpdateAluno(idAluno, aluno);
            }
            else
            {
                throw new ArgumentException("Aluno já está matriculado no curso com o ID informado");
            }
        }
        else {
            throw new ArgumentException("ID de aluno e/ou curso não estão presentes");
        }
    }
}