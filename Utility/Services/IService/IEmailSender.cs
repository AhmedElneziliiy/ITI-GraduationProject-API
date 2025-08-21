
using Utility.Helpers;

namespace Utility.Services.IService
{
    public interface IEmailSender
    {
        Task SendEmailAsync(Message email);
    }
}
