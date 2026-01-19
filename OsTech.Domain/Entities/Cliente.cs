using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsTech.Domain.Entities
{
    public class Cliente
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Guid gerado pela aplicação
        public Guid Id { get; set; } //PK
        public string Nome { get; set; } = string.Empty;
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Endereco { get; set; }

        //Navegação
        [JsonIgnore]
        public ICollection<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();

        [JsonIgnore]
        public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
    }
}
