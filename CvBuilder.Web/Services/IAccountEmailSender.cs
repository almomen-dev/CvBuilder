namespace CvBuilder.Web.Services;

public interface IAccountEmailSender
{
    bool IsConfigured { get; }
    Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default);
}
