namespace HelseId.Samples.ClientCredentials;

public static class ConfigurationValues
{
    public static string IssuerUri { get; set; } = "https://helseid-sts.test.nhn.no";

    // Audience and scopes for using the 'regular' sample API:
    public const string SampleApiNameAudience = "nhn:test-public-samplecode";

    public const string ClientCredentialsScopeForSampleApi = $"{SampleApiNameAudience}/client-credentials";

    // Port numbers for the different sample APIs
    public const int SampleApiPort = 5081;

    // URLS and resource parameter (url fragment) for the use of the sample API for the client credentials project
    public const string SampleApiMachineClientResource = "machine-clients/greetings";

    public static readonly string SampleApiUrlForM2M = $"https://localhost:{SampleApiPort}/{SampleApiMachineClientResource}";

    // If used, the child organization number (underenhet) must match a number in the client's whitelist as it's held by HelseID:
    public const string GranfjelldalKommuneOrganizationNumber = "999977774";
    public const string GranfjelldalKommuneChildOrganizationNumber1 = "999977776";
    public const string GranfjelldalKommuneChildOrganizationNumber2 = "999977775";

    // ----------------------------------------------------------------------------------------------------------------------
    // The private key JWK match the public key in HelseID that are attached to the corresponding client configuration:
    // ----------------------------------------------------------------------------------------------------------------------
    // In a production scenario, a private key MUST be secured inside the client, and should NOT be set in the source code.
    // ----------------------------------------------------------------------------------------------------------------------
    public static readonly string ClientCredentialsSampleRsaPrivateKeyJwk = """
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

    // -----------------------------------------------------------------------------------------------------------------
    // Client IDs:
    // -----------------------------------------------------------------------------------------------------------------
    // In HelseID, the client id is normally set as a GUID, here we have named it for better readability
    // -----------------------------------------------------------------------------------------------------------------
    public const string ClientCredentialsSampleClientId = "helseid-sample-client-credentials-for-multitenant-app";

    // -----------------------------------------------------------------------------------------------------------------
    // Client scopes:
    // -----------------------------------------------------------------------------------------------------------------

    public const string ClientCredentialsSampleScope = $"{ClientCredentialsScopeForSampleApi}";
}