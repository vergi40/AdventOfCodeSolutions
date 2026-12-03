using CSharp.Grid;

namespace CSharp;

[TestFixture]
public class Day03
{
    [Test]
    public void TestA()
    {
        var input = Utils.GetInput("03");
        var result = CalculateTestA(input);
        Assert.That(result, Is.EqualTo(340));
    }

    [Test]
    public void TestAExample1()
    {
        var input = new List<string>{
            "#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#"};
        var result = CalculateTestA(input);
        Assert.That(result, Is.EqualTo(5));
    }

    private int CalculateTestA(IReadOnlyList<string> input)
    {
        var sum = 0;
        var grid = new TheGrid(input);
        var trees = grid.SearchAll('#');

        foreach (var tree in trees)
        {
            if (grid.SearchHorizontal(tree.X + 1, tree.Y, '#') is Some1D horizontal
                && grid.SearchVertical(tree.Y + 1, tree.X, '#') is Some1D vertical)
            {
                foreach (var xMatch in horizontal.Matches)
                {
                    foreach (var yMatch in vertical.Matches)
                    {
                        // Sides have to be same length
                        if (xMatch - tree.X != yMatch - tree.Y) continue;

                        if (grid.C[xMatch, yMatch] == '#')
                        {
                            sum++;
                        }
                    }
                }
            }
        }
        return sum;
    }

    [Test]
    public void TestB()
    {
        var input = Utils.GetInput("03");
        var result = CalculateTestB(input);
        Assert.That(result, Is.EqualTo(1353));
    }

    [Test]
    public void TestBExample1()
    {
        var input = new List<string>{
            "#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#"};
        var result = CalculateTestB(input);
        Assert.That(result, Is.EqualTo(6));
    }

    private int CalculateTestB(IReadOnlyList<string> input)
    {
        var sum = 0;
        var grid = new TheGrid(input);
        var trees = grid.SearchAll('#');
        var diagonalsFound = new HashSet<int>();
        
        foreach (var tree in trees)
        {
            // Straight
            if (grid.SearchHorizontal(tree.X + 1, tree.Y, '#') is Some1D horizontal
                && grid.SearchVertical(tree.Y + 1, tree.X, '#') is Some1D vertical)
            {
                foreach (var xMatch in horizontal.Matches)
                {
                    foreach (var yMatch in vertical.Matches)
                    {
                        // Sides have to be same length
                        if (xMatch - tree.X != yMatch - tree.Y) continue;

                        if (grid.C[xMatch, yMatch] == '#')
                        {
                            sum++;
                        }
                    }
                }
            }

            // Diagonal
            var lowerTrees = trees.Where(t => t.Y > tree.Y).ToHashSet();
            foreach (var lowerTree in lowerTrees)
            {
                // Edge 1
                var dX = lowerTree.X - tree.X;
                var dY = lowerTree.Y - tree.Y;

                // If left side, mirror to right
                // If right side, mirror to left
                if (lowerTree.X < tree.X)
                {
                    // E.g. 3 down, 2 left mirrors to 2 down, 3 right
                    var p3 = new P(tree.X + dY, tree.Y - dX);
                    if (!lowerTrees.Contains(p3)) continue;

                    // Bottom point is  Edge 1 + Edge 2
                    var p4 = new P(lowerTree.X + dY, lowerTree.Y - dX);
                    if (!lowerTrees.Contains(p4)) continue;

                    // All good!
                    var square = GetHash([tree, lowerTree, p3, p4]);
                    diagonalsFound.Add(square);
                }
                else
                {
                    // E.g. 3 down, 2 right mirrors to 2 down, 3 left
                    var p3 = new P(tree.X + dY, tree.Y - dX);
                    if (!lowerTrees.Contains(p3)) continue;

                    var p4 = new P(lowerTree.X + dY, lowerTree.Y - dX);
                    if (!lowerTrees.Contains(p4)) continue;

                    var square = GetHash([tree, lowerTree, p3, p4]);
                    diagonalsFound.Add(square);
                }
            }
        }
        return sum + diagonalsFound.Count;
    }

    private int GetHash(List<P> square)
    {
        if (square.Count == 0) throw new InvalidOperationException();
        return HashCode.Combine(square[0], square[1], square[2], square[3]);
    }
}