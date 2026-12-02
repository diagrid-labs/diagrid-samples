using CatalystAspireApp.ApiService;
using Dapr.Workflow;
using NSubstitute;

namespace CatalystAspireApp.Tests;

public class ActivityTests
{
    private static readonly WorkflowActivityContext Context = Substitute.For<WorkflowActivityContext>();

    [Theory]
    [InlineData(5, 10, 15)]
    [InlineData(-3, 3, 0)]
    [InlineData(0, 0, 0)]
    public async Task FirstActivity_adds_left_and_right(int left, int right, int expected)
    {
        var output = await new FirstActivity().RunAsync(Context, new FirstActivity.Input { Left = left, Right = right });

        Assert.Equal(expected, output.Sum);
    }

    [Theory]
    [InlineData(15, 15000)]
    [InlineData(0, 0)]
    [InlineData(-2, -2000)]
    public async Task SecondActivity_multiplies_the_value_by_1000(int value, int expected)
    {
        var output = await new SecondActivity().RunAsync(Context, new SecondActivity.Input { Value = value });

        Assert.Equal(expected, output.Value);
    }
}
