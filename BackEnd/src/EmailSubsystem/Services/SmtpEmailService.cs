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

        public async Task SendTemplatedEmailAsync<T>(string to, string templateName, T model, List<EmailAttachment>? attachments = null)
        {
            try
            {
                var template = GetEmailTemplate(templateName);
                var body = RenderTemplate(template, model);

                var message = new MailMessage
                {
                    From = new MailAddress(_options.FromEmail, _options.FromName),
                    Subject = template.Subject,
                    Body = body,
                    IsBodyHtml = true
                };
                message.To.Add(to);

                // Add attachments if any
                if (attachments != null && attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        var memoryStream = new MemoryStream(attachment.Content);
                        message.Attachments.Add(new Attachment(memoryStream, attachment.FileName, attachment.ContentType));
                    }
                }

                using var client = new SmtpClient(_options.Host, _options.Port)
                {
                    Credentials = new NetworkCredential(_options.Username, _options.Password),
                    EnableSsl = _options.EnableSsl
                };

                await client.SendMailAsync(message);
                _logger.LogInformation("Email sent successfully to {To} with template {TemplateName}", to, templateName);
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
                ["OrderConfirmed"] = new EmailTemplate
                {
                    Name = "OrderConfirmed",
                    Subject = "Your Order Has Been Placed Successfully",
                    Body = @"
                <h2>Order Confirmation</h2>
                <p>Hello {CustomerName},</p>
                <p>Thank you for your order! Your order #{OrderId} has been placed successfully.</p>
                
                <h3>Order Details:</h3>
                <table style='width:100%; border-collapse: collapse;'>
                    <thead>
                        <tr style='background-color: #f8f9fa;'>
                            <th style='padding: 12px; border: 1px solid #dee2e6;'>Product</th>
                            <th style='padding: 12px; border: 1px solid #dee2e6;'>Image</th>
                            <th style='padding: 12px; border: 1px solid #dee2e6;'>Quantity</th>
                            <th style='padding: 12px; border: 1px solid #dee2e6;'>Price</th>
                            <th style='padding: 12px; border: 1px solid #dee2e6;'>Total</th>
                        </tr>
                    </thead>
                    <tbody>
                        {OrderItems}
                    </tbody>
                    <tfoot>
                        <tr>
                            <td colspan='4' style='text-align: right; padding: 12px; border: 1px solid #dee2e6;'><strong>Subtotal:</strong></td>
                            <td style='padding: 12px; border: 1px solid #dee2e6;'>{SubTotal} vnd</td>
                        </tr>
                        <tr>
                            <td colspan='4' style='text-align: right; padding: 12px; border: 1px solid #dee2e6;'><strong>VAT:</strong></td>
                            <td style='padding: 12px; border: 1px solid #dee2e6;'>{VAT} vnd</td>
                        </tr>
                        <tr>
                            <td colspan='4' style='text-align: right; padding: 12px; border: 1px solid #dee2e6;'><strong>Shipping Fee:</strong></td>
                            <td style='padding: 12px; border: 1px solid #dee2e6;'>{ShippingFee} vnd</td>
                        </tr>
                        <tr>
                            <td colspan='4' style='text-align: right; padding: 12px; border: 1px solid #dee2e6;'><strong>Total:</strong></td>
                            <td style='padding: 12px; border: 1px solid #dee2e6;'><strong>{Total} vnd</strong></td>
                        </tr>
                    </tfoot>
                </table>

                <p>You can view your order details here: <a href='{OrderUrl}'>View Order Details</a></p>
                <p>To cancel this order, click this link: <a style='color: red' href='{CancellationUrl}'> Cancel</a></p>
                <p>Thank you for shopping with us!</p>"
                },
                ["PaymentSuccess"] = new EmailTemplate
                {
                    Name = "PaymentSuccess",
                    Subject = "Payment Successful for Order #{OrderId}",
                    Body = @"
                    <h2>Payment Successful</h2>
                    <p>Hello {CustomerName},</p>
                    <p>Your payment for order #{OrderId} has been processed successfully.</p>
                    <p>Total Amount Paid: {Amount} vnd</p>
                    <p>Please find your invoice attached to this email.</p>
                    <p>You can view your order details here: <a href='{OrderUrl}'>View Order Details</a></p>
                    <p>Thank you for your business!</p>"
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
