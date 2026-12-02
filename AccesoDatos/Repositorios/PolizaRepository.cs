using AccesoDatos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace AccesoDatos.Repositorios
{
    public class PolizaRepository : GenericRepository<Poliza>
    {
        public List<Poliza> ObtenerConCliente()
        {
            return _context.Poliza
                           .Include(p => p.Cliente)
                           .ToList();
        }

        // Mayor monto asegurado primero.
        // SQLite no ordena decimales en la consulta, por eso se ordena en memoria.
        public List<Poliza> ObtenerMayorMonto()
        {
            return _context.Poliza
                           .Include(p => p.Cliente)
                           .AsEnumerable()
                           .OrderByDescending(p => p.MontoAsegurado)
                           .ToList();
        }

        public List<Poliza> ObtenerOrdenadasPorNumero()
        {
            return _context.Poliza
                           .Include(p => p.Cliente)
                           .OrderBy(p => p.NumeroPoliza)
                           .ToList();
        }

        public bool ExisteNumero(int numeroPoliza)
        {
            return _context.Poliza.Any(p => p.NumeroPoliza == numeroPoliza);
        }
    }
}
