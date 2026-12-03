namespace CSharp.Grid;

internal record None;
internal record OutOfBounds;
internal record Some1D(IReadOnlyList<int> Matches);
internal record Some2D(IReadOnlyList<P> Matches);

internal union SearchResult(None, OutOfBounds, Some1D, Some2D);

internal record P(int X, int Y);

/// <summary>
/// Rectangle grid. X: horizontal axis, Y vertical. Starts from (0,0).
/// First line is (x, 0). First column is (0, y).
/// ^
/// | Y
/// |     X
///  ---------->
/// </summary>
/// <remarks>Yet Another Grid</remarks>
internal class TheGrid
{
    public int Height { get; }
    public int Width { get; }

    /// <summary> Coordinate-based values </summary>
    public char[,] C { get; }

    private IReadOnlyList<string> _lines;

    public TheGrid(IReadOnlyList<string> lines)
    {
        _lines = lines.ToList();
        Height = lines.Count;
        Width = lines[0].Length;

        // [X,Y]
        C = new char[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            var line = lines[y];
            for (int x = 0; x < Width; x++)
            {
                C[x, y] = line[x];
            }
        }
    }

    public IReadOnlyList<P> SearchAll(char target)
    {
        var matches = new List<P>();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (C[x, y] == target)
                {
                    matches.Add(new P(x, y));
                }
            }
        }

        return matches;
    }

    public SearchResult SearchHorizontal(int startX, int y, char target)
    {
        var matches = new List<int>();
        for (int i = startX; i < Width; i++)
        {
            var next = C[i, y];
            if (next == target)
            {
                matches.Add(i);
            }
        }
        return matches.Count > 0 ? new Some1D(matches) : new None();
    }

    public SearchResult SearchVertical(int startY, int x, char target)
    {
        var matches = new List<int>();
        for (int i = startY; i < Height; i++)
        {
            var next = C[x, i];
            if (next == target)
            {
                matches.Add(i);
            }
        }
        return matches.Count > 0 ? new Some1D(matches) : new None();
    }
}