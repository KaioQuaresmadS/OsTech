using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using OsTech.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OsTech.Domain.Entities
{
    public class OrdemServico
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid ClienteId { get; set; }          // <- Guid
        public Guid EquipamentoId { get; set; }      // <- Guid

        public string DescricaoProblema { get; set; } = string.Empty;
        public string? Diagnostico { get; set; }
        public decimal? ValorServico { get; set; }
        public StatusOrdemServico Status { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }


        // Navegações

        [JsonIgnore]              // não aparece no JSON
        [ValidateNever]           // ASP.NET não valida esse campo
        public Cliente? Cliente { get; set; }
        
        [JsonIgnore]
        [ValidateNever]           // ASP.NET não valida esse campo
        public Equipamento? Equipamento { get; set; }
    }
}
