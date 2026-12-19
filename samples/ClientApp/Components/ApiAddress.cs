namespace ClientApp.Components;

/// <summary>
/// The sample API. The Android emulator reaches the host machine at 10.0.2.2.
/// </summary>
internal static class ApiAddress
{
#if ANDROID
    public const string Origin = "http://10.0.2.2:5257";
#else
    public const string Origin = "http://localhost:5257";
#endif
}
