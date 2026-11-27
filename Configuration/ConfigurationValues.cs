using Microsoft.IdentityModel.Tokens;
using SecurityKey = HelseId.Samples.Common.Configuration.SecurityKey;

namespace HelseID.Samples.Configuration;

public static class ConfigurationValues
{
    // The URL for HelseID (may be set as an environment variable)
    private static readonly string? IssuerUriFromEnvironment = Environment.GetEnvironmentVariable("PrivateHelseIdUrl");
    public static string IssuerUri { get;  } = IssuerUriFromEnvironment ?? "https://helseid-sts.test.nhn.no";

    // Audience and scopes for using the 'regular' sample API:
    public const string SampleApiNameAudience = "nhn:test-public-samplecode";

    public const string ClientCredentialsScopeForSampleApi = $"{SampleApiNameAudience}/client-credentials";

    public const string AuthorizationCodeScopeForSampleApi = $"{SampleApiNameAudience}/authorization-code";

    // Audience and scope for using the sample API that uses token exchange:
    public const string SampleTokenExchangeApiAudience = "nhn:test-public-samplecode-for-token-exchange";

    public const string TokenExchangeApiScope = $"{SampleTokenExchangeApiAudience}/token-exhange-endpoint";

    // Audiences and scopes for using the sample API for the resource indicator sample:
    public const string SampleApiForResourceIndicators1Audience = "nhn:test-public-sample-api-1";
    public const string SampleApiForResourceIndicators2Audience = "nhn:test-public-sample-api-2";

    public const string SampleApiForResourceIndicators1Scope = $"{SampleApiForResourceIndicators1Audience}/some-scope";
    public const string SampleApiForResourceIndicators2Scope = $"{SampleApiForResourceIndicators2Audience}/some-scope";

    // HelseID security level claim
    public const string HelseIdSecurityLevelClaim = "helseid://claims/identity/security_level";

    // HelseID scopes defined at https://helseid.atlassian.net/wiki/spaces/HELSEID/pages/5603417/Scopes
    private const string GeneralHelseIdScopes = "helseid://scopes/identity/pid helseid://scopes/hpr/hpr_number helseid://scopes/identity/network helseid://scopes/identity/security_level";

    // Port numbers for the different sample APIs
    public const int SampleApiPort = 5081;

    public const int SampleApiForResourceIndicators1Port = 5082;

    public const int SampleApiForResourceIndicators2Port = 5083;

    public const int SampleApiForTokenExchangePort = 5092;

    // Port number for the API Access project
    public const int ApiAccessWebServerPort = 5151;

    // Port number for the Test Token Proxy project
    public const int TestTokenProxyServerPort = 5152;

    // URLS and resource parameters (url fragments) for the use of the sample APIs for the API access project
    public const string AuthCodeClientResource = "user-login-clients/greetings";
    public const string TokenExchangeResource = "token-exchange-clients/greetings";
    public const string ResourceIndicatorsResource1 = "resource-indicator-client-1/greetings";
    public const string ResourceIndicatorsResource2 = "resource-indicator-client-2/greetings";

    public const string TestTokenProxyResource = "test-token";

    public static readonly string SampleApiUrl = $"https://localhost:{SampleApiPort}/{AuthCodeClientResource}";
    public static readonly string SampleApiUrlForTokenExchange = $"https://localhost:{SampleApiForTokenExchangePort}/{TokenExchangeResource}";
    public static readonly string SampleApiUrlForResourceIndicators1 = $"https://localhost:{SampleApiForResourceIndicators1Port}/{ResourceIndicatorsResource1}";
    public static readonly string SampleApiUrlForResourceIndicators2 = $"https://localhost:{SampleApiForResourceIndicators2Port}/{ResourceIndicatorsResource2}";

    public static readonly string TestTokenProxyUrl = $"https://localhost:{TestTokenProxyServerPort}/{TestTokenProxyResource}";

    // URLS and resource parameter (url fragment) for the use of the sample API for the client credentials project
    public const string SampleApiMachineClientResource = "machine-clients/greetings";

    public static readonly string SampleApiUrlForM2M = $"https://localhost:{SampleApiPort}/{SampleApiMachineClientResource}";

    // If used, the child organization number (underenhet) must match a number in the client's whitelist as it's held by HelseID:
    public const string GranfjelldalKommuneOrganizationNumber = "999977774";
    public const string GranfjelldalKommuneOrganizationName = "Granfjelldal kommune";
    public const string GranfjelldalKommuneChildOrganizationNumber1 = "999977776";
    public const string GranfjelldalKommuneChildOrganizationName1 = "Granfjelldal kommune bo- og omsorgssenter";
    public const string GranfjelldalKommuneChildOrganizationNumber2 = "999977775";
    public const string GranfjelldalKommuneChildOrganizationName2 = "Granfjelldal kommune legekontor";

