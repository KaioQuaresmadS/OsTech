using OsTech.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OsTech.Domain.Interfaces.Repositories
{
    public interface IOrdemServicoRepository
    {
        Task<List<OrdemServico>> GetAllAsync();
        Task<OrdemServico> GetByIdAsync(Guid Id);
        Task<OrdemServico> AddAsync(OrdemServico ordemServico);
        Task<OrdemServico> UpdateAsync(OrdemServico ordemServico);
        Task<bool> DeleteAsync(Guid id);
    }
}
