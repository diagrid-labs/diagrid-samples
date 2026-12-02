using System.Reflection;
using CatalystAspireApp.ApiService;
using Dapr.Workflow;
using NSubstitute;

namespace CatalystAspireApp.Tests;

public class FirstWorkflowTests
{
    private static WorkflowContext Context(int firstSum, int secondValue)
    {
        var context = Substitute.For<WorkflowContext>();

        context.CallActivityAsync<FirstActivity.Output>(nameof(FirstActivity), Arg.Any<object?>(), Arg.Any<WorkflowTaskOptions?>())
            .Returns(Task.FromResult(new FirstActivity.Output { Sum = firstSum }));
        context.CallActivityAsync<SecondActivity.Output>(nameof(SecondActivity), Arg.Any<object?>(), Arg.Any<WorkflowTaskOptions?>())
            .Returns(Task.FromResult(new SecondActivity.Output { Value = secondValue }));

        return context;
    }

    private static List<(string Name, object? Input)> Activities(WorkflowContext context) =>
        context.ReceivedCalls()
            .Where(c => c.GetMethodInfo().Name == nameof(WorkflowContext.CallActivityAsync))
            .Select(c => ((string)c.GetArguments()[0]!, c.GetArguments()[1]))
            .ToList();

    [Fact]
    public async Task Calls_first_then_second_activity_in_order()
    {
        var context = Context(firstSum: 15, secondValue: 15000);

        await new FirstWorkflow().RunAsync(context, new FirstWorkflow.Input { Left = 5, Right = 10 });

        Assert.Equal(
            [nameof(FirstActivity), nameof(SecondActivity)],
            Activities(context).Select(a => a.Name));
    }

    [Fact]
    public async Task Passes_the_input_to_the_first_activity()
    {
        var context = Context(firstSum: 7, secondValue: 7000);

        await new FirstWorkflow().RunAsync(context, new FirstWorkflow.Input { Left = 3, Right = 4 });

        var input = Assert.IsType<FirstActivity.Input>(Activities(context)[0].Input);
        Assert.Equal(3, input.Left);
        Assert.Equal(4, input.Right);
    }

    [Fact]
    public async Task Passes_the_first_sum_to_the_second_activity()
    {
        var context = Context(firstSum: 42, secondValue: 42000);

        await new FirstWorkflow().RunAsync(context, new FirstWorkflow.Input { Left = 40, Right = 2 });

        var input = Assert.IsType<SecondActivity.Input>(Activities(context)[1].Input);
        Assert.Equal(42, input.Value);
    }

    [Fact]
    public async Task Waits_for_a_three_second_timer_between_the_activities()
    {
        var context = Context(firstSum: 15, secondValue: 15000);

        await new FirstWorkflow().RunAsync(context, new FirstWorkflow.Input { Left = 5, Right = 10 });

        var timers = context.ReceivedCalls()
            .Where(c => c.GetMethodInfo().Name == nameof(WorkflowContext.CreateTimer))
            .Select(c => c.GetArguments()[0])
            .ToList();
        Assert.Equal([(object)TimeSpan.FromSeconds(3)], timers);
    }

    [Fact]
    public async Task Returns_the_value_of_the_second_activity()
    {
        var context = Context(firstSum: 15, secondValue: 15000);

        var output = await new FirstWorkflow().RunAsync(context, new FirstWorkflow.Input { Left = 5, Right = 10 });

        Assert.Equal(15000, output.Value);
    }
}
