// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Collections;
using System.Globalization;

namespace WebCleanerNS;

/// <summary>
/// Sorts a ListView by the clicked column, then by the one clicked before.
/// Numbers and dates are recognized by their text; everything else is compared without regard to case.
/// </summary>
public sealed class ListViewColumnSorter : IComparer
{
    // Indexes in the image list of the headers
    private const int UpImage = 0, DownImage = 1, Up2Image = 2, Down2Image = 3, NoImage = 4;

    private int _column1 = -1;
    private int _column2 = -1;
    private SortOrder _order1 = SortOrder.Ascending;
    private SortOrder _order2 = SortOrder.Ascending;

    /// <summary>Sort by a column, or reverse the order when the list is already sorted by it.</summary>
    public void SortBy(ListView listView, int column)
    {
        if (column == _column1)
        {
            _order1 = _order1 == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
        }
        else
        {
            (_column2, _order2) = (_column1, _order1);
            (_column1, _order1) = (column, SortOrder.Ascending);
        }

        foreach (ColumnHeader header in listView.Columns)
        {
            header.ImageIndex =
                header.Index == _column1 ? (_order1 == SortOrder.Ascending ? UpImage : DownImage)
                : header.Index == _column2 ? (_order2 == SortOrder.Ascending ? Up2Image : Down2Image)
                : NoImage;
        }

        // Assigning the sorter sorts once. It is removed again: with a sorter each added item would be sorted in.
        listView.ListViewItemSorter = this;
        listView.ListViewItemSorter = null;
    }

    public int Compare(object? x, object? y)
    {
        ListViewItem itemX = (ListViewItem)x!, itemY = (ListViewItem)y!;
        int result = Compare(itemX, itemY, _column1, _order1);
        return result != 0 || _column2 < 0 ? result : Compare(itemX, itemY, _column2, _order2);
    }

    private static int Compare(ListViewItem x, ListViewItem y, int column, SortOrder order)
    {
        int result = CompareText(Text(x), Text(y));
        return order == SortOrder.Descending ? -result : result;

        string Text(ListViewItem item) => column < item.SubItems.Count ? item.SubItems[column].Text : "";
    }

    /// <summary>Order: empty, numbers, dates, text. A fixed order of kinds keeps the comparison consistent for mixed columns.</summary>
    public static int CompareText(string x, string y)
    {
        (int kindX, double valueX) = Classify(x);
        (int kindY, double valueY) = Classify(y);
        if (kindX != kindY)
            return kindX.CompareTo(kindY);
        return kindX is 1 or 2 ? valueX.CompareTo(valueY) : string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
    }

    private static (int Kind, double Value) Classify(string text)
    {
        if (text.Length == 0)
            return (0, 0);
        if (!char.IsAsciiDigit(text[0]) && text[0] != '-')
            return (3, 0);
        if (double.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out double number))
            return (1, number);
        return DateTime.TryParseExact(text, Format.DatePattern, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
            ? (2, date.Ticks) : (3, 0);
    }
}
