using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.DTOs.TarefaDto
{
    public class TarefaResponseDto
    {
        public Guid Id { get; set;}
        public string Titulo { get; set;}
        public string? Descricao { get; set;} = string.Empty;
        public bool Concluida {get; set; } = false;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadaEm { get; set; } = DateTime.UtcNow;

        public Guid UsuarioId { get; set; }
    }
}