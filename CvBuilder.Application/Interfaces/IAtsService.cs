using CvBuilder.Application.DTOs;

namespace CvBuilder.Application.Interfaces
{
    // Step 2: Service interface for checking how well a CV matches a job description.
    public interface IAtsService
    {
        Task<AtsResultDto> AnalyzeAsync(CvDto cv, string jobDescription);
    }
}
