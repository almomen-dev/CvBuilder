using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Enums;
using CvBuilder.Domain.Interfaces;

namespace CvBuilder.Application.Services
{
    // Step 2: Handles all CV business logic, manual DTO mapping, and SaaS tier rules.
    public class CvService : ICvService
    {
        private readonly ICvRepository _cvRepository;
        private readonly ITemplateRepository _templateRepository;
        private readonly IUserTierService _userTierService;

        public CvService(
            ICvRepository cvRepository,
            ITemplateRepository templateRepository,
            IUserTierService userTierService)
        {
            _cvRepository = cvRepository;
            _templateRepository = templateRepository;
            _userTierService = userTierService;
        }

        public async Task<List<CvDto>> GetAllByUserAsync(string userId)
        {
            // Step 1: Fetch CV entities owned by this user
            var cvs = await _cvRepository.GetAllByUserIdAsync(userId);

            // Step 2: Manually map each entity to a DTO
            var result = new List<CvDto>();
            foreach (var cv in cvs)
            {
                result.Add(MapToDto(cv));
            }

            return result;
        }

        public async Task<CvDto?> GetByIdAsync(int id, string userId)
        {
            // Step 1: Fetch the CV entity from the database
            var cv = await _cvRepository.GetByIdAsync(id);

            // Step 2: Ensure the CV exists and belongs to the logged-in user
            if (cv == null || cv.UserId != userId)
            {
                return null;
            }

            // Step 3: Map to DTO before returning
            return MapToDto(cv);
        }

        public async Task<CvDto> CreateAsync(string userId, CreateCvDto dto)
        {
            // Step 1: Enforce SaaS rule — Free users can only create 1 CV
            var canCreate = await _userTierService.CanCreateMoreCvsAsync(userId);
            if (!canCreate)
            {
                throw new InvalidOperationException("Free plan allows only 1 CV. Upgrade to Premium for unlimited CVs.");
            }

            // Step 2: Enforce SaaS rule — Free users can only pick Free templates (TemplateId 1 or 2)
            var canUseTemplate = await _userTierService.CanUseTemplateAsync(userId, dto.TemplateId);
            if (!canUseTemplate)
            {
                throw new InvalidOperationException("This template is for Premium users only. Please upgrade or choose a Free template.");
            }

            // Step 3: Build the new Cv entity with default sections
            var now = DateTime.UtcNow;
            var cv = new Cv
            {
                UserId = userId,
                Title = dto.Title.Trim(),
                TemplateId = dto.TemplateId,
                AccentColor = string.IsNullOrWhiteSpace(dto.AccentColor) ? "#0d6efd" : dto.AccentColor,
                FontFamily = string.IsNullOrWhiteSpace(dto.FontFamily) ? "Inter, Arial, sans-serif" : dto.FontFamily,
                IsPublic = false,
                PublicSlug = null,
                CreatedAt = now,
                UpdatedAt = now,
                Sections = CreateDefaultSections()
            };

            // Step 4: Save to database and return DTO
            var created = await _cvRepository.AddAsync(cv);
            var template = await _templateRepository.GetByIdAsync(created.TemplateId);
            created.Template = template;

            return MapToDto(created);
        }

