
using Microsoft.EntityFrameworkCore;
using TokumeiKikakuLab.Models;

namespace TokumeiKikakuLab.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Proposal> Proposals => Set<Proposal>();
}
