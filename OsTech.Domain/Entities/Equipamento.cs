using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsTech.Domain.Entities
{
    public class Equipamento
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public string Tipo { get; set; } = null!;   // notebook, desktop, etc.
        public string Marca { get; set; } = null!;
        public string Modelo { get; set; } = null!;
        public string? Observacoes { get; set; }

        //Navegações

        [JsonIgnore]
        public Cliente Cliente { get; set; } = null!;
        [JsonIgnore]
        public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
    }
}
