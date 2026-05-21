using Reddish.Application.Common.Exceptions;
using Reddish.Application.Common.Responses;
using Reddish.Application.DTOs.StudySession;
using Reddish.Application.Interfaces;
using Reddish.Domain.Entities;
using Reddish.Domain.Enums;

namespace Reddish.Application.Services;

public class StudySessionService
{
    private readonly IStudySessionRepository _studySessionRepository;
    private readonly ICategoryRepository _categoryRepository;

    public StudySessionService(
        IStudySessionRepository studySessionRepository,
        ICategoryRepository categoryRepository)
    {
        _studySessionRepository = studySessionRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<StudySessionResponse> CreateAsync(Guid userId, CreateStudySessionRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        if (category.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        if (request.EndedAtUtc <= request.StartedAtUtc)
            throw new BadRequestException("End time must be after start time");

        var duration = (int)(request.EndedAtUtc - request.StartedAtUtc).TotalMinutes;

        if (duration <= 0)
            throw new BadRequestException("Duration must be greater than zero");

        if (duration > 720)
            throw new BadRequestException("Study session cannot be longer than 12 hours");

        var session = new StudySession
        {
            UserId = userId,
            CategoryId = request.CategoryId,
            Title = request.Title,
            Mode = request.Mode,
            StartedAtUtc = request.StartedAtUtc,
            EndedAtUtc = request.EndedAtUtc,
            DurationInMinutes = duration,
            Status = SessionStatus.Completed,
            PausedAtUtc = null,
            Notes = request.Notes,
            PlannedDurationMinutes = request.PlannedDurationMinutes,
            TaskItemId = request.TaskItemId,
            TotalPausedMinutes = 0
        };

        await _studySessionRepository.AddAsync(session);
        await _studySessionRepository.SaveChangesAsync();

        session = await _studySessionRepository.GetByIdAsync(session.Id)
        ?? throw new NotFoundException("Study session not found");
        
        return MapToResponse(session);
    }

    public async Task<PagedResponse<StudySessionResponse>> GetAllAsync(
        Guid userId,
        StudySessionQueryRequest query)
    {
        if (query.Page <= 0)
            query.Page = 1;

        if (query.PageSize <= 0 || query.PageSize > 100)
            query.PageSize = 10;

        var sessions = await _studySessionRepository.GetFilteredAsync(userId, query);

        var totalCount = await _studySessionRepository.CountFilteredAsync(userId, query);

        return new PagedResponse<StudySessionResponse>
        {
            Items = sessions.Select(MapToResponse).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<StudySessionResponse> GetByIdAsync(Guid userId, Guid sessionId)
    {
        var session = await _studySessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException("Study session not found");

        if (session.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        return MapToResponse(session);
    }

    public async Task<StudySessionResponse?> GetActiveSessionAsync(Guid userId)
    {
        var session = await _studySessionRepository.GetActiveSessionAsync(userId);

        if (session == null)
            return null;

        return MapToResponse(session);
    }

    public async Task<StudySessionResponse> UpdateAsync(
        Guid userId,
        Guid sessionId,
        CreateStudySessionRequest request)
    {
        var session = await _studySessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException("Study session not found");

        if (session.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        if (category.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        if (request.EndedAtUtc <= request.StartedAtUtc)
            throw new BadRequestException("End time must be after start time");

        var duration = (int)(request.EndedAtUtc - request.StartedAtUtc).TotalMinutes;

        if (duration <= 0)
            throw new BadRequestException("Duration must be greater than zero");

        if (duration > 720)
            throw new BadRequestException("Study session cannot be longer than 12 hours");

        session.CategoryId = request.CategoryId;
        session.Title = request.Title;
        session.Mode = request.Mode;
        session.StartedAtUtc = request.StartedAtUtc;
        session.EndedAtUtc = request.EndedAtUtc;
        session.DurationInMinutes = duration;
        session.Status = SessionStatus.Completed;
        session.PausedAtUtc = null;
        session.Notes = request.Notes;
        session.TotalPausedMinutes = 0;

        await _studySessionRepository.SaveChangesAsync();

        return MapToResponse(session);
    }

    public async Task DeleteAsync(Guid userId, Guid sessionId)
    {
        var session = await _studySessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException("Study session not found");

        if (session.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        _studySessionRepository.Remove(session);

        await _studySessionRepository.SaveChangesAsync();
    }

    public async Task<StudySessionResponse> StartAsync(Guid userId, StartStudySessionRequest request)
    {
        var hasActiveSession = await _studySessionRepository.HasActiveSessionAsync(userId);

        if (hasActiveSession)
            throw new ConflictException("User already has an active study session");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new NotFoundException("Category not found");

        if (category.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        var session = new StudySession
        {
            UserId = userId,
            CategoryId = request.CategoryId,
            Title = request.Title,
            Mode = request.Mode,
            StartedAtUtc = DateTime.UtcNow,
            EndedAtUtc = null,
            DurationInMinutes = 0,
            Status = SessionStatus.Active,
            PausedAtUtc = null,
            Notes = request.Notes,
            PlannedDurationMinutes = request.PlannedDurationMinutes,
            TaskItemId = request.TaskItemId,
            TotalPausedMinutes = 0
        };

        await _studySessionRepository.AddAsync(session);
        await _studySessionRepository.SaveChangesAsync();

        session = await _studySessionRepository.GetByIdAsync(session.Id)
            ?? throw new NotFoundException("Study session not found");

        return MapToResponse(session);
    }

    public async Task<StudySessionResponse> PauseAsync(Guid userId, Guid sessionId)
    {
        var session = await _studySessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException("Study session not found");

        if (session.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        if (session.EndedAtUtc != null || session.Status == SessionStatus.Completed)
            throw new ConflictException("Completed sessions cannot be paused");

        if (session.Status != SessionStatus.Active)
            throw new ConflictException("Only active sessions can be paused");

        session.Status = SessionStatus.Paused;
        session.PausedAtUtc = DateTime.UtcNow;

        await _studySessionRepository.SaveChangesAsync();

        return MapToResponse(session);
    }

    public async Task<StudySessionResponse> ResumeAsync(Guid userId, Guid sessionId)
    {
        var session = await _studySessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException("Study session not found");

        if (session.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        if (session.EndedAtUtc != null || session.Status == SessionStatus.Completed)
            throw new ConflictException("Completed sessions cannot be resumed");

        if (session.Status != SessionStatus.Paused)
            throw new ConflictException("Only paused sessions can be resumed");

        if (session.PausedAtUtc == null)
            throw new ConflictException("Paused time not found");

        var pausedMinutes = (int)(DateTime.UtcNow - session.PausedAtUtc.Value).TotalMinutes;

        session.TotalPausedMinutes += Math.Max(0, pausedMinutes);
        session.PausedAtUtc = null;
        session.Status = SessionStatus.Active;

        await _studySessionRepository.SaveChangesAsync();

        return MapToResponse(session);
    }

    public async Task<StudySessionResponse> StopAsync(Guid userId, Guid sessionId)
    {
        var session = await _studySessionRepository.GetByIdAsync(sessionId)
                      ?? throw new NotFoundException("Study session not found");

        if (session.UserId != userId)
            throw new UnauthorizedException("Forbidden");

        if (session.EndedAtUtc != null || session.Status == SessionStatus.Completed)
            throw new ConflictException("Study session already ended");

        session.EndedAtUtc = DateTime.UtcNow;

        if (session.Status == SessionStatus.Paused && session.PausedAtUtc != null)
        {
            var pausedMinutes = (int)(DateTime.UtcNow - session.PausedAtUtc.Value).TotalMinutes;

            session.TotalPausedMinutes += Math.Max(0, pausedMinutes);
            session.PausedAtUtc = null;
        }

        var duration = (int)(session.EndedAtUtc.Value - session.StartedAtUtc).TotalMinutes
                       - session.TotalPausedMinutes;

        if (duration <= 0)
            duration = 1;

        if (duration > 720)
            throw new BadRequestException("Study session cannot be longer than 12 hours");

        session.DurationInMinutes = duration;

        if (session.PlannedDurationMinutes.HasValue)
        {
            session.CompletedPomodoro =
                duration >= session.PlannedDurationMinutes.Value;
        }

        session.Status = SessionStatus.Completed;

        await _studySessionRepository.SaveChangesAsync();

        return MapToResponse(session);
    }

    private static StudySessionResponse MapToResponse(StudySession session)
    {
        return new StudySessionResponse
        {
            Id = session.Id,
            CategoryId = session.CategoryId,
            CategoryName = session.Category?.Name ?? string.Empty,
            Title = session.Title,
            Mode = session.Mode,
            Status = session.Status,
            StartedAtUtc = session.StartedAtUtc,
            EndedAtUtc = session.EndedAtUtc,
            PausedAtUtc = session.PausedAtUtc,
            DurationInMinutes = session.DurationInMinutes,
            TotalPausedMinutes = session.TotalPausedMinutes,
            Notes = session.Notes,
            CreatedAt = session.CreatedAt,
            PlannedDurationMinutes = session.PlannedDurationMinutes,
            CompletedPomodoro = session.CompletedPomodoro,
            TaskItemId = session.TaskItemId,
            TaskTitle = session.TaskItem?.Title,
        };
    }
}