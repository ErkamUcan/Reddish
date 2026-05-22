using Reddish.Domain.Entities;
using Reddish.Application.DTOs.StudySession;

namespace Reddish.Application.Interfaces;

public interface IStudySessionRepository
{
    Task AddAsync(StudySession session);
    Task<List<StudySession>> GetByUserIdAsync(Guid userId);
    Task<StudySession?> GetByIdAsync(Guid id);
    void Remove(StudySession session);
    Task SaveChangesAsync();
    Task<List<StudySession>> GetFilteredAsync(Guid userId, StudySessionQueryRequest query);
    Task<int> CountFilteredAsync(Guid userId, StudySessionQueryRequest query);
    Task<bool> HasActiveSessionAsync(Guid userId);
    Task<StudySession?> GetActiveSessionAsync(Guid userId);
    Task<bool> HasSessionOnDateAsync(Guid userId, DateTime date);

}