        public async Task UpdateAsync(string userId, CvDto dto)
        {
            // Step 1: Load existing CV and verify ownership
            var cv = await _cvRepository.GetByIdAsync(dto.Id);
            if (cv == null || cv.UserId != userId)
            {
                throw new KeyNotFoundException("CV not found.");
            }

            // Step 2: Enforce SaaS rule — Free users cannot switch to a Premium template
            var canUseTemplate = await _userTierService.CanUseTemplateAsync(userId, dto.TemplateId);
            if (!canUseTemplate)
            {
                throw new InvalidOperationException("This template is for Premium users only. Upgrade to Premium to use it.");
            }

            // Step 3: Update CV properties manually
            cv.Title = dto.Title.Trim();
            cv.TemplateId = dto.TemplateId;
            cv.AccentColor = string.IsNullOrWhiteSpace(dto.AccentColor) ? "#0d6efd" : dto.AccentColor;
            cv.FontFamily = string.IsNullOrWhiteSpace(dto.FontFamily) ? "Inter, Arial, sans-serif" : dto.FontFamily;
            cv.IsPublic = dto.IsPublic;
            cv.UpdatedAt = DateTime.UtcNow;

            // Step 4: Generate a friendly public slug if the user enabled public sharing
            if (cv.IsPublic && string.IsNullOrWhiteSpace(cv.PublicSlug))
            {
                cv.PublicSlug = GenerateSlug(cv.Title, cv.Id);
            }

            // Step 5: Update section values if provided
            if (dto.Sections != null && dto.Sections.Count > 0)
            {
                foreach (var sectionDto in dto.Sections)
                {
                    var existingSection = cv.Sections.FirstOrDefault(s => s.Id == sectionDto.Id);
                    if (existingSection != null)
                    {
                        existingSection.DisplayOrder = sectionDto.DisplayOrder;
                        existingSection.IsVisible = sectionDto.IsVisible;
                        existingSection.Content = string.IsNullOrWhiteSpace(sectionDto.Content) ? "{}" : sectionDto.Content;
                    }
                }
            }

            // Step 6: Save changes
            await _cvRepository.UpdateAsync(cv);
        }

        public async Task UpdateSectionAsync(string userId, UpdateCvSectionDto dto)
        {
            // Step 1: Load the CV and verify ownership
            var cv = await _cvRepository.GetByIdAsync(dto.CvId);
            if (cv == null || cv.UserId != userId)
            {
                throw new KeyNotFoundException("CV not found.");
            }

            // Step 2: Find the matching section (either by Id or SectionType)
            var section = cv.Sections.FirstOrDefault(s => s.Id == dto.Id)
                          ?? cv.Sections.FirstOrDefault(s => s.SectionType == dto.SectionType);

            if (section == null)
            {
                section = new CvSection
                {
                    CvId = cv.Id,
                    SectionType = dto.SectionType,
                    DisplayOrder = dto.DisplayOrder,
                    IsVisible = dto.IsVisible,
                    Content = dto.Content
                };
                cv.Sections.Add(section);
            }
            else
            {
                section.DisplayOrder = dto.DisplayOrder;
                section.IsVisible = dto.IsVisible;
                section.Content = string.IsNullOrWhiteSpace(dto.Content) ? "{}" : dto.Content;
            }

            // Step 3: Update timestamp and save
            cv.UpdatedAt = DateTime.UtcNow;
            await _cvRepository.UpdateAsync(cv);
        }

        public async Task DeleteAsync(int id, string userId)
        {
            // Step 1: Load CV and verify ownership
            var cv = await _cvRepository.GetByIdAsync(id);
            if (cv == null || cv.UserId != userId)
            {
                throw new KeyNotFoundException("CV not found.");
            }

            // Step 2: Delete from database
            await _cvRepository.DeleteAsync(id);
        }

        public async Task<CvDto> DuplicateAsync(int id, string userId)
        {
            // Step 1: Enforce SaaS rule — Free users can only have 1 CV total
            var canCreate = await _userTierService.CanCreateMoreCvsAsync(userId);
            if (!canCreate)
            {
                throw new InvalidOperationException("Free plan allows only 1 CV. Upgrade to Premium to duplicate CVs.");
            }

            // Step 2: Load the original CV and verify ownership
            var original = await _cvRepository.GetByIdAsync(id);
            if (original == null || original.UserId != userId)
            {
                throw new KeyNotFoundException("Original CV not found.");
            }

            // Step 3: Create a copy with all sections
            var now = DateTime.UtcNow;
            var copy = new Cv
            {
                UserId = userId,
                Title = $"{original.Title} (Copy)",
                TemplateId = original.TemplateId,
                AccentColor = original.AccentColor,
                FontFamily = original.FontFamily,
                IsPublic = false,
                PublicSlug = null,
                CreatedAt = now,
                UpdatedAt = now,
                Sections = original.Sections
                    .OrderBy(s => s.DisplayOrder)
                    .Select(s => new CvSection
                    {
                        SectionType = s.SectionType,
                        DisplayOrder = s.DisplayOrder,
                        IsVisible = s.IsVisible,
                        Content = s.Content
                    })
                    .ToList()
            };

            // Step 4: Save and return DTO
            var created = await _cvRepository.AddAsync(copy);
            created.Template = original.Template;
            return MapToDto(created);
        }

