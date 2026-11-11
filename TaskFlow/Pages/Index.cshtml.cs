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
    }
}
