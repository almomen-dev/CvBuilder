using System.Text.Json;
using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CvBuilder.Infrastructure.Services
{
    // Step 3: Generates a clean A4 PDF file from a CvDto using QuestPDF.
    public class QuestPdfService : IPdfService
    {
        public Task<byte[]> GeneratePdfAsync(CvDto cv)
        {
            // Step 1: Parse the CV's accent color safely (fallback to Bootstrap primary blue)
            Color accentColor;
            try
            {
                accentColor = Color.FromHex(string.IsNullOrWhiteSpace(cv.AccentColor) ? "#0d6efd" : cv.AccentColor);
            }
            catch
            {
                accentColor = Colors.Blue.Darken2;
            }

            // Step 2: Extract PersonalInfo JSON first for the PDF header and summary
            var personalSection = cv.Sections.FirstOrDefault(s => s.SectionType == SectionType.PersonalInfo && s.IsVisible);
            var personal = ParseObject(personalSection?.Content);

            string fullName = GetString(personal, "FullName");
            if (string.IsNullOrWhiteSpace(fullName)) fullName = cv.Title;
            string email = GetString(personal, "Email");
            string phone = GetString(personal, "Phone");
            string address = GetString(personal, "Address");
            string summary = GetString(personal, "Summary");

            // Step 3: Build the QuestPDF document
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken4));

                    // Header: Full Name + Contact Info
                    page.Header().Column(header =>
                    {
                        header.Item().Text(fullName).FontSize(22).Bold().FontColor(accentColor);

                        var contactParts = new List<string>();
                        if (!string.IsNullOrWhiteSpace(email)) contactParts.Add(email);
                        if (!string.IsNullOrWhiteSpace(phone)) contactParts.Add(phone);
                        if (!string.IsNullOrWhiteSpace(address)) contactParts.Add(address);

                        if (contactParts.Count > 0)
                        {
                            header.Item().PaddingTop(4).Text(string.Join("  |  ", contactParts))
                                .FontSize(9.5f).FontColor(Colors.Grey.Darken2);
                        }

                        header.Item().PaddingTop(8).LineHorizontal(1.5f).LineColor(accentColor);
                    });

                    // Main Content
                    page.Content().PaddingTop(12).Column(col =>
                    {
                        col.Spacing(12);

                        // Summary
                        if (!string.IsNullOrWhiteSpace(summary))
                        {
                            col.Item().Column(sec =>
                            {
                                sec.Item().Text("PROFESSIONAL SUMMARY").FontSize(11).Bold().FontColor(accentColor);
                                sec.Item().PaddingTop(4).Text(summary).LineHeight(1.35f);
                            });
                        }

                        // Remaining visible sections in DisplayOrder
                        foreach (var section in cv.Sections.Where(s => s.IsVisible && s.SectionType != SectionType.PersonalInfo).OrderBy(s => s.DisplayOrder))
                        {
                            var items = ParseArray(section.Content);
                            if (items.Count == 0 && section.SectionType != SectionType.Custom)
                            {
                                continue;
                            }

                            switch (section.SectionType)
                            {
                                case SectionType.Experience:
                                    col.Item().Column(sec =>
                                    {
                                        sec.Item().Text("EXPERIENCE").FontSize(11).Bold().FontColor(accentColor);
                                        sec.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                                        foreach (var item in items)
                                        {
                                            var jobTitle = GetString(item, "JobTitle");
                                            var company = GetString(item, "Company");
                                            var startDate = GetString(item, "StartDate");
                                            var endDate = GetString(item, "EndDate");
                                            var desc = GetString(item, "Description");

                                            sec.Item().PaddingTop(6).Column(entry =>
                                            {
                                                entry.Item().Row(row =>
                                                {
                                                    row.RelativeItem().Text($"{jobTitle} — {company}").Bold();
                                                    row.AutoItem().Text($"{startDate} - {endDate}").FontSize(9).FontColor(Colors.Grey.Darken1);
                                                });

                                                if (!string.IsNullOrWhiteSpace(desc))
                                                {
                                                    entry.Item().PaddingTop(2).Text(desc).LineHeight(1.3f);
                                                }
                                            });
                                        }
                                    });
                                    break;

                                case SectionType.Education:
                                    col.Item().Column(sec =>
                                    {
                                        sec.Item().Text("EDUCATION").FontSize(11).Bold().FontColor(accentColor);
                                        sec.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                                        foreach (var item in items)
                                        {
                                            var degree = GetString(item, "Degree");
                                            var institution = GetString(item, "Institution");
                                            var year = GetString(item, "Year");
                                            var desc = GetString(item, "Description");

                                            sec.Item().PaddingTop(6).Column(entry =>
                                            {
                                                entry.Item().Row(row =>
                                                {
                                                    row.RelativeItem().Text($"{degree} — {institution}").Bold();
                                                    row.AutoItem().Text(year).FontSize(9).FontColor(Colors.Grey.Darken1);
                                                });

                                                if (!string.IsNullOrWhiteSpace(desc))
                                                {
                                                    entry.Item().PaddingTop(2).Text(desc).LineHeight(1.3f);
                                                }
                                            });
                                        }
                                    });
                                    break;

                                case SectionType.Skills:
                                    col.Item().Column(sec =>
                                    {
                                        sec.Item().Text("SKILLS").FontSize(11).Bold().FontColor(accentColor);
                                        sec.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                                        var skillStrings = items
                                            .Select(item =>
                                            {
                                                var name = GetString(item, "Name");
                                                var level = GetString(item, "Level");
                                                return string.IsNullOrWhiteSpace(level) ? name : $"{name} ({level})";
                                            })
                                            .Where(s => !string.IsNullOrWhiteSpace(s));

                                        sec.Item().PaddingTop(4).Text(string.Join("  •  ", skillStrings));
                                    });
                                    break;

                                case SectionType.Projects:
                                    col.Item().Column(sec =>
                                    {
                                        sec.Item().Text("PROJECTS").FontSize(11).Bold().FontColor(accentColor);
                                        sec.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                                        foreach (var item in items)
                                        {
                                            var name = GetString(item, "Name");
                                            var desc = GetString(item, "Description");
                                            var link = GetString(item, "Link");

                                            sec.Item().PaddingTop(6).Column(entry =>
                                            {
                                                entry.Item().Text(string.IsNullOrWhiteSpace(link) ? name : $"{name} ({link})").Bold();
                                                if (!string.IsNullOrWhiteSpace(desc))
                                                {
                                                    entry.Item().PaddingTop(2).Text(desc).LineHeight(1.3f);
                                                }
                                            });
                                        }
                                    });
                                    break;

                                case SectionType.Certifications:
                                    col.Item().Column(sec =>
                                    {
                                        sec.Item().Text("CERTIFICATIONS").FontSize(11).Bold().FontColor(accentColor);
                                        sec.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                                        foreach (var item in items)
                                        {
                                            var name = GetString(item, "Name");
                                            var issuer = GetString(item, "Issuer");
                                            var year = GetString(item, "Year");
                                            sec.Item().PaddingTop(4).Text($"{name} — {issuer} ({year})");
                                        }
                                    });
                                    break;

                                case SectionType.Languages:
                                    col.Item().Column(sec =>
                                    {
                                        sec.Item().Text("LANGUAGES").FontSize(11).Bold().FontColor(accentColor);
                                        sec.Item().PaddingTop(2).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                                        var langs = items
                                            .Select(item =>
                                            {
                                                var name = GetString(item, "Name");
                                                var prof = GetString(item, "Proficiency");
                                                return string.IsNullOrWhiteSpace(prof) ? name : $"{name} ({prof})";
                                            })
                                            .Where(s => !string.IsNullOrWhiteSpace(s));

                                        sec.Item().PaddingTop(4).Text(string.Join("  •  ", langs));
                                    });
                                    break;
                            }
                        }
                    });

                    // Footer with page number
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Generated with CV Builder SaaS  •  Page ").FontSize(8).FontColor(Colors.Grey.Medium);
                        text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });
            }).GeneratePdf();

            return Task.FromResult(pdfBytes);
        }

        private static Dictionary<string, string> ParseObject(string? json)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(json)) return dict;

            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var prop in doc.RootElement.EnumerateObject())
                    {
                        dict[prop.Name] = prop.Value.ToString();
                    }
                }
            }
            catch
            {
                // Ignore malformed JSON so PDF generation stays resilient
            }

            return dict;
        }

        private static List<Dictionary<string, string>> ParseArray(string? json)
        {
            var list = new List<Dictionary<string, string>>();
            if (string.IsNullOrWhiteSpace(json)) return list;

            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var element in doc.RootElement.EnumerateArray())
                    {
                        if (element.ValueKind == JsonValueKind.Object)
                        {
                            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                            foreach (var prop in element.EnumerateObject())
                            {
                                dict[prop.Name] = prop.Value.ToString();
                            }
                            list.Add(dict);
                        }
                    }
                }
            }
            catch
            {
                // Ignore malformed JSON
            }

            return list;
        }

        private static string GetString(Dictionary<string, string> dict, string key)
        {
            return dict.TryGetValue(key, out var val) ? val : string.Empty;
        }
    }
}
