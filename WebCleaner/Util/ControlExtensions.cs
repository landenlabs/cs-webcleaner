// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Reflection;

namespace WebCleanerNS;

internal static class ControlExtensions
{
    /// <summary>Stop lists and trees from flickering while they are filled. The property is protected in Control.</summary>
    public static void EnableDoubleBuffer(this Control control) =>
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(control, true);

    /// <summary>
    /// Keep the columns as wide as the list by stretching some of them. No column gets narrower than it is now,
    /// or than the user makes it; a list too narrow for that scrolls horizontally.
    /// </summary>
    public static void FillWidth(this ListView list, params ColumnHeader[] stretched)
    {
        Dictionary<ColumnHeader, int> minimum = list.Columns.Cast<ColumnHeader>().ToDictionary(column => column, column => column.Width);
        Dictionary<ColumnHeader, int> assigned = new(minimum);

        list.ColumnWidthChanged += (_, e) =>
        {
            ColumnHeader column = list.Columns[e.ColumnIndex];
            if (column.Width != assigned[column])       // changed by the user
                minimum[column] = assigned[column] = column.Width;
        };
        list.SizeChanged += (_, _) => Fill();
        Fill();

        void Fill()
        {
            // Always leave room for the vertical scroll bar, or its appearance would cause a horizontal one.
            int available = list.Width - 2 * SystemInformation.Border3DSize.Width - SystemInformation.VerticalScrollBarWidth;
            int extra = Math.Max(0, available - minimum.Values.Sum());
            int total = stretched.Sum(column => minimum[column]);
            foreach (ColumnHeader column in stretched)
            {
                int width = minimum[column] + (total == 0 ? 0 : (int)((long)extra * minimum[column] / total));
                assigned[column] = width;
                if (column.Width != width)
                    column.Width = width;
            }
        }
    }
}
