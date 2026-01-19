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
    public class EquipamentoRepository : IEquipamentoRepository
    {
            private readonly AppDbContext _context;

            public EquipamentoRepository(AppDbContext context)
            {
                _context = context;
            }

            public async Task<List<Equipamento>> GetAllAsync()
            {
                return await _context.Equipamentos
                            .AsNoTracking()
                            .ToListAsync();
            }

            public async Task<Equipamento?> GetByIdAsync(Guid id)
            {
                return await _context.Equipamentos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == id);
            }

            public async Task<Equipamento> AddAsync(Equipamento equipamento)
            {
                equipamento.Id = Guid.NewGuid();


                _context.Equipamentos.Add(equipamento);
                await _context.SaveChangesAsync();
                return equipamento;
            }

            public async Task<Equipamento> UpdateAsync(Equipamento equipamento)
            {
                _context.Equipamentos.Update(equipamento);
                await _context.SaveChangesAsync();
                return equipamento;
            }


            public async Task<bool> DeleteAsync(Guid id)
            {
                var equipamento = await _context.Equipamentos.FindAsync(id);
                if (equipamento == null)
                    return false;

                _context.Equipamentos.Remove(equipamento);
                await _context.SaveChangesAsync();
                return true;
            }
        }
}
