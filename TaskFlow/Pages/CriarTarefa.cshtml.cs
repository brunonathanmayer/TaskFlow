
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Pages
{
    public class CriarTarefaModel : PageModel
    {
        private readonly TaskFlowContext _context;

        public CriarTarefaModel(TaskFlowContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Titulo { get; set; } = string.Empty;

        [BindProperty]
        public string? Descricao { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {

            if (string.IsNullOrWhiteSpace(Titulo))
            {
                ModelState.AddModelError(
                    "Titulo",
                    "O título é obrigatório."
                );
                return Page();
            }

            if (Titulo.Length > Tarefa.TamanhoMaximoTitulo)
            {
                ModelState.AddModelError(
                    "Titulo",
                    $"O título deve ter no máximo {Tarefa.TamanhoMaximoTitulo} caracteres."
                );
                return Page();
            }

            if (Descricao != null &&
                Descricao.Length > Tarefa.TamanhoMaximoDescricao)
            {
                ModelState.AddModelError(
                    "Descricao",
                    $"A descrição deve ter no máximo {Tarefa.TamanhoMaximoDescricao} caracteres."
                );
                return Page();
            }

            var tarefa = new Tarefa
            {
                Titulo = Titulo,
                Descricao = Descricao ?? string.Empty
            };

            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
