using CoreMacro.Core;
using CoreMacro.Core.Models;
using SharpHook.Data;

namespace CoreMacro.Tests;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void TestMethod1()
    {
        var c = new CoreMacro<DefaultConcreteCoreMacroDbContext>();
    }

    [TestMethod]
    public void Add()
    {
        var c = new CoreMacro<DefaultConcreteCoreMacroDbContext>();
        c.Add(new()
        {
            Acts = [new()
            {
                ActKeyType = ActKeyType.Keyboard,
                ActType = ActType.Press,
                Key = (uint)KeyCode.VcS
            }, new()
            {
                ActKeyType = ActKeyType.Keyboard,
                ActType = ActType.Release,
                Key = (uint)KeyCode.VcS
            },
            new()
            {
                ActKeyType = ActKeyType.None,
                ActType = ActType.None,
                Key = 0,
                Wait = TimeSpan.FromMilliseconds(250)
            }],
            Loop = true,
            Name = "Loop S"
        });
        
    }

    [TestMethod]
    public async Task Execute()
    {
        var c = new CoreMacro<DefaultConcreteCoreMacroDbContext>();
        await c.ExecuteAsync(o => o.Id == 2);
    }
}