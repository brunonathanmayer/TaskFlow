
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Pages
{
    public class EditarTarefaModel : PageModel
    {
        private readonly TaskFlowContext _context;

        public EditarTarefaModel(TaskFlowContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Tarefa Tarefa { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
            {
                return NotFound();
            }

            Tarefa = tarefa;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {

            if (string.IsNullOrWhiteSpace(Tarefa.Titulo))
            {
                ModelState.AddModelError(
                    "Tarefa.Titulo",
                    "O título é obrigatório."
                );

                return Page();
            }

            if (Tarefa.Titulo.Length > TaskFlow.Models.Tarefa.TamanhoMaximoTitulo)
            {
                ModelState.AddModelError(
                    "Tarefa.Titulo",
                    $"O título deve ter no máximo {TaskFlow.Models.Tarefa.TamanhoMaximoTitulo} caracteres."
                );

                return Page();
            }

            if (Tarefa.Descricao != null &&
                Tarefa.Descricao.Length > TaskFlow.Models.Tarefa.TamanhoMaximoDescricao)
            {
                ModelState.AddModelError(
                    "Tarefa.Descricao",
                    $"A descrição deve ter no máximo {TaskFlow.Models.Tarefa.TamanhoMaximoDescricao} caracteres."
                );

                return Page();
            }

            var tarefaExistente =
                await _context.Tarefas.FindAsync(Tarefa.Id);

            if (tarefaExistente == null)
            {
                return NotFound();
            }

            tarefaExistente.Titulo = Tarefa.Titulo;
            tarefaExistente.Descricao =
                Tarefa.Descricao ?? string.Empty;

            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
