using Microsoft.EntityFrameworkCore;
using YazilimMuhBackend.Data;
using YazilimMuhBackend.Models;

namespace YazilimMuhBackend.Repositories;

public interface IPortalRepository
{
    Task<List<Category>> GetCategoriesAsync();
    Task<bool> CategoryExistsAsync(int categoryId);

    Task<List<Announcement>> GetAnnouncementsAsync(string? categorySlug, string? search);
    Task<Announcement?> GetAnnouncementByIdAsync(int id);
    Task<Announcement> AddAnnouncementAsync(Announcement announcement);
    Task<bool> UpdateAnnouncementAsync(Announcement announcement);
    Task<bool> DeleteAnnouncementAsync(int id);

    Task<List<AcademicEvent>> GetAcademicEventsAsync(string? eventType);
    Task<List<Course>> GetCoursesAsync(int? semester);

    Task<ContactMessage> AddContactMessageAsync(ContactMessage message);
    Task<List<ContactMessage>> GetContactMessagesAsync();
}

public class PortalRepository : IPortalRepository
{
    private readonly AppDbContext _context;

    public PortalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.Id == categoryId);
    }

    public async Task<List<Announcement>> GetAnnouncementsAsync(string? categorySlug, string? search)
    {
        IQueryable<Announcement> query = _context.Announcements
            .AsNoTracking()
            .Include(a => a.Category);

        if (!string.IsNullOrWhiteSpace(categorySlug) &&
            !categorySlug.Equals("all", StringComparison.OrdinalIgnoreCase) &&
            !categorySlug.Equals("tumu", StringComparison.OrdinalIgnoreCase))
        {
            var normalizedSlug = categorySlug.Trim().ToLowerInvariant();
            query = query.Where(a => a.Category != null && a.Category.Slug.ToLower() == normalizedSlug);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(a =>
                a.Title.ToLower().Contains(term) ||
                a.Summary.ToLower().Contains(term) ||
                a.Content.ToLower().Contains(term));
        }

        return await query
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Announcement?> GetAnnouncementByIdAsync(int id)
    {
        return await _context.Announcements
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Announcement> AddAnnouncementAsync(Announcement announcement)
    {
        _context.Announcements.Add(announcement);
        await _context.SaveChangesAsync();

        await _context.Entry(announcement)
            .Reference(a => a.Category)
            .LoadAsync();

        return announcement;
    }

    public async Task<bool> UpdateAnnouncementAsync(Announcement announcement)
    {
        _context.Announcements.Update(announcement);
        var affected = await _context.SaveChangesAsync();
        return affected > 0;
    }

    public async Task<bool> DeleteAnnouncementAsync(int id)
    {
        var entity = await _context.Announcements.FindAsync(id);
        if (entity is null)
        {
            return false;
        }

        _context.Announcements.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<AcademicEvent>> GetAcademicEventsAsync(string? eventType)
    {
        IQueryable<AcademicEvent> query = _context.AcademicEvents.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(eventType) &&
            !eventType.Equals("all", StringComparison.OrdinalIgnoreCase) &&
            !eventType.Equals("tumu", StringComparison.OrdinalIgnoreCase))
        {
            var normalizedType = eventType.Trim().ToLowerInvariant();
            query = query.Where(e => e.EventType.ToLower() == normalizedType);
        }

        return await query
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<List<Course>> GetCoursesAsync(int? semester)
    {
        IQueryable<Course> query = _context.Courses.AsNoTracking();

        if (semester.HasValue && semester.Value > 0)
        {
            query = query.Where(c => c.Semester == semester.Value);
        }

        return await query
            .OrderBy(c => c.Semester)
            .ThenBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<ContactMessage> AddContactMessageAsync(ContactMessage message)
    {
        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<List<ContactMessage>> GetContactMessagesAsync()
    {
        return await _context.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();
    }
}