    public const string SupplierOrganizationNumber = "313745392";
    public const string SupplierOrganizationName = "Acme EPJ";
    public const string HansensLegekontorOrganizationNumber = "313325016";
    public const string HansensLegekontorOrganizationName = "Hansens legekontor AS";
    public const string FlaksvaagoeyKommuneOrganizationNumber = "312232324";
    public const string FlaksvaagoeyKommuneOrganizationName = "Flaksvågøy kommune";
    public const string FlaksvaagoeyKommuneChildOrganizationNumber = "312232326";
    public const string FlaksvaagoeyKommuneChildOrganizationName = "Flaksvågøy kommune bo- og omsorgssenter";

    // ----------------------------------------------------------------------------------------------------------------------
    // These private key JWKs match the public keys in HelseID that are attached to the corresponding client configurations:
    // ----------------------------------------------------------------------------------------------------------------------
    // In a production scenario, a private key MUST be secured inside the client, and NOT be set in source code.
    // In this (test) case, the clients also share a private key.
    // In a production environment, all clients must have separate keys.
    // ----------------------------------------------------------------------------------------------------------------------
    private const string GeneralPrivateRsaKey = """
                                                {
                                                    "p": "6jFqT6W3-vxJuXXn44PpiY609dL-nd01ruQ5QB2ywv2yLgURq6Nfhv36iQ3WetvAPrBz3v0szYErABEsxAQozZ8ccNIdTqjX-838D_i7NJbF0hK0HqUrit7GnFd9hrvESEiGF-L-exMpzRQMYapWDpnI_R4y0L1HeyTSDRgu9j0",
                                                    "kty": "RSA",
                                                    "q": "16_JIzQcvdzdhgV8m0lZAhFyQD5ymwaK3PnA5oZM5vuTGzbkbyZPUN1T9QFxTR0Ql5d7J7z8SY-kFH08Y_ULB5XuL91DTPNXpu0wUu6ANYAhtt-ItuGPjANznMGPSIsGB2ndmpqri0u1ju1B7n9gDg6ySfH5MhWzlT3D-jPZezk",
                                                    "d": "GZzri-BHWqM-wRzzc-Ml1aOEwbDYerfyMWwKXiH_0C3aEGtJY4wrP0LDgGC2XTY6iy6qYqZ3wIAMgQGVaBet1Zx5ihDfqHB2xbqlLpZ5JD7NY0ahIVa6pHr0jffqyldgZZNVIKJeYyMMfG3rLGSh7DRCW8uk90FLxfSGMs-Jz5zpfsfiW9nivyfNSqjVO0e-wfn51IZXkE2vA0K7wtEfJtm4BdHggSbLbFZjCiezW7zdQhw81qyavEOacE2Iz06zr7d5fM6WcKijf9oc3HN78GDwzD9lSVfPj0S-xmpwFxo4gpUFv4EC27ejh8hsQki9fDd0tHid0iEjpv6fwQEeqQ",
                                                    "e": "AQAB",
                                                    "use": "sig",
                                                    "kid": "DJ_ilcE2B2rEIsUgc0QRQs3AdK7c9Va1K42tY_FOUpc",
                                                    "qi": "bA_sJUECXHX0y-3WcOgqYnoavHErOu6a73p3VnJmn7la77NUIlOpUuxfx7BqwTApIZ-vl-2UtIIxjK8gU2To2PDpMNgDdXbeK_AWZAQ7KZDVU_xEI2TbnlIYApRI9q38qg42HcC_0YYaze4ibEAzI1nwGWC8vqtGqjAw_nnRtko",
                                                    "dp": "jQiDOEHZQQmrsEdkBWyMOG27ZorREOqFiLQiEg2QeMLlCbe9w3pYbegHd3_g2Q37gQUsUm5vC7cs2RZ-ufCzTdjy_LJcOeGOaDLNCCVHP81IhlEDLa1UQoYUX1SE4J20_77FGh92F1IcC0d2iV5WAubz1hLYkUJbiLpM0NvudBU",
                                                    "alg": "PS256",
                                                    "dq": "dKloKdpuEWP9jhg5peSueCfnnEgqxR9szMlqRUYvImDA2N9__37BOAP-_W6iUgt-hgAxZPUboM5I-awjlg1cweWex9TuKhkVN_zjPngycL21fqy5zfGDK0BSsF8hmSNZR3lDm_Q9BUMWGRDLsKzEz9WzKbvwBd8nG3olHpgc8kE",
                                                    "n": "xVBQEZGGMz_nk3q9WVLTy8Vc1SEosZ2cknb2WmwiR7bS2P0gwfWoP-pqubgWYtrd3ZDnBpAq8Lb9TQfULSP69ApLxdg5orQXgfUPE1imfY6eD3ubhZyXMDuc_r4otQnTHcpaI7gUsDtUfXc0d5waqBWQExQSWmOez3plb2KT1Ni82kTHPlC_xUlbC4te8gBlmJO3kalvy_6TUC0VD5bK3vV2mVs3RzxYb6eEDokLJJVvcsrFfDEfN3ULLghp8BW_idxQkto5ePc9k6DdH64Tm8eLgn1G72LZaH3yRCQA1OqiLEsERi6uZWMnmPnBhKRMTrckqnSllYJV_9j303kilQ"
                                                }
                                                """;
    private static readonly SecurityKey CommonRsaKey = new(GeneralPrivateRsaKey, SecurityAlgorithms.RsaSsaPssSha256);
    public static readonly SecurityKey ApiAccessSampleRsaPrivateKeyJwk = CommonRsaKey;
    public static readonly SecurityKey ApiAccessSampleForMultiTenantPrivateKeyJwk = CommonRsaKey;
    public static readonly SecurityKey TokenExchangeSubjectRsaPrivateKeyJwk = CommonRsaKey;
    public static readonly SecurityKey TokenExchangeActorRsaPrivateKeyJwk = CommonRsaKey;
    public static readonly SecurityKey ApiAccessWithRequestObjectSampleRsaPrivateKeyJwk = CommonRsaKey;
    public static readonly SecurityKey ApiAccessResourceIndicatorRsaPrivateKeyJwk = CommonRsaKey;
    public static readonly SecurityKey UserAuthenticationPrivateKeyJwk = CommonRsaKey;

