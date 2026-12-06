using System.Text.Json;
using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Enums;

namespace CvBuilder.Application.Services
{
    // Step 2: Local ATS keyword matcher. Runs 100% offline with zero external APIs.
    public class AtsService : IAtsService
    {
        // Common English filler words we ignore when matching keywords
        private static readonly HashSet<string> StopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "the", "and", "for", "with", "that", "this", "from", "your", "you", "our", "are",
            "will", "have", "has", "was", "were", "can", "all", "not", "but", "into", "about",
            "more", "other", "than", "then", "also", "who", "what", "when", "where", "how",
            "job", "role", "work", "team", "years", "year", "experience", "looking", "required",
            "preferred", "ability", "strong", "good", "must", "should", "using", "such", "their"
        };

        public Task<AtsResultDto> AnalyzeAsync(CvDto cv, string jobDescription)
        {
            var result = new AtsResultDto();

            // Step 1: Validate input
            if (string.IsNullOrWhiteSpace(jobDescription))
            {
                result.Score = 0;
                result.Warnings.Add("Please paste a job description to run the ATS check.");
                return Task.FromResult(result);
            }

            // Step 2: Combine all visible CV text (title + section JSON contents) into one lowercase string
            var cvTextBuilder = new List<string> { cv.Title };
            foreach (var section in cv.Sections)
            {
                if (section.IsVisible && !string.IsNullOrWhiteSpace(section.Content))
                {
                    cvTextBuilder.Add(section.Content);
                }
            }
            var fullCvText = string.Join(" ", cvTextBuilder).ToLowerInvariant();

            // Step 3: Split the job description into unique meaningful keywords
            var separators = new[] { ' ', '\r', '\n', '\t', ',', '.', ';', ':', '!', '?', '(', ')', '[', ']', '/', '\\', '"', '\'' };
            var rawWords = jobDescription.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            var keywords = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var rawWord in rawWords)
            {
                var word = rawWord.Trim().ToLowerInvariant();
                if (word.Length < 3 || StopWords.Contains(word))
                {
                    continue;
                }

                if (seen.Add(word))
                {
                    keywords.Add(word);
                }
            }

            // Step 4: Check each keyword against the CV content
            int matchedCount = 0;
            foreach (var keyword in keywords)
            {
                if (fullCvText.Contains(keyword))
                {
                    matchedCount++;
                }
                else
                {
                    result.MissingKeywords.Add(keyword);
                }
            }

            // Step 5: Compute score from 0 to 100
            if (keywords.Count > 0)
            {
                result.Score = (int)Math.Round((double)matchedCount / keywords.Count * 100);
            }
            else
            {
                result.Score = 50;
                result.Warnings.Add("The job description did not contain enough distinct keywords to score accurately.");
            }

            // Keep missing keywords list readable (top 20)
            if (result.MissingKeywords.Count > 20)
            {
                result.MissingKeywords = result.MissingKeywords.Take(20).ToList();
            }

            // Step 6: Add helpful structural warnings for the user
            AddStructuralWarnings(cv, result);

            return Task.FromResult(result);
        }

        private static void AddStructuralWarnings(CvDto cv, AtsResultDto result)
        {
            var personalSection = cv.Sections.FirstOrDefault(s => s.SectionType == SectionType.PersonalInfo);
            if (personalSection == null || !personalSection.IsVisible)
            {
                result.Warnings.Add("Personal Info section is missing or hidden. Recruiters need your contact details.");
            }
            else
            {
                try
                {
                    using var doc = JsonDocument.Parse(personalSection.Content);
                    var root = doc.RootElement;
                    var email = root.TryGetProperty("Email", out var emailProp) ? emailProp.GetString() : "";
                    var summary = root.TryGetProperty("Summary", out var sumProp) ? sumProp.GetString() : "";

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        result.Warnings.Add("Add an email address in Personal Info so hiring managers can contact you.");
                    }

                    if (string.IsNullOrWhiteSpace(summary) || summary.Length < 40)
                    {
                        result.Warnings.Add("Write a stronger Professional Summary (at least 2-3 sentences).");
                    }
                }
                catch
                {
                    result.Warnings.Add("Personal Info section format looks invalid. Re-save it in the CV editor.");
                }
            }

            var experienceSection = cv.Sections.FirstOrDefault(s => s.SectionType == SectionType.Experience);
            if (experienceSection == null || experienceSection.Content.Trim() == "[]" || !experienceSection.IsVisible)
            {
                result.Warnings.Add("No Experience entries found. Add work or internship experience if available.");
            }

            var skillsSection = cv.Sections.FirstOrDefault(s => s.SectionType == SectionType.Skills);
            if (skillsSection == null || skillsSection.Content.Trim() == "[]" || !skillsSection.IsVisible)
            {
                result.Warnings.Add("Skills section is empty. ATS tools heavily scan the Skills section.");
            }
        }
    }
}
