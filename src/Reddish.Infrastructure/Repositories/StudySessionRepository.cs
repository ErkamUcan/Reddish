using Microsoft.EntityFrameworkCore;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Infrastructure.Persistence;
using Reddish.Application.DTOs.StudySession;


namespace Reddish.Infrastructure.Repositories;

public class StudySessionRepository : IStudySessionRepository
{
    private readonly AppDbContext _context;

    public StudySessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(StudySession session)
    {
        await _context.StudySessions.AddAsync(session);
    }

    public async Task<List<StudySession>> GetByUserIdAsync(Guid userId)
    {
        return await _context.StudySessions
            .Include(s => s.Category)
            .Include(s => s.TaskItem)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<StudySession>> GetFilteredAsync(Guid userId, StudySessionQueryRequest query)
    {
        return await ApplyFilters(userId, query)
            .OrderByDescending(s => s.StartedAtUtc)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
    }

    public async Task<int> CountFilteredAsync(Guid userId, StudySessionQueryRequest query)
    {
        return await ApplyFilters(userId, query).CountAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<StudySession?> GetByIdAsync(Guid id)
    {
        return await _context.StudySessions
            .Include(s => s.Category)
            .Include(s => s.TaskItem)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public void Remove(StudySession session)
    {
        _context.StudySessions.Remove(session);
    }


    private IQueryable<StudySession> ApplyFilters(Guid userId, StudySessionQueryRequest query)
    {
        var sessions = _context.StudySessions
            .Include(s => s.Category)
            .Include(s => s.TaskItem)
            .Where(s => s.UserId == userId);

        if (query.CategoryId.HasValue)
            sessions = sessions.Where(s => s.CategoryId == query.CategoryId.Value);

        if (query.From.HasValue)
            sessions = sessions.Where(s => s.StartedAtUtc >= query.From.Value);

        if (query.To.HasValue)
            sessions = sessions.Where(s => s.StartedAtUtc <= query.To.Value);

        return sessions;
    }

    public async Task<bool> HasActiveSessionAsync(Guid userId)
    {
        return await _context.StudySessions
            .AnyAsync(s => s.UserId == userId && s.EndedAtUtc == null);
    }

    public async Task<StudySession?> GetActiveSessionAsync(Guid userId)
    {
        return await _context.StudySessions
            .Include(s => s.Category)
            .Include(s => s.TaskItem)
            .FirstOrDefaultAsync(s =>
                s.UserId == userId &&
                s.EndedAtUtc == null);
    }

    public async Task<bool> HasSessionOnDateAsync(Guid userId, DateTime date)
    {
        var dayStart = date.Date;
        var dayEnd = dayStart.AddDays(1);

        return await _context.StudySessions
            .AnyAsync(s =>
                s.UserId == userId &&
                s.StartedAtUtc >= dayStart &&
                s.StartedAtUtc < dayEnd);
    }


}