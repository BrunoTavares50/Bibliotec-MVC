using Bibliotec_MVC.Models;

namespace Bibliotec_MVC.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<Reserva>> BuscarReservasAsync();

        Task<IEnumerable<Reserva>> BuscarReservasPorUsuarioAsync(int alunoId);
    }
}