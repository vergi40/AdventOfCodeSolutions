namespace CSharp;

[TestFixture]
public class Day01
{
    [Test]
    public void TestA()
    {
        var input = Utils.GetInput("01");
        var intInput = ConvertToInt(input);

        var dict = new Dictionary<int, int>();
        foreach (var i in intInput)
        {
            // Oneliner would be: if (!dict.TryAdd(i, 1))
            if (dict.ContainsKey(i))
            {
                dict[i]++;
            }
            else
            {
                dict[i] = 1;
            }
        }

        var top = new List<int>();
        for (int i = 0; i < 3; i++)
        {
            var max = dict.Values.Max();
            int key = 0;
            foreach (var pair in dict)
            {
                if (pair.Value == max)
                {
                    key = pair.Key;
                    break;
                }
            }
            dict.Remove(key);
            top.Add(key);
        }

        var result = top[0] * top[1] * top[2];
        Assert.That(result, Is.EqualTo(225441216));
    }

    [Test]
    public void TestB()
    {
        var input = Utils.GetInput("01");
        var intInput = ConvertToInt(input);

        var dict = new Dictionary<int, int>();
        foreach (var i in intInput)
        {
            if (dict.ContainsKey(i))
            {
                dict[i]++;
            }
            else
            {
                dict[i] = 1;
            }
        }

        var bottom = new List<int>();
        for (int i = 0; i < 3; i++)
        {
            var min = dict.Values.Min();
            int key = 0;
            foreach (var pair in dict)
            {
                if (pair.Value == min)
                {
                    key = pair.Key;
                    break;
                }
            }
            dict.Remove(key);
            bottom.Add(key);
        }

        var result = bottom[0] * bottom[1] * bottom[2];
        Assert.That(result, Is.EqualTo(62025920));
    }

    private IReadOnlyList<int> ConvertToInt(IReadOnlyList<string> input)
    {
        return input.Select(i => Convert.ToInt32(i)).ToList();
    }
}