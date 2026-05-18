using Reddish.Domain.Entities;

namespace Reddish.Infrastructure.Persistence.Seed;

public static class QuoteSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Quotes.Any())
            return;

        var quotes = new List<Quote>
        {
            new()
            {
                Text = "Discipline is choosing between what you want now and what you want most.",
                Author = "Abraham Lincoln"
            },

            new()
            {
                Text = "Small progress is still progress.",
                Author = "Anonymous"
            },

            new()
            {
                Text = "You do not rise to the level of your goals. You fall to the level of your systems.",
                Author = "James Clear"
            },

            new()
            {
                Text = "Focus on being productive instead of busy.",
                Author = "Tim Ferriss"
            },

            new()
            {
                Text = "Success is the sum of small efforts repeated daily.",
                Author = "Robert Collier"
            }
        };

        await context.Quotes.AddRangeAsync(quotes);

        await context.SaveChangesAsync();
    }
}