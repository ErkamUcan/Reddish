using Reddish.Application.Common.Exceptions;
using Reddish.Application.DTOs.Quotes;
using Reddish.Application.Interfaces;

namespace Reddish.Application.Services;

public class QuoteService
{
    private readonly IQuoteRepository _quoteRepository;

    public QuoteService(IQuoteRepository quoteRepository)
    {
        _quoteRepository = quoteRepository;
    }

    public async Task<QuoteResponse> GetRandomAsync()
    {
        var quotes = await _quoteRepository.GetAllAsync();

        if (quotes.Count == 0)
            throw new NotFoundException("No quotes found");

        var quote = quotes[Random.Shared.Next(quotes.Count)];

        return new QuoteResponse
        {
            Text = quote.Text,
            Author = quote.Author
        };
    }
}