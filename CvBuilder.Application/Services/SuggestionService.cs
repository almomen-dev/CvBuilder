using CvBuilder.Application.Interfaces;

namespace CvBuilder.Application.Services
{
    // Step 2: Beginner-friendly local suggestion generator.
    // IMPORTANT: Uses NO external API and NO paid AI service — 100% offline template sentences.
    public class SuggestionService : ISuggestionService
    {
        public Task<List<string>> GenerateBulletPointsAsync(string jobTitle, string company)
        {
            // Step 1: Provide clean fallback text if the user left fields blank
            var safeTitle = string.IsNullOrWhiteSpace(jobTitle) ? "Software Developer" : jobTitle.Trim();
            var safeCompany = string.IsNullOrWhiteSpace(company) ? "the organization" : company.Trim();

            // Step 2: Build ready-made action-oriented bullet points using string interpolation
            var bullets = new List<string>
            {
                $"Developed and maintained core features as a {safeTitle} at {safeCompany}, improving application reliability and user satisfaction.",
                $"Collaborated with cross-functional team members at {safeCompany} to design, test, and deliver projects ahead of schedule.",
                $"Optimized existing workflows and resolved production issues in my role as {safeTitle}, reducing turnaround time by 20%."
            };

            // Step 3: Return as completed Task to follow async/await convention
            return Task.FromResult(bullets);
        }

        public Task<string> GenerateSummaryAsync(List<string> skills)
        {
            // Step 1: Clean up the list of skills
            var cleanSkills = skills
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Step 2: Format skills into a readable phrase
            string skillText = cleanSkills.Count > 0
                ? string.Join(", ", cleanSkills)
                : "software development, problem-solving, and clean code";

            // Step 3: Build a ready-made professional summary using string replacement
            var summary =
                $"Detail-oriented and motivated professional with hands-on experience in {skillText}. " +
                "Passionate about building reliable, user-friendly applications and collaborating effectively in agile teams to deliver measurable results.";

            return Task.FromResult(summary);
        }
    }
}
