using HelseId.Samples.Common.Models;
using HelseId.Samples.Models;

namespace HelseId.Samples.Common.Interfaces.ApiConsumers;

public interface IApiConsumer
{
    Task<ApiResponse?> CallApiWithDPoPToken(HttpClient httpClient, string apiUrl, string accessToken);
}
