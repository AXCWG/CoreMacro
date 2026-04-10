using Microsoft.EntityFrameworkCore;
using SharpHook;
using SharpHook.Data;

namespace CoreMacro.Core.Models;

[PrimaryKey(nameof(Id))]
[Index(nameof(Name))]
public record ActSeries
{
    public long Id { get; set; }
    public required string Name { get; set; }
    
    public required List<Act> Acts { get; set; }
    public bool Loop { get; set; }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="simulator">EventSimulator from SharpHook.</param>
    /// <param name="additionalWait">Additional wait time for every act else than act's self wait. </param>
    /// <param name="t">Cancellation token.</param>
    public async Task ExecuteAsync(EventSimulator simulator, TimeSpan? additionalWait = null, CancellationToken? t=null)
    {
        try
        {
            do
            {
                foreach (var act in Acts)
                {
                    switch (act)
                    {
                        case { ActKeyType: ActKeyType.Keyboard } and { ActType: ActType.Press }:
                            simulator.SimulateKeyPress((KeyCode)act.Key);
                            t?.ThrowIfCancellationRequested();
                            break;
                        case { ActKeyType: ActKeyType.Keyboard } and { ActType: ActType.Release }:
                            simulator.SimulateKeyRelease((KeyCode)act.Key);
                            t?.ThrowIfCancellationRequested();
                            break;
                        case { ActKeyType: ActKeyType.Keyboard } and { ActType: ActType.Stroke }:
                            simulator.SimulateKeyStroke((KeyCode)act.Key);
                            t?.ThrowIfCancellationRequested();
                            break;
                        case { ActKeyType: ActKeyType.Mouse } and { ActType: ActType.Press }:
                            simulator.SimulateMousePress((MouseButton)act.Key);
                            t?.ThrowIfCancellationRequested();
                            break;
                        case { ActKeyType: ActKeyType.Mouse } and { ActType: ActType.Release }:
                            simulator.SimulateMouseRelease((MouseButton)act.Key);
                            t?.ThrowIfCancellationRequested();
                            break;
                    }

                    if (t is not null)
                    {
                        await Task.Delay(act.Wait, t.Value);
                        if (additionalWait is not null)
                        {
                            await Task.Delay(additionalWait.Value, t.Value);
                        }
                    }
                    else
                    {
                        await Task.Delay(act.Wait);
                        if (additionalWait is not null)
                        {
                            await Task.Delay(additionalWait.Value);
                        }
                    }
                }
            } while (Loop && (t?.IsCancellationRequested ?? true));

        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            foreach (var act in Acts)
            {
                switch (act.ActKeyType)
                {
                    case ActKeyType.Keyboard:
                        simulator.SimulateKeyRelease((KeyCode)act.Key);
                        break;
                    case ActKeyType.Mouse:
                        simulator.SimulateMouseRelease((MouseButton)act.Key);
                        break; 
                }
            } 
        }
        
        
    }

    public override string ToString() => Name; 
};