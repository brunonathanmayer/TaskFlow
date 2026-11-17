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
        public string Filtro { get; set; } = "todas";


        public async Task OnGetAsync(string? filtro)
        {
            Filtro = filtro?.ToLowerInvariant() ?? "todas";

            var consulta = _context.Tarefas.AsNoTracking();

            if (Filtro == "pendentes")
            {
                consulta = consulta.Where(t => !t.Concluida);
            }
            else if (Filtro == "concluidas")
            {
                consulta = consulta.Where(t => t.Concluida);
            }
            else
            {
                Filtro = "todas";
            }

            Tarefas = await consulta
                .OrderByDescending(t => t.DataCriacao)
                .ToListAsync();
        }


        public async Task<IActionResult> OnPostAlterarStatusAsync(int id, string? filtro)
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

            return RedirectToPage(new { filtro });
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id, string? filtro)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
            {
                return NotFound();
            }

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();

            return RedirectToPage(new { filtro });
        }

    }
}