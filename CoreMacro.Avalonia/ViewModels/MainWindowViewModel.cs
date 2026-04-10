using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using CoreMacro.Core;
using CoreMacro.Core.Models;
using SharpHook.Data;

namespace CoreMacro.Avalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly Core.CoreMacro? _coreMacro;
    public MainWindowViewModel()
    {
        using var db = _coreMacro?.GetDbContext;
        if (db?.ActSeries != null)
            foreach (var dbActSeries in db.ActSeries)
            {
                ActSeries?.Add(dbActSeries);
            }

        ActSeries?.CollectionChanged += (s, e) =>
        {
            _coreMacro.Remove()
        };
    }

    public MainWindowViewModel(Core.CoreMacro coreMacro)
    {
        _coreMacro = coreMacro;
        SelectedValue = _coreMacro.GetDbContext.ActSeries.FirstOrDefault();
    }
    public string Greeting { get; } = "Welcome to Avalonia!";

    public ActSeries? SelectedValue
    {
        get;
        set => SetProperty(ref field, value);
    }

    public ObservableCollection<ActSeries>? ActSeries { get; set; } = [];
    

    public void AddOne()
    {
        _coreMacro?.Add(new()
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
        OnPropertyChanged(nameof(ActSeries));
    }

    public async Task Remove()
    {
        if (SelectedValue is not null)
        {
            await (_coreMacro?.RemoveAsync(i => i.Id == SelectedValue.Id) ?? throw new InvalidOperationException("CoreMacro backend is not initialized. "));
            SelectedValue = ActSeries?.FirstOrDefault();
            OnPropertyChanged(nameof(ActSeries));
        }
        
    }
    
}

