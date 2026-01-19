using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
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
    public class Equipamento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }

        public string Tipo { get; set; } = null!;   // notebook, desktop, etc.
        public string Marca { get; set; } = null!;
        public string Modelo { get; set; } = null!;
        public string? Observacoes { get; set; }

        //Navegações

        [JsonIgnore]              // não aparece no JSON
        [ValidateNever]           // ASP.NET não valida esse campo
        public Cliente Cliente { get; set; }

        [JsonIgnore]
        public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
    }
}
