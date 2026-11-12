using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Pages
{
    public class IndexModel : PageModel
    {
        private readonly TaskFlowContext _context;

        public IndexModel(TaskFlowContext context)
        {
            _context = context;
        }

        public List<Tarefa> Tarefas { get; set; } = new();

        public async Task OnGetAsync()
        {
            Tarefas = await _context.Tarefas
                .AsNoTracking()
                .OrderByDescending(t => t.DataCriacao)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAlterarStatusAsync(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
            {
                return NotFound();
            }

            if (tarefa.Concluida)
            {
                tarefa.MarcarComoPendente();
            }
            else
            {
                tarefa.MarcarComoConcluida();
            }

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
            {
                return NotFound();
            }

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

    }
}