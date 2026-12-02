namespace CSharp;

[TestFixture]
public class Day02
{
    private static readonly IReadOnlyList<string> _patterns = 
        ["roygbvr", "oygbvro", "ygbvroy", "gbvroyg", "bvroygb", "vroygbv"];

    [Test]
    public void TestA()
    {
        var input = Utils.GetInput("02");
        var result = CalculateTestA(input[0]);
        Assert.That(result, Is.EqualTo(3701));
    }

    [Test]
    public void TestAExample1()
    {
        var input = "roygbv";
        var result = CalculateTestA(input);
        Assert.That(result, Is.EqualTo(11));
    }
    [Test]
    public void TestAExample2()
    {
        var input = "vbgyor";
        var result = CalculateTestA(input);
        Assert.That(result, Is.EqualTo(30));
    }
    [Test]
    public void TestAExample3()
    {
        var input = "vvvvvv";
        var result = CalculateTestA(input);
        Assert.That(result, Is.EqualTo(35));
    }

    private int CalculateTestA(string input)
    {
        var current = 'r';
        var sum = 0;
        foreach (var next in input)
        {
            var forward = GetForwardPath(current);

            for (int i = 0; i < forward.Length; i++)
            {
                if (forward[i] == next)
                {
                    sum += i + 1;
                    break;
                }
            }

            current = next;
        }


        return sum;
    }

    private string GetForwardPath(char current)
    {
        foreach (var pattern in _patterns)
        {
            if (pattern[0] == current)
            {
                return pattern.Substring(1);
            }
        }

        throw new InvalidOperationException();
    }

    [Test]
    public void TestB()
    {
        var input = Utils.GetInput("02");
        var result = CalculateTestB(input[0]);
        Assert.That(result, Is.EqualTo(6091));
    }

    [Test]
    public void TestBExample1()
    {
        var input = "vrvbvg";
        var result = CalculateTestB(input);
        Assert.That(result, Is.EqualTo(33));
    }
    [Test]
    public void TestBExample2()
    {
        var input = "groovyyoyo";
        var result = CalculateTestB(input);
        Assert.That(result, Is.EqualTo(55));
    }
    [Test]
    public void TestBExample3()
    {
        var input = "roygbvroygbvroygbv";
        var result = CalculateTestB(input);
        Assert.That(result, Is.EqualTo(103));
    }

    private int CalculateTestB(string input)
    {
        var longestPattern = "rvbgyo";
        var sum = 0;
        var previousMatch = 'r';
        var debug = "";

        foreach (var longestNext in longestPattern)
        {
            foreach (var next in input)
            {
                if (next == longestNext)
                {
                    if (next == previousMatch)
                    {
                        // E.g. r -> r
                        sum += 6;
                    }
                    else
                    {
                        // E.g. r -> v
                        sum += CalculateDistanceBetween(previousMatch, next);
                        previousMatch = next;
                    }

                    debug += next;
                }
            }
        }

        TestContext.Out.WriteLine($"Sum: {sum}. New order: {debug.ToString()}");
        return sum;
    }

    private int CalculateDistanceBetween(char prev, char next)
    {
        foreach (var pattern in _patterns)
        {
            if (pattern[0] == prev)
            {
                for (int i = 1; i < pattern.Length; i++)
                {
                    if (pattern[i] == next)
                    {
                        return i;
                    }
                }
            }
        }

        throw new InvalidOperationException();
    }
}