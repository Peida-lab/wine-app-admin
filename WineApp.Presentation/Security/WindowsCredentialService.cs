using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WineApp.Presentation.Security;

public static partial class WindowsCredentialService
{
    private const string CredentialTarget = "WineApp.Api.WriteKey";
    private const uint CredentialTypeGeneric = 1;
    private const int ErrorNotFound = 1168;

    public static string GetWriteApiKey()
    {
        if (CredRead(
            CredentialTarget,
            CredentialTypeGeneric,
            0,
            out var credentialPointer) == 0)
        {
            var error = Marshal.GetLastPInvokeError();

            if (error == ErrorNotFound)
            {
                throw new InvalidOperationException(
                    "API-nyckeln saknas i Windows Credential Manager.");
            }

            throw new Win32Exception(error);
        }

        try
        {
            var credential =
                Marshal.PtrToStructure<Credential>(credentialPointer);

            if (credential.CredentialBlob == IntPtr.Zero ||
                credential.CredentialBlobSize == 0 ||
                credential.CredentialBlobSize % 2 != 0)
            {
                throw new InvalidOperationException(
                    "Den sparade API-nyckeln är ogiltig.");
            }

            var apiKey = Marshal.PtrToStringUni(
                credential.CredentialBlob,
                checked((int)(credential.CredentialBlobSize / 2)));

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Den sparade API-nyckeln är tom.");
            }

            return apiKey;
        }
        finally
        {
            CredFree(credentialPointer);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Credential
    {
        public uint Flags;
        public uint Type;
        public IntPtr TargetName;
        public IntPtr Comment;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public IntPtr TargetAlias;
        public IntPtr UserName;
    }

    [LibraryImport(
        "Advapi32.dll",
        EntryPoint = "CredReadW",
        SetLastError = true,
        StringMarshalling = StringMarshalling.Utf16)]
    private static partial int CredRead(
        string target,
        uint type,
        uint flags,
        out IntPtr credentialPointer);

    [LibraryImport("Advapi32.dll")]
    private static partial void CredFree(
        IntPtr credentialPointer);
}