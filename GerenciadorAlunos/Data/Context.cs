using GerenciadorAlunos.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorAlunos.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }  
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
    }
}
