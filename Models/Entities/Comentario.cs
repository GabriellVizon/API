namespace API.Models.Entities
{
    public class Comentario
    {
        public Guid Id { get; set; }
        public string Conteudo { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set;} = DateTime.UtcNow;
        // fk(chave estrangeira)
        // 1 Tarefa pode ter N Comentários
        public Guid TarefaId {get; set;}
        public Tarefa? Tarefa { get;set;}

        // 1 Usuário pode ter N Comentários
        public Guid UsuarioId {get; set;}
        public Usuario? Usuario { get;set;}
    }
}