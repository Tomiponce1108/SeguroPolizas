using AccesoDatos.Entidades;

namespace AccesoDatos.Repositorios
{
    public class ClienteRepository : GenericRepository<Cliente>
    {
        public Cliente? ObtenerPorId(int id)
        {
            return _context.Cliente.FirstOrDefault(c => c.Id == id);
        }

        public bool ExisteDni(string dni)
        {
            return _context.Cliente.Any(c => c.Dni == dni);
        }
    }
}
