using GerenciadorAlunos.Dto;
using GerenciadorAlunos.Interfaces.IRepositories;
using GerenciadorAlunos.Interfaces.IServices;
using GerenciadorAlunos.Models;

namespace GerenciadorAlunos.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _repository;

        public CursoService(ICursoRepository repository)
        {
            _repository = repository;
        }

        public void CreateCurso(CreateCurso cursoDto)
        {
            if (cursoDto.Name is null || cursoDto.Name == "")
            {
                throw new ArgumentException("Nome de curso não pode ser vazio!");
            }

            Curso curso = new()
            {
                Id = Guid.NewGuid(),
                Name = cursoDto.Name
            };

            _repository.CreateCurso(curso);
        }

        public void DeleteCurso(Guid id)
        {
            _repository.DeleteCurso(id);
        }

        public Curso? GetCursoById(Guid id)
        {
            return _repository?.GetCursoById(id);
        }

        public List<Curso> ListCursos()
        {
            return _repository.ListCursos();
        }

        public void UpdateCurso(Guid id, CreateCurso cursoDto)
        {
            Curso curso = new()
            {
                Id = id,
                Name = cursoDto.Name
            };

            _repository.UpdateCurso(curso);
        }
    }
}
