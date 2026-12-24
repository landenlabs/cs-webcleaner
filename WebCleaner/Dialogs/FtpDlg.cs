// Copyright (c) 2026 LanDen Labs - Dennis Lang

using WebCleanerNS.Core;

namespace WebCleanerNS;

/// <summary>
/// FTP configuration. Works on a copy of the profiles, so that Cancel leaves them alone.
///
/// Author: Dennis Lang - 2011
/// https://landenlabs.com/
/// </summary>
internal sealed partial class FtpDlg : Form
{
    private readonly List<FtpProfile> _profiles;

    public FtpDlg(IEnumerable<FtpProfile> profiles, string selectedName)
    {
        InitializeComponent();
        titleBg.Parent = title;     // the white text over the dark one makes a shadow
        titleBg.Location = new Point(2, 2);
        Text = $"FTP Cfg {Program.NameAndVersion}";
        // In the order of FtpSecurity
        securityCombo.Items.AddRange(["FTPS (recommended)", "FTPS - implicit TLS", "FTP - not encrypted"]);
        securityCombo.SelectedIndex = 0;

        _profiles = [.. profiles];
        FillCombo(selectedName);
    }

    public IReadOnlyList<FtpProfile> Profiles => _profiles;

    /// <summary>The accepted profile.</summary>
    public FtpProfile? Selected { get; private set; }

    private void FillCombo(string selectedName)
    {
        ftpCombo.Items.Clear();
        foreach (FtpProfile profile in _profiles)
            ftpCombo.Items.Add(profile.Name);
        if (_profiles.Count != 0)
            ftpCombo.SelectedIndex = Math.Max(0, _profiles.FindIndex(profile => profile.Name == selectedName));
    }

    private void ftpCombo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        FtpProfile profile = _profiles[ftpCombo.SelectedIndex];
        nameTx.Text = profile.Name;
        serverTx.Text = profile.Server;
        userTx.Text = profile.User;
        passwordTx.Text = profile.Password;
        directoryTx.Text = profile.Directory;
        securityCombo.SelectedIndex = (int)profile.Security;
    }

    /// <summary>Add the entered profile, or replace the one with the same name.</summary>
    private FtpProfile? AddProfile()
    {
        string server = serverTx.Text.Trim();
        if (server.Length == 0)
        {
            MessageBox.Show(this, "Enter the name or address of the FTP server.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            serverTx.Focus();
            return null;
        }

        string name = nameTx.Text.Trim() is { Length: > 0 } text ? text : server;
        int index = _profiles.FindIndex(profile => profile.Name == name);
        FtpProfile entered = new()
        {
            Name = name,
            Server = server,
            User = userTx.Text.Trim(),
            Password = passwordTx.Text,
            Directory = directoryTx.Text.Trim(),
            Security = (FtpSecurity)securityCombo.SelectedIndex,
            // The accepted certificate belongs to the server.
            TrustedCertificate = index >= 0 && _profiles[index].Server == server ? _profiles[index].TrustedCertificate : "",
        };
        if (index >= 0)
            _profiles[index] = entered;
        else
            _profiles.Insert(0, entered);
        FillCombo(name);
        return entered;
    }

    private void addBtn_Click(object? sender, EventArgs e) => AddProfile();

    private void delBtn_Click(object? sender, EventArgs e)
    {
        if (ftpCombo.SelectedIndex < 0)
            return;
        _profiles.RemoveAt(ftpCombo.SelectedIndex);
        if (_profiles.Count == 0)
            nameTx.Text = serverTx.Text = userTx.Text = passwordTx.Text = directoryTx.Text = "";
        FillCombo("");
    }

    private void acceptBtn_Click(object? sender, EventArgs e)
    {
        Selected = AddProfile();
        if (Selected is null)
            DialogResult = DialogResult.None;       // keep the dialog open
    }
}
