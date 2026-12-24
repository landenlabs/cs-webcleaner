// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace WebCleanerNS.Core;

/// <summary>
/// Settings kept in the registry of the current user. FTP passwords are encrypted for the Windows account.
/// </summary>
public sealed class AppSettings
{
    private const string RootKey = @"Software\WebCleaner";
    private const string WebKey = "web";
    private const string FtpKey = "ftp";
    private const string DirKey = "dir";

    public List<string> Urls { get; } = [];
    public List<string> Directories { get; } = [];
    public List<FtpProfile> FtpProfiles { get; } = [];
    public string LastFtpProfile { get; set; } = "";

    public static AppSettings Load()
    {
        AppSettings settings = new();
        using RegistryKey? root = Registry.CurrentUser.OpenSubKey(RootKey);
        if (root is null)
            return settings;

        settings.Urls.AddRange(ReadList(root, WebKey));
        settings.Directories.AddRange(ReadList(root, DirKey));
        settings.LastFtpProfile = root.GetValue("LastFtp") as string ?? "";

        using RegistryKey? ftp = root.OpenSubKey(FtpKey);
        if (ftp is not null)
        {
            foreach (string name in ftp.GetSubKeyNames().Order(StringComparer.Ordinal))
            {
                using RegistryKey? key = ftp.OpenSubKey(name);
                if (key is not null)
                    settings.FtpProfiles.Add(ReadProfile(key));
            }
            // Version 1 stored "name|server|user|password|directory" with the password as plain text.
            // Such entries are read here and replaced by the next save.
            foreach (string value in ReadList(root, FtpKey))
            {
                string[] fields = value.Split('|');
                if (fields.Length >= 5 && settings.FtpProfiles.All(profile => profile.Name != fields[0]))
                {
                    settings.FtpProfiles.Add(new FtpProfile
                    {
                        Name = fields[0], Server = fields[1], User = fields[2],
                        Password = string.Join('|', fields[3..^1]), Directory = fields[^1],
                    });
                }
            }
        }
        return settings;
    }

    public void Save()
    {
        // Another instance may be closing at the same time.
        using Mutex mutex = new(false, @"Local\LanDenLabs.WebCleaner.Settings");
        try
        {
            if (!mutex.WaitOne(TimeSpan.FromSeconds(5)))
                throw new IOException("Another WebCleaner is saving its settings.");
        }
        catch (AbandonedMutexException)
        {
            // The other instance was killed while saving; the mutex is ours now.
        }
        try
        {
            Write();
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private void Write()
    {
        using RegistryKey root = Registry.CurrentUser.CreateSubKey(RootKey);
        WriteList(root, WebKey, Urls);
        WriteList(root, DirKey, Directories);
        root.SetValue("LastFtp", LastFtpProfile);

        using RegistryKey ftp = root.CreateSubKey(FtpKey);
        for (int index = 0; index < FtpProfiles.Count; index++)
        {
            using RegistryKey key = ftp.CreateSubKey(index.ToString("000"));
            WriteProfile(key, FtpProfiles[index]);
        }
        foreach (string name in ftp.GetSubKeyNames().Where(name => !IsIndexBelow(name, FtpProfiles.Count)))
            ftp.DeleteSubKeyTree(name, throwOnMissingSubKey: false);
        foreach (string name in ftp.GetValueNames())        // profiles of version 1, with a readable password
            ftp.DeleteValue(name, throwOnMissingValue: false);
    }

    // Values are overwritten first and the rest is removed after that. Deleting everything first would lose the settings
    // when writing fails.
    private static bool IsIndexBelow(string name, int count) => int.TryParse(name, out int index) && index < count;

    private static List<string> ReadList(RegistryKey root, string name)
    {
        List<string> list = [];
        using RegistryKey? key = root.OpenSubKey(name);
        for (int index = 0; key?.GetValue(index.ToString("000")) is string value; index++)
            list.Add(value);
        return list;
    }

    private static void WriteList(RegistryKey root, string name, List<string> list)
    {
        using RegistryKey key = root.CreateSubKey(name);
        for (int index = 0; index < list.Count; index++)
            key.SetValue(index.ToString("000"), list[index]);
        foreach (string value in key.GetValueNames().Where(value => !IsIndexBelow(value, list.Count)))
            key.DeleteValue(value, throwOnMissingValue: false);
    }

    private static FtpProfile ReadProfile(RegistryKey key)
    {
        return new FtpProfile
        {
            Name = Text(nameof(FtpProfile.Name)),
            Server = Text(nameof(FtpProfile.Server)),
            User = Text(nameof(FtpProfile.User)),
            Password = Unprotect(key.GetValue(nameof(FtpProfile.Password)) as byte[]),
            Directory = Text(nameof(FtpProfile.Directory)),
            Security = Enum.TryParse(Text(nameof(FtpProfile.Security)), out FtpSecurity security) ? security : FtpSecurity.ExplicitTls,
            TrustedCertificate = Text(nameof(FtpProfile.TrustedCertificate)),
        };

        string Text(string name) => key.GetValue(name) as string ?? "";
    }

    private static void WriteProfile(RegistryKey key, FtpProfile profile)
    {
        key.SetValue(nameof(FtpProfile.Name), profile.Name);
        key.SetValue(nameof(FtpProfile.Server), profile.Server);
        key.SetValue(nameof(FtpProfile.User), profile.User);
        key.SetValue(nameof(FtpProfile.Password),
            ProtectedData.Protect(Encoding.UTF8.GetBytes(profile.Password), null, DataProtectionScope.CurrentUser), RegistryValueKind.Binary);
        key.SetValue(nameof(FtpProfile.Directory), profile.Directory);
        key.SetValue(nameof(FtpProfile.Security), profile.Security.ToString());
        key.SetValue(nameof(FtpProfile.TrustedCertificate), profile.TrustedCertificate);
    }

    private static string Unprotect(byte[]? data)
    {
        try
        {
            return data is null ? "" : Encoding.UTF8.GetString(ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser));
        }
        catch (CryptographicException)
        {
            return "";      // settings copied from another account; the password must be entered again
        }
    }
}
