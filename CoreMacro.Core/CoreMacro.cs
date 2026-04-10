using System.Linq.Expressions;
using CoreMacro.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using SharpHook;

namespace CoreMacro.Core;

public class CoreMacro<T> :CoreMacro where T: CoreMacroDbContext, new()
{
    public override T GetDbContext => new(); 
    private readonly EventSimulator _eventSimulator = new();
    private readonly EventLoopGlobalHook _eventLoopHook = new();

    public CoreMacro(bool skipMigration = false)
    {
        using var dbContext = new T();
        if(!skipMigration)
            dbContext.Database.Migrate();
    }
    /// <summary>
    /// Execute a predicate-selected ActSeries. 
    /// </summary>
    /// <param name="predicate">Predicate for selecting</param>
    /// <param name="timeSpan">Additional wait time for every act else than act's self wait. </param>
    /// <param name="ct">Cancellation token.</param>
    public override async Task ExecuteAsync(Func<ActSeries, bool> predicate, TimeSpan? timeSpan = null,  CancellationToken? ct = null)
    {
        await using var t = new T();
        var a = t.ActSeries.FirstOrDefault(predicate);
        await ExecuteAsync(a, timeSpan, ct);
    }
    /// <summary>
    /// Execute ActSeries with specified UUID in DB. 
    /// </summary>
    /// <param name="uuid">UUID for selecting</param>
    /// <param name="timeSpan">Additional wait time for every act else than act's self wait. </param>
    /// <param name="ct">Cancellation token.</param>
    public override async Task ExecuteAsync(string uuid, TimeSpan? timeSpan = null, CancellationToken? ct = null)
    {
        await using var t = new T();
        var a = await t.ActSeries.FindAsync(uuid);
        await ExecuteAsync(a, timeSpan, ct);
    }
    /// <summary>
    /// Execute an ActSeries. 
    /// </summary>
    /// <param name="series">ActSeries to run. </param>
    /// <param name="timeSpan">Additional wait time for every act else than act's self wait. </param>
    /// <param name="ct">Cancellation token.</param>
    public override async Task ExecuteAsync(ActSeries? series, TimeSpan? timeSpan = null, CancellationToken? ct = null)
    {
        if (series is null)
        {
            throw new Exception("No matched acts found");
        }
        await series.ExecuteAsync(_eventSimulator, timeSpan, ct);
    }

    public override void Add(ActSeries series)
    {
        using var t = new T();
        t.ActSeries.Add(series);
        t.SaveChanges();
    }
    public override async Task AddAsync(ActSeries series, CancellationToken? ct = null)
    {
        await using var t = new T(); 
        await (ct is null ? t.ActSeries.AddAsync(series) : t.ActSeries.AddAsync(series, ct.Value));
    }

    public override int Remove(Expression<Func<ActSeries, bool>> predicate)
    {
        using var t = new T();
        return t.ActSeries.Where(predicate).ExecuteDelete();
    }

    public override async Task<int> RemoveAsync(Expression<Func<ActSeries, bool>> predicate, CancellationToken? ct = null)
    {
        await using var t = new T();
        return await (ct is null
            ? t.ActSeries.Where(predicate).ExecuteDeleteAsync()
            : t.ActSeries.Where(predicate).ExecuteDeleteAsync(ct.Value));
    }

    public override async Task<int> UpdateAsync(Action<UpdateSettersBuilder<ActSeries>> predicate, CancellationToken? ct = null)
    {
        await using var t = new T();
        return await (ct is null
            ? t.ActSeries.ExecuteUpdateAsync(predicate)
            : t.ActSeries.ExecuteUpdateAsync(predicate, ct.Value));
    }

    public override int Update(Action<UpdateSettersBuilder<ActSeries>> predicate)
    {
        using var t = new T();
        return t.ActSeries.ExecuteUpdate(predicate); 
    }

    public override ActSeries Get(long id)
    {
        using var t = new T();
        return t.ActSeries.Find(id) ?? throw new Exception("No matched acts found");

    }
    
}
public abstract class CoreMacro
{
    public abstract CoreMacroDbContext GetDbContext { get; }
    private readonly EventSimulator _eventSimulator = new();
    private readonly EventLoopGlobalHook _eventLoopHook = new();

    /// <summary>
    /// Execute a predicate-selected ActSeries. 
    /// </summary>
    /// <param name="predicate">Predicate for selecting</param>
    /// <param name="timeSpan">Additional wait time for every act else than act's self wait. </param>
    /// <param name="ct">Cancellation token.</param>
    public abstract Task ExecuteAsync(Func<ActSeries, bool> predicate, TimeSpan? timeSpan = null,
        CancellationToken? ct = null);

    /// <summary>
    /// Execute ActSeries with specified UUID in DB. 
    /// </summary>
    /// <param name="uuid">UUID for selecting</param>
    /// <param name="timeSpan">Additional wait time for every act else than act's self wait. </param>
    /// <param name="ct">Cancellation token.</param>
    public abstract Task ExecuteAsync(string uuid, TimeSpan? timeSpan = null, CancellationToken? ct = null);

    /// <summary>
    /// Execute an ActSeries. 
    /// </summary>
    /// <param name="series">ActSeries to run. </param>
    /// <param name="timeSpan">Additional wait time for every act else than act's self wait. </param>
    /// <param name="ct">Cancellation token.</param>
    public abstract Task ExecuteAsync(ActSeries? series, TimeSpan? timeSpan = null, CancellationToken? ct = null);

    public abstract void Add(ActSeries series);
    public abstract Task AddAsync(ActSeries series, CancellationToken? ct = null);

    public abstract int Remove(Expression<Func<ActSeries, bool>> predicate);

    public abstract Task<int> RemoveAsync(Expression<Func<ActSeries, bool>> predicate, CancellationToken? ct = null);

    public abstract Task<int> UpdateAsync(Action<UpdateSettersBuilder<ActSeries>> predicate,
        CancellationToken? ct = null);

    public abstract int Update(Action<UpdateSettersBuilder<ActSeries>> predicate);

    public abstract ActSeries Get(long id);

}