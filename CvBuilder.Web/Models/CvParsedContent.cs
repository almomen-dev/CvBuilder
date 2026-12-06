using System.Text.Json;
using CvBuilder.Application.DTOs;
using CvBuilder.Domain.Enums;

namespace CvBuilder.Web.Models
{
    // Helper ViewModel used by CV Template Razor partials to cleanly read JSON section content.
    public class CvParsedContent
    {
        public PersonalInfoModel PersonalInfo { get; set; } = new();
        public List<ExperienceItemModel> Experiences { get; set; } = new();
        public List<EducationItemModel> Educations { get; set; } = new();
        public List<SkillItemModel> Skills { get; set; } = new();
        public List<ProjectItemModel> Projects { get; set; } = new();
        public List<CertificationItemModel> Certifications { get; set; } = new();
        public List<LanguageItemModel> Languages { get; set; } = new();

        public bool IsVisible(CvDto cv, SectionType type)
        {
            var sec = cv.Sections.FirstOrDefault(s => s.SectionType == type);
            return sec != null && sec.IsVisible;
        }

        public static CvParsedContent FromDto(CvDto cv)
        {
            var result = new CvParsedContent();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            foreach (var section in cv.Sections)
            {
                if (string.IsNullOrWhiteSpace(section.Content)) continue;

                try
                {
                    switch (section.SectionType)
                    {
                        case SectionType.PersonalInfo:
                            result.PersonalInfo = JsonSerializer.Deserialize<PersonalInfoModel>(section.Content, options) ?? new();
                            break;
                        case SectionType.Experience:
                            result.Experiences = JsonSerializer.Deserialize<List<ExperienceItemModel>>(section.Content, options) ?? new();
                            break;
                        case SectionType.Education:
                            result.Educations = JsonSerializer.Deserialize<List<EducationItemModel>>(section.Content, options) ?? new();
                            break;
                        case SectionType.Skills:
                            result.Skills = JsonSerializer.Deserialize<List<SkillItemModel>>(section.Content, options) ?? new();
                            break;
                        case SectionType.Projects:
                            result.Projects = JsonSerializer.Deserialize<List<ProjectItemModel>>(section.Content, options) ?? new();
                            break;
                        case SectionType.Certifications:
                            result.Certifications = (JsonSerializer.Deserialize<List<CertificationItemModel>>(section.Content, options) ?? new())
                                .Where(cert => !string.IsNullOrWhiteSpace(cert.Name)
                                    || !string.IsNullOrWhiteSpace(cert.Issuer)
                                    || !string.IsNullOrWhiteSpace(cert.Year))
                                .ToList();
                            break;
                        case SectionType.Languages:
                            result.Languages = JsonSerializer.Deserialize<List<LanguageItemModel>>(section.Content, options) ?? new();
                            break;
                    }
                }
                catch
                {
                    // Ignore malformed JSON gracefully so preview never crashes
                }
            }

            return result;
        }

        public static string? ToSafeWebUrl(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var candidate = value.Trim();
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
            {
                candidate = "https://" + candidate;
                if (!Uri.TryCreate(candidate, UriKind.Absolute, out uri)) return null;
            }

            return uri.Scheme is "http" or "https" ? uri.AbsoluteUri : null;
        }
    }

    public class PersonalInfoModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string LinkedIn { get; set; } = string.Empty;
        public string Facebook { get; set; } = string.Empty;
        public string YouTube { get; set; } = string.Empty;
        public string GitHub { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
    }

    public class ExperienceItemModel
    {
        public string JobTitle { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class EducationItemModel
    {
        public string Degree { get; set; } = string.Empty;
        public string Institution { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class SkillItemModel
    {
        public string Name { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
    }

    public class ProjectItemModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
    }

    public class CertificationItemModel
    {
        public string Name { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
    }

    public class LanguageItemModel
    {
        public string Name { get; set; } = string.Empty;
        public string Proficiency { get; set; } = string.Empty;
    }
}
