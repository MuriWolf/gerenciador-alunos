using GerenciadorAlunos.Models;

namespace GerenciadorAlunos.Interfaces.IRepositories;

public interface IAlunoRepository
{
    public List<Aluno> ListAlunos();
    public Aluno? GetAlunoById(Guid id);
    public Aluno? GetAlunoByEmail(string email);
    public void CreateAluno(Aluno aluno);
    public void UpdateAluno(Guid id, Aluno aluno);
    public void DeleteAluno(Guid id);
}