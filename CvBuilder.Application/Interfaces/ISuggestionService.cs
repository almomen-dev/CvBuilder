namespace CvBuilder.Application.Interfaces
{
    // Step 2: Service interface for local, offline CV text suggestions.
    public interface ISuggestionService
    {
        Task<List<string>> GenerateBulletPointsAsync(string jobTitle, string company);
        Task<string> GenerateSummaryAsync(List<string> skills);
    }
}
