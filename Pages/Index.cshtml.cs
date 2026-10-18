
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TokumeiKikakuLab.Data;
using TokumeiKikakuLab.Models;

namespace TokumeiKikakuLab.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<Proposal> Proposals { get; private set; } = new();

    [BindProperty]
    [Required(ErrorMessage = "企画名を入力してください。")]
    [StringLength(100, ErrorMessage = "企画名は100文字以内で入力してください。")]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "企画の概要を入力してください。")]
    [StringLength(2000, ErrorMessage = "概要は2000文字以内で入力してください。")]
    public string Summary { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
        await LoadProposalsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Title = Title?.Trim() ?? string.Empty;
        Summary = Summary?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            await LoadProposalsAsync();
            return Page();
        }

        var proposal = new Proposal
        {
            Title = Title,
            Summary = Summary,
            Category = "その他",
            Status = "アイデア段階",
            CreatedAt = DateTime.Now
        };

        _db.Proposals.Add(proposal);
        await _db.SaveChangesAsync();

        return RedirectToPage();
    }

    private async Task LoadProposalsAsync()
    {
        Proposals = await _db.Proposals
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
