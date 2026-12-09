using HelseId.Library.Models;
using HelseId.Samples.Models;

namespace HelseId.Samples.ClientCredentials.Interfaces;

public interface IApiConsumer
{ 
    Task<ApiResponse?> CallApiWithDPoPToken(string apiUrl, AccessTokenResponse accessToken);
}
