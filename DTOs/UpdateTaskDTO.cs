namespace TaskApi.DTOs
{
    public class UpdateTaskDTO
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsCompleted { get; set; }
    }
}

// DTO é um objeto usado para transferir dados entre camadas da aplicação — normalmente entre:

// Controller ⇄ Service ⇄ Banco de Dados

// API ⇄ Front-end

// API ⇄ API

// Ela existe para NÃO expor diretamente o seu modelo da base de dados. É aqui que eu determino que dados o usuário vai enviar.