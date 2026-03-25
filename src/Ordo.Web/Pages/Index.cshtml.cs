using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordo.Core.Models;
using Ordo.Core.Services;

namespace Ordo.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ITodoService _todoService;

    public IndexModel(ITodoService todoService)
    {
        _todoService = todoService;
    }

    public IReadOnlyList<TodoItem> Todos { get; private set; } = [];

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Due date is required.")]
    public DateOnly? DueDate { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadTodosAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAddAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadTodosAsync(cancellationToken);
            return Page();
        }

        try
        {
            await _todoService.AddAsync(Title, DueDate!.Value, cancellationToken);
            return RedirectToPage();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Title), ex.Message);
            await LoadTodosAsync(cancellationToken);
            return Page();
        }
    }

    public async Task<IActionResult> OnPostToggleAsync(Guid id, CancellationToken cancellationToken)
    {
        await _todoService.ToggleCompletedAsync(id, cancellationToken);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await _todoService.DeleteAsync(id, cancellationToken);
        return RedirectToPage();
    }

    private async Task LoadTodosAsync(CancellationToken cancellationToken)
    {
        Todos = await _todoService.GetAllAsync(cancellationToken);
    }
}