        public async Task<CvDto?> GetPublicCvAsync(string slug)
        {
            // Step 1: Look up CV by its public slug
            if (string.IsNullOrWhiteSpace(slug))
            {
                return null;
            }

            var cv = await _cvRepository.GetByPublicSlugAsync(slug);

            // Step 2: Only return if the CV exists and IsPublic is true
            if (cv == null || !cv.IsPublic)
            {
                return null;
            }

            return MapToDto(cv);
        }

        // Helper: Manual mapping from Domain Entity -> DTO
        private static CvDto MapToDto(Cv cv)
        {
            return new CvDto
            {
                Id = cv.Id,
                UserId = cv.UserId,
                Title = cv.Title,
                TemplateId = cv.TemplateId,
                TemplateName = cv.Template?.Name ?? "Modern",
                AccentColor = cv.AccentColor,
                FontFamily = cv.FontFamily,
                IsPublic = cv.IsPublic,
                PublicSlug = cv.PublicSlug,
                CreatedAt = cv.CreatedAt,
                UpdatedAt = cv.UpdatedAt,
                Sections = cv.Sections
                    .OrderBy(s => s.DisplayOrder)
                    .Select(s => new CvSectionDto
                    {
                        Id = s.Id,
                        CvId = s.CvId,
                        SectionType = s.SectionType,
                        DisplayOrder = s.DisplayOrder,
                        IsVisible = s.IsVisible,
                        Content = s.Content
                    })
                    .ToList()
            };
        }

        // Helper: Creates starter JSON sections for every new CV
        private static List<CvSection> CreateDefaultSections()
        {
            return new List<CvSection>
            {
                new CvSection
                {
                    SectionType = SectionType.PersonalInfo,
                    DisplayOrder = 1,
                    IsVisible = true,
                    Content = "{\"FullName\":\"\",\"Email\":\"\",\"Phone\":\"\",\"Address\":\"\",\"Summary\":\"\"}"
                },
                new CvSection
                {
                    SectionType = SectionType.Experience,
                    DisplayOrder = 2,
                    IsVisible = true,
                    Content = "[]"
                },
                new CvSection
                {
                    SectionType = SectionType.Education,
                    DisplayOrder = 3,
                    IsVisible = true,
                    Content = "[]"
                },
                new CvSection
                {
                    SectionType = SectionType.Skills,
                    DisplayOrder = 4,
                    IsVisible = true,
                    Content = "[]"
                },
                new CvSection
                {
                    SectionType = SectionType.Projects,
                    DisplayOrder = 5,
                    IsVisible = true,
                    Content = "[]"
                },
                new CvSection
                {
                    SectionType = SectionType.Certifications,
                    DisplayOrder = 6,
                    IsVisible = true,
                    Content = "[]"
                },
                new CvSection
                {
                    SectionType = SectionType.Languages,
                    DisplayOrder = 7,
                    IsVisible = true,
                    Content = "[]"
                }
            };
        }

        // Helper: Builds a clean URL-safe slug for public CV links
        private static string GenerateSlug(string title, int cvId)
        {
            var cleanChars = title
                .ToLowerInvariant()
                .Select(c => char.IsLetterOrDigit(c) ? c : '-')
                .ToArray();

            var baseSlug = new string(cleanChars).Trim('-');
            while (baseSlug.Contains("--"))
            {
                baseSlug = baseSlug.Replace("--", "-");
            }

            if (string.IsNullOrWhiteSpace(baseSlug))
            {
                baseSlug = "cv";
            }

            var shortCode = Guid.NewGuid().ToString("N")[..6];
            return $"{baseSlug}-{cvId}-{shortCode}";
        }
    }
}
