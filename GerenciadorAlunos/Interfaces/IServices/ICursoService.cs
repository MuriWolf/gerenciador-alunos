using GerenciadorAlunos.Dto;
using GerenciadorAlunos.Models;

namespace GerenciadorAlunos.Interfaces.IServices;

public interface ICursoService
{
    public List<Curso> ListCursos();
    public Curso? GetCursoById(Guid id);
    public void CreateCurso(CreateCurso curso);
    public void UpdateCurso(Guid id, CreateCurso curso);
    public void DeleteCurso(Guid id);
}