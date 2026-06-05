using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bibliotec_MVC.Models;

namespace Bibliotec_MVC.Interfaces
{
    public interface IReservaRepository
    {
        Task<IEnumerable<Reserva>> BuscarReservasComDetalhes();

        Task<IEnumerable<Reserva>> BuscarReservaPorUsuarioId(int usuarioId);
    }
}