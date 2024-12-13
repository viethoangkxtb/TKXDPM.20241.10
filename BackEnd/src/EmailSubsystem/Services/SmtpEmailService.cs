using EmailSubsystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using EmailSubsystem.Templates;
using EmailSubsystem.Exceptions;

namespace EmailSubsystem.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailOptions _options;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(
            IOptions<EmailOptions> options,
            ILogger<SmtpEmailService> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            try
            {
                var message = new MailMessage
                {
                    From = new MailAddress(_options.FromEmail, _options.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };
                message.To.Add(to);

                using var client = new SmtpClient(_options.Host, _options.Port)
                {
                    Credentials = new NetworkCredential(_options.Username, _options.Password),
                    EnableSsl = _options.EnableSsl
                };

                await client.SendMailAsync(message);
                _logger.LogInformation("Email sent successfully to {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", to);
                throw new EmailException("Failed to send email", ex);
            }
        }

        public async Task SendTemplatedEmailAsync<T>(string to, string templateName, T model)
        {
            try
            {
                var template = GetEmailTemplate(templateName);
                var body = RenderTemplate(template, model);
                await SendEmailAsync(to, template.Subject, body, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send templated email to {To}", to);
                throw new EmailException("Failed to send templated email", ex);
            }
        }

        private EmailTemplate GetEmailTemplate(string templateName)
        {
            // Hardcoded templates for now, can be moved to database or file system later
            var templates = new Dictionary<string, EmailTemplate>
            {
                ["VerifyEmail"] = new EmailTemplate
                {
                    Name = "VerifyEmail",
                    Subject = "Verify Your Email Address",
                    Body = @"
                        <h2>Welcome to AIMS!</h2>
                        <p>Hello {Name},</p>
                        <p>Please verify your email address by clicking the link below:</p>
                        <a href='{VerificationLink}'>Verify Email</a>"
                },
                ["OrderConfirmation"] = new EmailTemplate
                {
                    Name = "OrderConfirmation",
                    Subject = "Order Confirmation",
                    Body = @"
                        <h2>Order Confirmation</h2>
                        <p>Hello {CustomerName},</p>
                        <p>Your order #{OrderId} has been confirmed.</p>
                        <p>Total Amount: ${Total}</p>"
                },
                ["PaymentSuccess"] = new EmailTemplate
                {
                    Name = "PaymentSuccess",
                    Subject = "Payment Successful",
                    Body = @"
                        <h2>Payment Successful</h2>
                        <p>Hello {CustomerName},</p>
                        <p>Your payment for order #{OrderId} was successful.</p>
                        <p>Amount Paid: ${Amount}</p>"
                },
                ["PaymentFailed"] = new EmailTemplate
                {
                    Name = "PaymentFailed",
                    Subject = "Payment Failed",
                    Body = @"
                        <h2>Payment Failed</h2>
                        <p>Hello {CustomerName},</p>
                        <p>Your payment for order #{OrderId} has failed.</p>
                        <p>Amount: ${Amount}</p>
                        <p>Please try again or contact support.</p>"
                }
            };

            if (!templates.ContainsKey(templateName))
                throw new EmailException($"Template {templateName} not found");

            return templates[templateName];
        }

        private string RenderTemplate<T>(EmailTemplate template, T model)
        {
            var body = template.Body;
            foreach (var prop in typeof(T).GetProperties())
            {
                var placeholder = $"{{{prop.Name}}}";
                var value = prop.GetValue(model)?.ToString() ?? "";
                body = body.Replace(placeholder, value);
            }
            return body;
        }
    }
}
