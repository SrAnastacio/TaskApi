// DTOs/MarkAsCompleteDTO.cs

namespace TaskApi.DTOs
{
    // Este DTO é usado especificamente para o endpoint PATCH
    // para atualizar apenas o status de conclusão de uma tarefa.
    public class MarkAsCompleteDTO
    {
        public bool IsCompleted { get; set; } 
    }
}