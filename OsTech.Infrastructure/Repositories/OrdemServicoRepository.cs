using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OsTech.Domain.Entities;
using OsTech.Domain.Interfaces.Repositories;
using OsTech.Infrastructure.Persistence;

namespace OsTech.Infrastructure.Repositories
{
    public class OrdemServicoRepository : IOrdemServicoRepository
    {
        private readonly AppDbContext _context;

        public OrdemServicoRepository(AppDbContext context) 
        { 
            _context = context;
        }

        public async Task<List<OrdemServico>> GetAllAsync()
        {
            return await _context.OrdemServico
                         .AsNoTracking()
                         .ToListAsync();
        }

        public async Task<OrdemServico?> GetByIdAsync(Guid id)
        {
            return await _context.OrdemServico
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<OrdemServico> AddAsync(OrdemServico ordemServico)
        {
            ordemServico.Id = Guid.NewGuid();

            _context.OrdemServico.Add(ordemServico);
            await _context.SaveChangesAsync();
            return ordemServico;
        }

        public async Task<OrdemServico> UpdatedAsync(OrdemServico ordemServico)
        {
            _context.OrdemServico.Update(ordemServico);
            await _context.SaveChangesAsync();
            return ordemServico;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var ordemServico = await _context.OrdemServico.FindAsync(id);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
