using CvBuilder.Application.DTOs;

namespace CvBuilder.Application.Interfaces
{
    // Step 2: Service interface for generating PDF files from a CV DTO.
    public interface IPdfService
    {
        Task<byte[]> GeneratePdfAsync(CvDto cv);
    }
}
