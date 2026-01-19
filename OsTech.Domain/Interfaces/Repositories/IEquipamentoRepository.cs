using OsTech.Domain.Entities;

public interface IEquipamentoRepository{

    Task<List<Equipamento>> GetAllAsync();
    Task<Equipamento?> GetByIdAsync(Guid Id);
    Task<Equipamento> AddAsync(Equipamento equipamento);
    Task<Equipamento> UpdateAsync(Equipamento equipamento);
    Task<bool> DeleteAsync(Guid Id);
}