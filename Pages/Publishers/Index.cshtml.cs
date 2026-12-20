using Bagacean_Paul_Mihai_Lab2.Data;
using Bagacean_Paul_Mihai_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab2.Pages.Publishers;

public class IndexModel(LibraryContext db) : PageModel
{
    public List<Publisher> Items { get; set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Publisher.AsNoTracking();
        Items = await query.OrderBy(x => x.PublisherName).ToListAsync();
    }
}
