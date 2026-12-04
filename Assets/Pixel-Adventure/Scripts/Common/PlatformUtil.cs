public static class PlatformUtil
{
    public static PlatformType Current
    {
        get
        {
#if UNITY_WEBGL
            return PlatformType.Web;
#elif UNITY_ANDROID
            return PlatformType.Mobile;
#else
            return PlatformType.Desktop;   // Windows (và Editor)
#endif
        }
    }
}