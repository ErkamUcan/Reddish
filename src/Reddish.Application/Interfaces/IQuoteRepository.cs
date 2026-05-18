using Reddish.Domain.Entities;

namespace Reddish.Application.Interfaces;

public interface IQuoteRepository
{
    Task<List<Quote>> GetAllAsync();
}