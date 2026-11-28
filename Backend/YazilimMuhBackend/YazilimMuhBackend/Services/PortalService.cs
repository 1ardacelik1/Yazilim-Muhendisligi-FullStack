using YazilimMuhBackend.DTOs;
using YazilimMuhBackend.Models;
using YazilimMuhBackend.Repositories;

namespace YazilimMuhBackend.Services;

public interface IPortalService
{
    Task<List<CategoryDto>> GetCategoriesAsync();

    Task<List<AnnouncementDto>> GetAnnouncementsAsync(string? categorySlug, string? search);
    Task<AnnouncementDto?> GetAnnouncementByIdAsync(int id);
    Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementDto dto);
    Task<bool> UpdateAnnouncementAsync(int id, UpdateAnnouncementDto dto);
    Task<bool> DeleteAnnouncementAsync(int id);

    Task<List<AcademicEventDto>> GetAcademicEventsAsync(string? eventType);
    Task<CoursesSummaryDto> GetCoursesAsync(int? semester);

    Task<ContactMessageDto> CreateContactMessageAsync(CreateContactMessageDto dto);
    Task<List<ContactMessageDto>> GetContactMessagesAsync();
}

public class PortalService : IPortalService
{
    private readonly IPortalRepository _repository;

    public PortalService(IPortalRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        var items = await _repository.GetCategoriesAsync();
        return items.Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.BadgeColor)).ToList();
    }

    public async Task<List<AnnouncementDto>> GetAnnouncementsAsync(string? categorySlug, string? search)
    {
        var items = await _repository.GetAnnouncementsAsync(categorySlug, search);
        return items.Select(MapToAnnouncementDto).ToList();
    }

    public async Task<AnnouncementDto?> GetAnnouncementByIdAsync(int id)
    {
        var entity = await _repository.GetAnnouncementByIdAsync(id);
        return entity is null ? null : MapToAnnouncementDto(entity);
    }

    public async Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementDto dto)
    {
        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
        {
            throw new ArgumentException($"Geçersiz CategoryId: {dto.CategoryId}. Belirtilen kategori bulunamadı.");
        }

        var entity = new Announcement
        {
            Title = dto.Title.Trim(),
            Summary = dto.Summary.Trim(),
            Content = dto.Content.Trim(),
            CategoryId = dto.CategoryId,
            IsPinned = dto.IsPinned,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAnnouncementAsync(entity);
        return MapToAnnouncementDto(created);
    }

    public async Task<bool> UpdateAnnouncementAsync(int id, UpdateAnnouncementDto dto)
    {
        var existing = await _repository.GetAnnouncementByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
        {
            throw new ArgumentException($"Geçersiz CategoryId: {dto.CategoryId}. Belirtilen kategori bulunamadı.");
        }

        existing.Title = dto.Title.Trim();
        existing.Summary = dto.Summary.Trim();
        existing.Content = dto.Content.Trim();
        existing.CategoryId = dto.CategoryId;
        existing.IsPinned = dto.IsPinned;

        return await _repository.UpdateAnnouncementAsync(existing);
    }

    public async Task<bool> DeleteAnnouncementAsync(int id)
    {
        return await _repository.DeleteAnnouncementAsync(id);
    }

    public async Task<List<AcademicEventDto>> GetAcademicEventsAsync(string? eventType)
    {
        var items = await _repository.GetAcademicEventsAsync(eventType);
        return items.Select(e => new AcademicEventDto(
            e.Id,
            e.Title,
            e.Location,
            e.EventDate,
            e.EventType
        )).ToList();
    }

    public async Task<CoursesSummaryDto> GetCoursesAsync(int? semester)
    {
        var courses = await _repository.GetCoursesAsync(semester);
        var courseDtos = courses.Select(c => new CourseDto(
            c.Id,
            c.Code,
            c.Name,
            c.Credits,
            c.Semester,
            c.Instructor
        )).ToList();

        var totalCredits = courseDtos.Sum(c => c.Credits);

        return new CoursesSummaryDto(
            SemesterFilter: semester,
            TotalCredits: totalCredits,
            CourseCount: courseDtos.Count,
            Courses: courseDtos
        );
    }

    public async Task<ContactMessageDto> CreateContactMessageAsync(CreateContactMessageDto dto)
    {
        var entity = new ContactMessage
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim(),
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        var created = await _repository.AddContactMessageAsync(entity);
        return MapToContactMessageDto(created);
    }

    public async Task<List<ContactMessageDto>> GetContactMessagesAsync()
    {
        var messages = await _repository.GetContactMessagesAsync();
        return messages.Select(MapToContactMessageDto).ToList();
    }

    private static AnnouncementDto MapToAnnouncementDto(Announcement entity)
    {
        return new AnnouncementDto(
            Id: entity.Id,
            Title: entity.Title,
            Summary: entity.Summary,
            Content: entity.Content,
            CategoryId: entity.CategoryId,
            CategoryName: entity.Category?.Name ?? string.Empty,
            CategorySlug: entity.Category?.Slug ?? string.Empty,
            BadgeColor: entity.Category?.BadgeColor ?? "primary",
            IsPinned: entity.IsPinned,
            CreatedAt: entity.CreatedAt
        );
    }

    private static ContactMessageDto MapToContactMessageDto(ContactMessage entity)
    {
        return new ContactMessageDto(
            Id: entity.Id,
            FullName: entity.FullName,
            Email: entity.Email,
            Subject: entity.Subject,
            Message: entity.Message,
            SentAt: entity.SentAt,
            IsRead: entity.IsRead
        );
    }
}