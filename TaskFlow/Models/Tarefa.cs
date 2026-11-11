
namespace TaskFlow.Models
{
    public class Tarefa
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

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
