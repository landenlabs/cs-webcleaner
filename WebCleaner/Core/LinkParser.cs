// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;

namespace WebCleanerNS.Core;

/// <summary>
/// Finds the links in HTML pages and style sheets.
/// </summary>
public static partial class LinkParser
{
    private static readonly HtmlParser Parser = new();

    // element, attribute, zone
    private static readonly (string Selector, string Attribute, LinkZone Zone)[] Sources =
    [
        ("a[href]", "href", LinkZone.Link),
        ("area[href]", "href", LinkZone.Link),
        ("img[src]", "src", LinkZone.Image),
        ("input[type=image][src]", "src", LinkZone.Image),
        ("[background]", "background", LinkZone.Image),
        ("video[poster]", "poster", LinkZone.Image),
        ("script[src]", "src", LinkZone.Script),
        ("video[src]", "src", LinkZone.Media),
        ("audio[src]", "src", LinkZone.Media),
        ("source[src]", "src", LinkZone.Media),
        ("track[src]", "src", LinkZone.Media),
        ("embed[src]", "src", LinkZone.Media),
        ("object[data]", "data", LinkZone.Media),
        ("iframe[src]", "src", LinkZone.Frame),
        ("frame[src]", "src", LinkZone.Frame),
    ];

    [GeneratedRegex("""url\(\s*(?:"([^"]*)"|'([^']*)'|([^)'"\s]+))\s*\)|@import\s+(?:"([^"]*)"|'([^']*)')""", RegexOptions.IgnoreCase)]
    private static partial Regex CssUrl { get; }

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex CssComment { get; }

    public static List<WebLink> ParseHtml(Stream html, Uri pageUrl)
    {
        using IHtmlDocument document = Parser.ParseDocument(html);
        string page = pageUrl.AbsoluteUri;
        Uri baseUrl = document.QuerySelector("base[href]")?.GetAttribute("href") is { } href
            && Resolve(pageUrl, href) is { } documentBase ? documentBase : pageUrl;
        List<WebLink> links = [];

        foreach ((string selector, string attribute, LinkZone zone) in Sources)
        {
            foreach (IElement element in document.QuerySelectorAll(selector))
            {
                Add(element.GetAttribute(attribute), zone, link => zone != LinkZone.Image ? link : link with
                {
                    Alt = element.GetAttribute("alt") ?? "",
                    Width = element.GetAttribute("width") ?? "",
                    Height = element.GetAttribute("height") ?? "",
                });
            }
        }

        foreach (IElement element in document.QuerySelectorAll("link[href]"))
        {
            // preconnect and dns-prefetch name a host, not a file
            string rel = element.GetAttribute("rel")?.ToLowerInvariant() ?? "";
            if (!rel.Contains("preconnect") && !rel.Contains("dns-prefetch"))
                Add(element.GetAttribute("href"), rel.Contains("stylesheet") ? LinkZone.Style : LinkZone.Link);
        }

        foreach (IElement element in document.QuerySelectorAll("img[srcset], source[srcset]"))
        {
            // "small.png 1x, large.png 2x"; data: URLs contain commas and are not files anyway
            string srcset = element.GetAttribute("srcset") ?? "";
            if (srcset.Contains("data:", StringComparison.OrdinalIgnoreCase))
                continue;
            foreach (string candidate in srcset.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                Add(candidate.Split((char[]?)null, 2)[0], LinkZone.Image);
        }

        foreach (IElement element in document.QuerySelectorAll("style"))
            AddCss(element.TextContent);
        foreach (IElement element in document.QuerySelectorAll("[style]"))
            AddCss(element.GetAttribute("style") ?? "");

        return links;

        void Add(string? target, LinkZone zone, Func<WebLink, WebLink>? details = null)
        {
            if (target is not null && Resolve(baseUrl, target) is { } url)
            {
                WebLink link = new(url, page, zone);
                links.Add(details is null ? link : details(link));
            }
        }

        void AddCss(string css) => links.AddRange(ParseCss(css, baseUrl, page));
    }

    public static IEnumerable<WebLink> ParseCss(string css, Uri baseUrl, string page)
    {
        foreach (Match match in CssUrl.Matches(CssComment.Replace(css, "")))
        {
            string target = match.Groups.Values.Skip(1).FirstOrDefault(g => g.Success)?.Value ?? "";
            if (Resolve(baseUrl, target) is { } url)
                yield return new WebLink(url, page, LinkZone.Style);
        }
    }

    /// <summary>Absolute URL without fragment. Null for data: URLs, scripts, links within the page, and nonsense.</summary>
    private static Uri? Resolve(Uri baseUrl, string target)
    {
        target = target.Trim();
        if (target.Length == 0 || target[0] == '#'
            || target.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
            || target.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase)
            || target.StartsWith("about:", StringComparison.OrdinalIgnoreCase)
            || !Uri.TryCreate(baseUrl, target, out Uri? url))
        {
            return null;
        }
        return url.Fragment.Length == 0 ? url : new Uri(url.GetComponents(UriComponents.HttpRequestUrl | UriComponents.UserInfo, UriFormat.UriEscaped));
    }
}
