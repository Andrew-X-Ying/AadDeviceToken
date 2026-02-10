using AadDeviceToken.Netapi32Natives;
using Windows.Security.Authentication.Web.Core;
using Windows.Security.Credentials;

namespace AadDeviceToken;

public static class DeviceTokenHelper
{
    public const string ClientId = "278dea5f-5747-4ebb-99b9-152f6ba77cfc"; //DevBoxAgent
    public const string ResourceId = "b0d74038-15bf-4ce2-9b95-54152b6a4222"; // AMS

    public static async Task<string> GetTokenAsync(string clientId, string resourceId)
    {
        Console.WriteLine($"Generating device token. ClientId = {clientId}, resourceId = {resourceId}.");

        NativeMethods.PDSREG_JOIN_INFO tenantInfo = NativeMethods.GetTenantInformation();

        string webAccountProviderId = $"https://{tenantInfo.pszIdpDomain}";
        WebAccountProvider provider = await WebAuthenticationCoreManager.FindSystemAccountProviderAsync(webAccountProviderId);
        var webTokenRequest = new WebTokenRequest(provider, scope: string.Empty, clientId);
        webTokenRequest.Properties.Add("resource", resourceId);
        webTokenRequest.Properties.Add("client_TokenType", "DeviceAuth");

        WebTokenRequestResult webTokenRequestResult = await WebAuthenticationCoreManager.GetTokenSilentlyAsync(webTokenRequest);
        WebTokenResponse webTokenResponse = webTokenRequestResult?.ResponseData?[0];

        if (webTokenRequestResult?.ResponseStatus == WebTokenRequestStatus.Success)
        {
            if (webTokenResponse != null && !string.IsNullOrWhiteSpace(webTokenResponse.Token))
            {
                return webTokenResponse.Token;
            }
            else
            {
                throw new InvalidDataException();
            }
        }
        else
        {
            string message = $"Failed to get device auth token. ResponseStatus:{webTokenRequestResult?.ResponseStatus}," +
                $"ResponseErrorCode: {webTokenRequestResult?.ResponseError?.ErrorCode}, ResponseErrorMsg:{webTokenRequestResult?.ResponseError?.ErrorMessage}," +
                $"ProviderErrorMessage: {webTokenResponse?.ProviderError?.ErrorMessage}";
            throw new InvalidDataException(message);
        }
    }
}

