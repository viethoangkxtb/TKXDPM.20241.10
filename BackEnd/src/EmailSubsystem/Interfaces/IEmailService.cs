using EmailSubsystem.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailSubsystem.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = false);
        Task SendTemplatedEmailAsync<T>(string to, string templateName, T model, List<EmailAttachment>? attachments = null);

    }
}
