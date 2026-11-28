using System.ComponentModel.DataAnnotations;

namespace YazilimMuhBackend.DTOs;

public record CategoryDto(
    int Id,
    string Name,
    string Slug,
    string BadgeColor
);

public record AnnouncementDto(
    int Id,
    string Title,
    string Summary,
    string Content,
    int CategoryId,
    string CategoryName,
    string CategorySlug,
    string BadgeColor,
    bool IsPinned,
    DateTime CreatedAt
);

public record CreateAnnouncementDto(
    [Required(ErrorMessage = "Başlık zorunludur."), MaxLength(200)]
    string Title,

    [Required(ErrorMessage = "Özet alanı zorunludur.")]
    string Summary,

    [Required(ErrorMessage = "İçerik alanı zorunludur.")]
    string Content,

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kategori seçilmelidir.")]
    int CategoryId,

    bool IsPinned = false
);

public record UpdateAnnouncementDto(
    [Required(ErrorMessage = "Başlık zorunludur."), MaxLength(200)]
    string Title,

    [Required(ErrorMessage = "Özet alanı zorunludur.")]
    string Summary,

    [Required(ErrorMessage = "İçerik alanı zorunludur.")]
    string Content,

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kategori seçilmelidir.")]
    int CategoryId,

    bool IsPinned
);

public record AcademicEventDto(
    int Id,
    string Title,
    string? Location,
    DateTime EventDate,
    string EventType
);

public record CourseDto(
    int Id,
    string Code,
    string Name,
    int Credits,
    int Semester,
    string? Instructor
);

public record CoursesSummaryDto(
    int? SemesterFilter,
    int TotalCredits,
    int CourseCount,
    IReadOnlyList<CourseDto> Courses
);

public record CreateContactMessageDto(
    [Required(ErrorMessage = "Ad Soyad zorunludur."), MaxLength(120)]
    string FullName,

    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz."), MaxLength(150)]
    string Email,

    [Required(ErrorMessage = "Konu zorunludur."), MaxLength(200)]
    string Subject,

    [Required(ErrorMessage = "Mesaj metni zorunludur.")]
    string Message
);

public record ContactMessageDto(
    int Id,
    string FullName,
    string Email,
    string Subject,
    string Message,
    DateTime SentAt,
    bool IsRead
);