namespace CvBuilder.Application.Interfaces
{
    // Step 2: Service interface for checking Free vs Premium SaaS user limits.
    public interface IUserTierService
    {
        Task<bool> IsPremiumAsync(string userId);
        Task<bool> CanUseTemplateAsync(string userId, int templateId);
        Task<bool> CanCreateMoreCvsAsync(string userId);
    }
}
