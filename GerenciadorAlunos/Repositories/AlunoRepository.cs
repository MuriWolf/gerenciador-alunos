using GerenciadorAlunos.Data;
using GerenciadorAlunos.Interfaces.IRepositories;
using GerenciadorAlunos.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorAlunos.Repositories;

public class AlunoRepository : IAlunoRepository
{
    protected readonly Context _context;

    public AlunoRepository(Context context)
    {
        _context = context;
    }

    public List<Aluno> alunos = [];

    public List<Aluno> ListAlunos()
    {
        return [.. _context.Alunos];
    }

    public Aluno? GetAlunoByEmail(string email)
    {
        return _context.Alunos
            .Where(a => a.Email == email)
            .FirstOrDefault();
    }

    public Aluno? GetAlunoById(Guid id)
    {
        return _context.Alunos
            .Where(a => a.Id == id)
            .FirstOrDefault();
    }

    public void CreateAluno(Aluno aluno)
    {
        _context.Alunos.Add(aluno);
        _context.SaveChanges();
    }

    public void UpdateAluno(Guid id, Aluno aluno)
    {
        _context.Update(aluno);
        _context.SaveChanges();
    }

    public void DeleteAluno(Guid id)
    {
        _context.Alunos
            .Where(a => a.Id != id)
            .ExecuteDelete();

        _context.SaveChanges();
    }
}