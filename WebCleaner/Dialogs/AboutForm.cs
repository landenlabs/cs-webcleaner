// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Reflection;

namespace WebCleanerNS;

/// <summary>
/// About dialog: LanDen Labs animation, version, copyright, license, and links to the website and GitHub.
/// </summary>
internal sealed class AboutForm : Form
{
    private const string HomeUrl = "https://landenlabs.com/";
    private const string GitHubUrl = "https://github.com/landenlabs/cs-webcleaner";
    private const string LicenseUrl = "https://www.apache.org/licenses/LICENSE-2.0";

    private readonly ToolTip _toolTip = new();
    private readonly Font _titleFont = new("Segoe UI", 13F, FontStyle.Bold);
    private readonly Stream _logoStream;    // GDI+ reads frames from it for as long as the image lives
    private readonly Image _logo;
    private readonly TableLayoutPanel _layout;

    public AboutForm()
    {
        Assembly assembly = typeof(AboutForm).Assembly;
        _logoStream = assembly.GetManifestResourceStream("landenlabs_400.gif")!;
        _logo = Image.FromStream(_logoStream);

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "About WebCleaner";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        _layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Location = new Point(12, 12),
        };

        // PictureBox plays animated images by itself.
        AddRow(new PictureBox
        {
            Image = _logo,
            Size = _logo.Size,
            SizeMode = PictureBoxSizeMode.Zoom,
            AccessibleName = "LanDen Labs",
        }, 0);
        AddLabel(Program.NameAndVersion, 10, _titleFont);
        AddLabel("Compare and sync a web site with a local copy, and verify its links", 2);
        AddLabel(assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? "", 10);
        AddLink("Licensed under the Apache License 2.0", "Apache License 2.0", LicenseUrl, 2);
        AddLink("Website: landenlabs.com", "landenlabs.com", HomeUrl, 10);
        AddLink("GitHub: landenlabs/cs-webcleaner", "landenlabs/cs-webcleaner", GitHubUrl, 2);

        Button okButton = new()
        {
            Text = "OK",
            Size = new Size(90, 28),
            DialogResult = DialogResult.OK,
            UseVisualStyleBackColor = true,
        };
        AddRow(okButton, 14);
        AcceptButton = okButton;
        CancelButton = okButton;

        Controls.Add(_layout);
        ActiveControl = okButton;    // rather than the first link; must be on the form already
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Add a control, centered, below the others.</summary>
    private void AddRow(Control control, int topMargin)
    {
        control.Anchor = AnchorStyles.None;
        control.Margin = new Padding(0, topMargin, 0, 2);
        _layout.Controls.Add(control, 0, _layout.RowCount++);
    }

    private void AddLabel(string text, int topMargin, Font? font = null)
    {
        Label label = new() { Text = text, AutoSize = true, UseMnemonic = false };
        if (font is not null)
            label.Font = font;
        AddRow(label, topMargin);
    }

    /// <summary>Add a line of text of which one part is a link.</summary>
    private void AddLink(string text, string linkText, string url, int topMargin)
    {
        LinkLabel link = new()
        {
            Text = text,
            LinkArea = new LinkArea(text.IndexOf(linkText, StringComparison.Ordinal), linkText.Length),
            AutoSize = true,
            UseMnemonic = false,
        };
        link.LinkClicked += (_, _) => Shell.OpenUrl(this, url);
        _toolTip.SetToolTip(link, url);
        AddRow(link, topMargin);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);    // first, so that the picture box stops the animation
        if (disposing)
        {
            _toolTip.Dispose();
            _titleFont.Dispose();
            _logo.Dispose();
            _logoStream.Dispose();
        }
    }
}
