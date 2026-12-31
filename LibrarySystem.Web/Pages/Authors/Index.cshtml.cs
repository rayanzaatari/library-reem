using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Authors;


[Authorize]
public sealed class IndexModel(IAuthorService authorService) : PageModel
{
    public IReadOnlyList<AuthorDto> Authors { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Authors = await authorService.GetAllAsync(cancellationToken);
    }
}
