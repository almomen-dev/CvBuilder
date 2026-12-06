namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO containing the ATS keyword analysis results.
    public class AtsResultDto
    {
        // Overall match percentage from 0 to 100
        public int Score { get; set; }

        // Keywords found in the job description that were missing from the CV
        public List<string> MissingKeywords { get; set; } = new List<string>();

        // Helpful suggestions or structural warnings about the CV
        public List<string> Warnings { get; set; } = new List<string>();
    }
}
