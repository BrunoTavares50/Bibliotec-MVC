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
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly BdDbContext _context;

        public UsuarioRepository(BdDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorEmailSenha(string email, string senha)
        {
            return await _context.Usuario.FirstOrDefaultAsync(u => u.Email == email && u.Senha == senha);
        }
    }
}