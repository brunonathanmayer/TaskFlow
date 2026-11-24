using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace TaskFlow.Models
{
    public class Tarefa
    {
        public const int TamanhoMaximoTitulo = 150;
        public const int TamanhoMaximoDescricao = 1000;

        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        [ValidateNever]
        public string Descricao { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public bool Concluida { get; set; } = false;

        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        public void MarcarComoPendente()
        {
            Concluida = false;
        }
    }
}
