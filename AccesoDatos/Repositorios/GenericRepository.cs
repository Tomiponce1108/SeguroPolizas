using AccesoDatos.Data;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositorios
{
    public class GenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;

        public GenericRepository()
        {
            _context = new ApplicationDbContext();
        }

        public void Agregar(T entidad)
        {
            _context.Set<T>().Add(entidad);
            _context.SaveChanges();
        }

        public List<T> ObtenerTodos()
        {
            return _context.Set<T>().ToList();
        }

        public int Cantidad()
        {
            return _context.Set<T>().Count();
        }

        public bool Existen()
        {
            return _context.Set<T>().Any();
        }
    }
}
