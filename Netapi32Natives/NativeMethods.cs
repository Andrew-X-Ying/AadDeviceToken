using System.Runtime.InteropServices;

namespace AadDeviceToken.Netapi32Natives;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "<Pending>")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1815:Override equals and operator equals on value types", Justification = "<Pending>")]
internal static class NativeMethods
{
    [DllImport("Netapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern int NetGetAadJoinInformation(string pcszTenantId, ref IntPtr pJoinInfo);

    [DllImport("Netapi32.dll", CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern void NetFreeAadJoinInformation(IntPtr pJoinInfo);

    public enum DSREG_JOIN_TYPE
    {
        DSREG_UNKNOWN_JOIN = 0,
        DSREG_DEVICE_JOIN = 1,
        DSREG_WORKPLACE_JOIN = 2,
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PDSREG_JOIN_INFO
    {
        public DSREG_JOIN_TYPE joinType;

        public IntPtr pJoinCertificate;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszDeviceId;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszIdpDomain;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszTenantId;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszJoinUserEmail;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszTenantDisplayName;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszMdmEnrollmentUrl;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszMdmTermsOfUseUrl;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszMdmComplianceUrl;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string pszUserSettingSyncUrl;

        public IntPtr pUserInfo;
    }

    public static PDSREG_JOIN_INFO GetTenantInformation()
    {
        const int HResultSuccess = 0;

        IntPtr pJoinInfo = IntPtr.Zero;

        try
        {
            int hr = NetGetAadJoinInformation(string.Empty, ref pJoinInfo);
            if (hr != HResultSuccess || pJoinInfo == IntPtr.Zero)
            {
                throw new InvalidOperationException();
            }

            return Marshal.PtrToStructure<PDSREG_JOIN_INFO>(pJoinInfo);
        }
        finally
        {
            if (pJoinInfo != IntPtr.Zero)
            {
                NetFreeAadJoinInformation(pJoinInfo);
            }
        }
    }
}
