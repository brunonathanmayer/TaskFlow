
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
                ModelState.AddModelError("Titulo", "O título é obrigatório.");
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
