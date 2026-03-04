using GerenciadorAlunos.Dto;
using GerenciadorAlunos.Models;

namespace GerenciadorAlunos.Interfaces.IServices;

public interface IAlunoService
{
    public List<Aluno> ListAlunos();
    public Aluno? GetAlunoById(Guid id);
    public void CreateAluno(CreateAluno aluno);
    public void UpdateAluno(Guid id, CreateAluno aluno);
    public void Matricular(Guid idAluno, Guid idCurso);
    public void DeleteAluno(Guid id);
}