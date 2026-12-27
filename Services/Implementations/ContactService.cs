using Amrutdhara.API.Models;
using Amrutdhara.API.Services.Interfaces;
using System.Net.Http.Json;
namespace Amrutdhara.API.Services.Implementations;
public sealed class ContactService(
    ILogger<ContactService> logger,
    IConfiguration configuration,
    HttpClient httpClient) : IContactService
{
    public async Task<bool> SubmitAsync(ContactRequest request, CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["Brevo:ApiKey"];
        var senderEmail = configuration["Brevo:SenderEmail"];

        if (string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(senderEmail))
        {
            logger.LogError("Brevo email configuration is missing.");
            return false;
        }

        var payload = new
        {
            sender = new
            {
                name = "Amrut dhara enterprise",
                email = senderEmail
            },
            to = new[]
            {
                new
                {
                    email = "kishan.patel7011@gmail.com"
                }
            },
            replyTo = new
            {
                email = request.Email,
                name = request.FullName
            },
            subject = $"New Enquiry: {request.Subject}",
            textContent =
                $"Name: {request.FullName}\n" +
                $"Email: {request.Email}\n" +
                $"Mobile: {request.Phone}\n" +
                $"Subject: {request.Subject}\n" +
                $"Message: {request.Message}"
        };

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.brevo.com/v3/smtp/email");

        httpRequest.Headers.Add("api-key", apiKey);
        httpRequest.Content = JsonContent.Create(payload);

        try
        {
            var response = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogError(
                    "Brevo returned HTTP {StatusCode}: {Response}",
                    (int)response.StatusCode,
                    responseBody);
                return false;
            }

            logger.LogInformation(
                "Enquiry email sent from {Name} with subject {Subject}",
                request.FullName,
                request.Subject);
            return true;
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Unable to connect to Brevo.");
            return false;
        }
    }
}
