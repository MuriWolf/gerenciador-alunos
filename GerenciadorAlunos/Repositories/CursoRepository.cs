using GerenciadorAlunos.Data;
using GerenciadorAlunos.Interfaces.IRepositories;
using GerenciadorAlunos.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace GerenciadorAlunos.Repositories;

public class CursoRepository : ICursoRepository
{
    protected readonly Context _context;

    public CursoRepository(Context context)
    {
        _context = context;
    }

    public List<Curso> ListCursos()
    {
        return [.. _context.Cursos];
    }

    public Curso? GetCursoById(Guid id)
    {
        return _context.Cursos
                    .Where(C => C.Id == id)
                    .FirstOrDefault();
    }

    public void CreateCurso(Curso curso)
    {
        _context.Add(curso);
        _context.SaveChanges();
    }

    public void UpdateCurso(Curso curso)
    {
        _context.Update(curso);
        _context.SaveChanges();
    }

    public void DeleteCurso(Guid id)
    {
        _context.Cursos
            .Where(c => c.Id == id)
            .ExecuteDelete();

        _context.SaveChanges();
    }
}
