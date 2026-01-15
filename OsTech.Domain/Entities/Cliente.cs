using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace OsTech.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; } //PK
        public string Nome { get; set; }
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
