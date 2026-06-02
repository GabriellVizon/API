using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Models.Entities;

namespace API.Models.DTOs.TarefaDto;

public static class TarefaMapper
{
    public static TarefaResponseDto ToResponse(this Tarefa t) => new()
    {
        Id = t.Id,
        Titulo = t.Titulo,
        Descricao = t.Descricao,
        Concluida = t.Concluida,
        DataCriacao = t.DataCriacao,
        AtualizadaEm = t.AtualizadaEm
    };
    public static Tarefa ToEntity(this TarefaCreateDto dto, Guid usuarioId) => new()

    {

        Id = Guid.NewGuid(),

        Titulo = dto.Titulo.Trim(),

        Descricao = dto.Descricao?.Trim(),

        UsuarioId = usuarioId,

        DataCriacao = DateTime.UtcNow

    };
}