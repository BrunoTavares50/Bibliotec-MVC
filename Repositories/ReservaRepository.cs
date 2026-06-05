using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bibliotec_MVC.Contexts;
using Bibliotec_MVC.Interfaces;
using Bibliotec_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Bibliotec_MVC.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly BdDbContext _context;

        public ReservaRepository(BdDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reserva>> BuscarReservaPorUsuarioId(int usuarioId)
        {
            return await _context.Reserva.Include(r => r.Livro).Include(r => r.Aluno).Where(r => r.AlunoId == usuarioId).OrderBy(r => r.DataReserva).ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> BuscarReservasComDetalhes()
        {
            return await _context.Reserva.Include(r => r.Livro).Include(r => r.Aluno).OrderBy(r => r.DataReserva).ToListAsync();
        }
    }
}