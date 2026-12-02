namespace AgroMG.Mobile.Configuration;

public sealed record MobileServiceSettings(string? ApiBaseUrl, string? SupabaseUrl, string? SupabaseAnonKey)
{
    public const string ApiBaseUrlSetting = "https://192.168.137.1:7005/";

    public const string SupabaseUrlSetting =
        "https://pdyrebqujjbtaoflkpkm.supabase.co";

    public const string SupabaseAnonKeySetting =
        "sb_publishable_PPgEdkSg_JROHL0YqIAXwA_WGmEFfEZ";

    public static MobileServiceSettings FromEnvironment() => new(
        Environment.GetEnvironmentVariable("AGROMG_API_BASE_URL") ?? ApiBaseUrlSetting,
        Environment.GetEnvironmentVariable("AGROMG_SUPABASE_URL") ?? SupabaseUrlSetting,
        Environment.GetEnvironmentVariable("AGROMG_SUPABASE_ANON_KEY") ?? SupabaseAnonKeySetting);

    public Uri GetApiBaseUri() => GetHttpsUri(ApiBaseUrl, "ApiBaseUrlSetting");

    public Uri GetSupabaseBaseUri() => GetHttpsUri(SupabaseUrl, "SupabaseUrlSetting");

    private static Uri GetHttpsUri(string? value, string settingName)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException($"Configura {settingName} con una URL HTTPS válida.");
        }

        return uri.AbsoluteUri.EndsWith('/') ? uri : new Uri(uri.AbsoluteUri + "/");
    }
}
