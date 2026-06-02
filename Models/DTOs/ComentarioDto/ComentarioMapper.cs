using API.Models.Entities;

namespace API.Models.DTOs.ComentarioDto;

    public static class ComentarioMapper
    {
            public static ComentarioResponseDto ToResponse(this Comentario c) => new()
            {
                id = c.Id,
                Conteudo = c.Conteudo,
                CriadoEm = c.CriadoEm,
                TarefaId = c.TarefaId,
                UsuarioId = c.UsuarioId
            };

            public static Comentario ToEntity(this ComentarioCreateDTO dto) => new()
            {
                Id = Guid.NewGuid(),
                Conteudo = dto.Conteudo.Trim() // Digite o seu nome: "  Rafael Altieris  "
            };
    }
