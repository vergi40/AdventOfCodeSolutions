namespace CSharp;

public class Day09
{
    private List<(int x, int y)> GetCoordinates()
    {
        var input = Utils.GetInput("09");

        var coordinates = input.Select(i => i.Split(','))
            .Select(split => (int.Parse(split[0]), int.Parse(split[1]))).ToList();

        return coordinates;
    }

    private List<(int x, int y)> GetExampleCoordinates()
    {
        var input = new List<string>
        {
            "7,1",
            "11,1",
            "11,7",
            "9,7",
            "9,5",
            "2,5",
            "2,3",
            "7,3",
        };

        var coordinates = input.Select(i => i.Split(','))
            .Select(split => (int.Parse(split[0]), int.Parse(split[1]))).ToList();

        return coordinates;
    }

    [Test]
    public void A()
    {
        var coordinates = GetCoordinates();

        long max = 0;
        var debugResultCoordinates = new List<(int x, int y)>();

        for (int i = 0; i < coordinates.Count - 1; i++)
        {
            for (int j = 1; j < coordinates.Count; j++)
            {
                (int x, int y) xy1 = coordinates[i];
                (int x, int y) xy2 = coordinates[j];

                long lengthX = Math.Abs(xy2.x - xy1.x) + 1;// Due to grid rectangle, include full range
                long lengthY = Math.Abs(xy2.y - xy1.y) + 1;
                long area = lengthX * lengthY;
                if (area > max)
                {
                    max = area;
                    debugResultCoordinates.Clear();
                    debugResultCoordinates.Add(xy1);
                    debugResultCoordinates.Add(xy2);
                }
            }
        }

        // 414_412_719_836_472 too high
        // 2_147_480_475 too low
        // 4_743_507_735 too low
        Assert.That(max, Is.EqualTo(4743645488));
    }

    [Test]
    public void B()
    {
        var coordinates = GetCoordinates();

        var perimeter = ConstructPerimeter(coordinates);
        Assert.That(perimeter.First().Start, Is.EqualTo(perimeter.Last().End));

        var polygon = new SimplePolygon(coordinates.ToHashSet(), perimeter);
        Assert.That(polygon.IsInside((50000, 3000)), Is.True);
        Assert.That(polygon.IsInside((50000, 50000)), Is.True);
        Assert.That(polygon.IsInside((50000, 1000)), Is.False);
        Assert.That(polygon.IsInside((50000, 100000)), Is.False);


        //Assert.That(max, Is.EqualTo(0));
    }

    private class Edge
    {
        public (int, int) Start { get; }
        public (int, int) End { get; }
        public HashSet<(int x, int y)> Points { get; } = new();

        public Edge((int x, int y) start, (int x, int y) end)
        {
            Start = start;
            End = end;

            if (start.x == end.x)
            {
                var dir = Math.Sign(end.y - start.y);
                for (int i = start.y; i <= end.y; i += (dir * 1))
                {
                    Points.Add((start.x, i));
                }
            }
            else
            {
                var dir = Math.Sign(end.x - start.x);
                for (int i = start.x; i <= end.x; i += (dir * 1))
                {
                    Points.Add((i, start.y));
                }
            }
        }
    }

    /// <summary>
    /// Non-convex
    /// </summary>
    private class SimplePolygon
    {
        private readonly HashSet<(int x, int y)> _vertices;
        private readonly List<Edge> _edges;

        // This point and lower y values don't belong to polygon
        private readonly int _yBoundary;

        public SimplePolygon(HashSet<(int x, int y)> vertices, List<Edge> edges)
        {
            _vertices = vertices;
            _edges = edges;

            _yBoundary = _vertices.Select(v => v.y).Min() - 1;
        }

        /// <summary>
        /// https://en.wikipedia.org/wiki/Point_in_polygon
        /// </summary>
        public bool IsInside((int x, int y) pos)
        {
            // Start going towards zero y, count all edges crossed.
            // Inside if odd number
            var sum = 0;
            for (int i = pos.y; i >= _yBoundary; i--)
            {
                if (ExistsInEdges((pos.x, i))) sum++;
            }

            return sum % 2 == 1;
        }

        private bool ExistsInEdges((int x, int y) pos)
        {
            foreach (var edge in _edges)
            {
                if (edge.Points.Contains(pos)) return true;
            }

            return false;
        }
    }

    private List<Edge> ConstructPerimeter(IReadOnlyList<(int,int)> inputCoordinates)
    {
        var edges = new List<Edge>();
        (int x, int y) current = inputCoordinates[0];
        var reduce = inputCoordinates.Skip(1).ToHashSet();
        while (reduce.Any())
        {
            foreach ((int x, int y) next in reduce)
            {
                if (next.x == current.x || next.y == current.y)
                {
                    var edge = new Edge(current, next);
                    edges.Add(edge);
                    current = next;
                    reduce.Remove(next);
                    break;
                }
            }

            //throw new InvalidOperationException($"Did not find next coordinate for {current}");
        }

        var lastEdge = new Edge(edges.Last().End, edges.First().Start);
        edges.Add(lastEdge);

        return edges;
    }
}
