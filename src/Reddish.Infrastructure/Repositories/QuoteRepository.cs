using Microsoft.EntityFrameworkCore;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Infrastructure.Persistence;

namespace Reddish.Infrastructure.Repositories;

public class QuoteRepository : IQuoteRepository
{
    private readonly AppDbContext _context;

    public QuoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Quote>> GetAllAsync()
    {
        return await _context.Quotes.ToListAsync();
    }
}