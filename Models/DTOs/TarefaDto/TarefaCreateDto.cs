using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.DTOs.TarefaDto
{
    public class TarefaCreateDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; } = string.Empty;
    }
}