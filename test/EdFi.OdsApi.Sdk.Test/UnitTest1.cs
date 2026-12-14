using EdFi.OdsApi.Sdk.v73.Apis.All;
using EdFi.OdsApi.Sdk.v73.Client;
using EdNexusData.Broker.Connector.EdFiAlliance.EdFi;

namespace EdFi.OdsApi.Sdk.Test;

/// <summary>
/// Runs only when EDFI_BASE_URL points at a live Ed-Fi ODS/API (e.g. http://localhost:8022);
/// otherwise the test is reported as skipped. EDFI_CLIENT_KEY / EDFI_CLIENT_SECRET default to the
/// Ed-Fi sandbox "populated" credentials.
/// </summary>
public sealed class EdFiIntegrationFactAttribute : FactAttribute
{
    public EdFiIntegrationFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EDFI_BASE_URL")))
        {
            Skip = "Set EDFI_BASE_URL (and optionally EDFI_CLIENT_KEY / EDFI_CLIENT_SECRET) to run against a live Ed-Fi API.";
        }
    }
}

public class UnitTest1
{
    [EdFiIntegrationFact]
    public async Task Test1()
    {
        var baseUrl = Environment.GetEnvironmentVariable("EDFI_BASE_URL")!.TrimEnd('/');
        var clientKey = Environment.GetEnvironmentVariable("EDFI_CLIENT_KEY") ?? "populated";
        var clientSecret = Environment.GetEnvironmentVariable("EDFI_CLIENT_SECRET") ?? "populatedSecret";

        // TokenRetriever makes the oauth calls.
        var tokenRetriever = new TokenRetriever(baseUrl, clientKey, clientSecret);

        // Retrieve token
        var retrievedToken = await tokenRetriever.ObtainNewBearerToken();
        _ = retrievedToken ?? throw new ArgumentNullException($"Unable to retrieve token for {baseUrl} / {nameof(retrievedToken)}");

        // Plug OAuth access token. Tokens will need to be refreshed when they expire
        var configuration = new Configuration()
        {
            AccessToken = retrievedToken,
            BasePath = $"{baseUrl}/data/v3"
        };

        var studentName = "Solis";

        var edfiStudentsApi = new StudentsApi(configuration);
        var edfiResults = await edfiStudentsApi.GetStudentsAsync(); // firstName: studentName
        edfiResults.AddRange(await edfiStudentsApi.GetStudentsAsync(lastSurname: studentName));
        edfiResults.AddRange(await edfiStudentsApi.GetStudentsAsync(studentUniqueId: studentName));

        Assert.True(edfiResults.Count > 0, "EdFi results should be greater than 0.");
    }
}
