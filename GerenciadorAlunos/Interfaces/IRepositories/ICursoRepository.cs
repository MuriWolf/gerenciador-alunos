using GerenciadorAlunos.Models;
using System;

namespace GerenciadorAlunos.Interfaces.IRepositories;

public interface ICursoRepository
{
    public List<Curso> ListCursos();
    public Curso? GetCursoById(Guid id);
    public void CreateCurso(Curso curso);
    public void UpdateCurso(Curso curso);
    public void DeleteCurso(Guid id);
}