    // -----------------------------------------------------------------------------------------------------------------
    // Client IDs:
    // -----------------------------------------------------------------------------------------------------------------
    // In HelseID, these are normally set as GUIDS, here we have named them for better readability
    // -----------------------------------------------------------------------------------------------------------------
    public const string ApiAccessSampleClientId = "helseid-sample-api-access";
    public const string ApiAccessSampleClientIdForMultiTenantApp = "helseid-sample-api-access-for-multitenant-app";
    public const string TokenExchangeSubjectClientId = "helseid-sample-token-exchange-subject-client";
    public const string TokenExchangeActorClientId = "helseid-sample-token-exchange-actor-client";
    public const string ApiAccessSampleClientIdWithRequestObject = "helseid-sample-request-objects-console";
    public const string ApiAccessResourceIndicatorClientId = "helseid-sample-resource-indicators";
    public const string UserAuthenticationClientId = "helseid-sample-client-authentication";

    // -----------------------------------------------------------------------------------------------------------------
    // Client scopes:
    // -----------------------------------------------------------------------------------------------------------------

    // Sets both the client credential scope (for claims that the sample API needs) and the client info scope for use against the client info endpoint:
    public const string ClientCredentialsSampleScope = $"{ClientCredentialsScopeForSampleApi}";
    public const string ApiAccessSampleScope = $"openid profile offline_access {AuthorizationCodeScopeForSampleApi} {GeneralHelseIdScopes}";
    public const string ApiAccessSampleScopeForMultiTenantApp = $"openid profile offline_access {AuthorizationCodeScopeForSampleApi} {GeneralHelseIdScopes}";
    public const string TokenExchangeSubjectClientScope = $"openid profile offline_access {TokenExchangeApiScope} {GeneralHelseIdScopes}";
    public const string TokenExchangeActorClientScope = $"{ClientCredentialsScopeForSampleApi}";
    public const string ApiAccessWithRequestObjectSampleScope = $"openid profile offline_access {AuthorizationCodeScopeForSampleApi} {GeneralHelseIdScopes}";
    public const string ApiAccessResourceIndicatorClientScope = $"openid profile offline_access {SampleApiForResourceIndicators1Scope} {SampleApiForResourceIndicators2Scope} {GeneralHelseIdScopes}";
    // No offline_access, this is for user login only:
    public const string UserAuthenticationClientScope = $"openid profile helseid://scopes/identity/pid helseid://scopes/identity/security_level";
}
