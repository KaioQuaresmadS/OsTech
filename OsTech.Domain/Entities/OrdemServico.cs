using OsTech.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsTech.Domain.Entities
{
    public class OrdemServico
    {

        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int EquipamentoId { get; set; }
        public string DescricaoProblema { get; set; } = null!;
        public string? Diagnostico { get; set; }
        public decimal? ValorServico { get; set; }
        public StatusOrdemServico Status { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }


        // Navegações

        [JsonIgnore]
        public Cliente Cliente { get; set; } = null!;
        [JsonIgnore]
        public Equipamento Equipamento { get; set; } = null!;
    }
}
