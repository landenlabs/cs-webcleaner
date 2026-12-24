// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Net;
using System.Text;

namespace WebCleanerNS.Core;

/// <summary>
/// Summary of a web scan as an HTML page.
/// </summary>
public static class WebReport
{
    private const int MaxRows = 2000;

    public static string Build(Uri site, IReadOnlyCollection<WebLink> links, bool isComplete)
    {
        List<WebLink> broken = [.. links.Where(link => link.State == LinkState.Broken).OrderBy(link => link.Page, StringComparer.Ordinal)];
        StringBuilder html = new();
        html.Append("""
            <!DOCTYPE html>
            <html><head><meta charset="utf-8"><title>Web report</title>
            <style>
              body { font: 14px "Segoe UI", sans-serif; background: linear-gradient(90deg, #fff, #c0cfe2); margin: 16px; }
              h1 { background: #505c8f; color: #fff; padding: 12px; font-size: 20px; }
              table { border-collapse: collapse; background: #fff; margin-bottom: 20px; }
              td, th { border: 1px solid #888; padding: 4px 8px; text-align: left; overflow-wrap: anywhere; }
              .n { text-align: right; }
              .k { white-space: nowrap; }
            </style></head><body><h1>Web Summary Report</h1>
            """);

        html.Append("<table>");
        Row("Site", site.AbsoluteUri);
        Row("Date", DateTime.Now.ToString("f"));
        if (!isComplete)
            Row("Note", "The scan was aborted; this report is incomplete.");
        html.Append("</table><table>");
        Count("Links", links.Count);
        Count("On this site", links.Count(link => link.IsInSite));
        Count("Other sites", links.Count(link => !link.IsInSite));
        Count("Images", links.Count(link => link.Zone == LinkZone.Image));
        Count("OK", links.Count(link => link.State == LinkState.Ok));
        Count("Broken", broken.Count);
        Count("Refused by the server", links.Count(link => link.State == LinkState.Refused));
        Count("Not checked", links.Count(link => link.State is LinkState.Ignored or LinkState.NotChecked));
        html.Append("</table>");

        if (broken.Count != 0)
        {
            html.Append("<h2>Broken links</h2><table><tr><th>Link</th><th>Status</th><th>First found on</th></tr>");
            foreach (WebLink link in broken.Take(MaxRows))
                html.Append($"<tr><td>{Encode(link.Url.AbsoluteUri)}</td><td>{Encode(link.Status)}</td><td>{Encode(link.Page)}</td></tr>");
            html.Append("</table>");
            if (broken.Count > MaxRows)
                html.Append($"<p>and {broken.Count - MaxRows:N0} more, see the list.</p>");
        }
        return html.Append("</body></html>").ToString();

        void Row(string name, string value) => html.Append($"<tr><td class=\"k\">{name}</td><td>{Encode(value)}</td></tr>");
        void Count(string name, int value) => html.Append($"<tr><td class=\"k\">{name}</td><td class=\"n\">{value:N0}</td></tr>");
        static string Encode(string text) => WebUtility.HtmlEncode(text);
    }
}
