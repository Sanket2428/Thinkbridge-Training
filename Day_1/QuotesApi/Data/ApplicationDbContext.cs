using Microsoft.EntityFrameworkCore;
using QuotesApi.Models;

namespace QuotesApi.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
	: DbContext(options)
{
	public DbSet<Quote> Quotes => Set<Quote>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Quote>(entity =>
		{
			entity.HasKey(quote => quote.Id);
			entity.Property(quote => quote.Author).HasMaxLength(100).IsRequired();
			entity.Property(quote => quote.Text).HasMaxLength(2000).IsRequired();
		});
	}
}
