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
    public class LivroRepository : ILivroRepository
    {
        private readonly BdDbContext _context;

        public LivroRepository(BdDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Livro>> BuscarLivrosAsync()
        {
            return await _context.Livro.Include(l => l.LivroCategorias).ThenInclude(lc => lc.Categoria).ToListAsync();
        }
    }
}