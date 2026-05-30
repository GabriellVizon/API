using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.Entities
{
    public class Tarefa
    {
        // Diferença de Guid e Int
        // Int tem 4 bytes
        // Guid tem 16 bytes
        // Int, cria números inteiros para cada Id tarefa. Ex: Id=1, Id=2
        // Guid, cria uma sequência hexadecimal(aleatória) Id tarefa. Ex: Id=12f39568-58427kjc-69982-75482, ... e etc
        public Guid Id { get; set;}
        public string Titulo { get; set;} = string.Empty;
        public string? Descricao { get; set;} = string.Empty;
        public bool Concluida {get; set; } = false;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadaEm { get; set; } = DateTime.UtcNow;
        // Relacionamento com Usuário
        // 1 Tarefa pertence a um só usuário
        // EX: Gabriel ira executar algo(tarefa)
        public Guid UsuarioId { get; set;}
        public Usuario? Usuario { get; set;}
        // Relacionamento N(Muitos)
        //Ex: Corrigir Front
        // Refatorar Login e etc
        public ICollection<Comentario>? Comentarios {get; set;}  
    }
}