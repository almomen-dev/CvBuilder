using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Interfaces;
using CvBuilder.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace CvBuilder.Infrastructure.Services
{
    // Step 2: Checks whether a user is Free or Premium and enforces SaaS limits.
    public class UserTierService : IUserTierService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICvRepository _cvRepository;
        private readonly ITemplateRepository _templateRepository;

        public UserTierService(
            UserManager<ApplicationUser> userManager,
            ICvRepository cvRepository,
            ITemplateRepository templateRepository)
        {
            _userManager = userManager;
            _cvRepository = cvRepository;
            _templateRepository = templateRepository;
        }

        public async Task<bool> IsPremiumAsync(string userId)
        {
            // Step 1: Find the user by ID
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            // Step 2: Return their IsPremium flag
            return user.IsPremium;
        }

        public async Task<bool> CanUseTemplateAsync(string userId, int templateId)
        {
            // Step 1: Load the requested template
            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null)
            {
                return false;
            }

            // Step 2: Free templates are available to everyone
            if (!template.IsPremium)
            {
                return true;
            }

            // Step 3: Premium templates require a Premium subscription
            return await IsPremiumAsync(userId);
        }

        public async Task<bool> CanCreateMoreCvsAsync(string userId)
        {
            // Step 1: Premium users can create unlimited CVs
            if (await IsPremiumAsync(userId))
            {
                return true;
            }

            // Step 2: Free users are limited to 1 CV maximum
            var existingCvs = await _cvRepository.GetAllByUserIdAsync(userId);
            return existingCvs.Count < 1;
        }
    }
}
