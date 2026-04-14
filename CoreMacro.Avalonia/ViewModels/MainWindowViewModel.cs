using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using AXExpansion;
using CoreMacro.Core;
using CoreMacro.Core.Models;
using SharpHook.Data;

namespace CoreMacro.Avalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly Core.CoreMacro? _coreMacro;
    public MainWindowViewModel()
    {
        
    }

    public MainWindowViewModel(Core.CoreMacro coreMacro)
    {
        _coreMacro = coreMacro;
        SelectedValue = _coreMacro.GetDbContext.ActSeries.FirstOrDefault();
        using var db = _coreMacro?.GetDbContext;
        if (db?.ActSeries != null)
            foreach (var dbActSeries in db.ActSeries)
            {
                ActSeries?.Add(dbActSeries);
            }

        ActSeries?.CollectionChanged += async (s, e) =>
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    if (e.NewItems != null)
                        foreach (var eNewItem in e.NewItems)
                        {
                            _coreMacro?.Add((ActSeries)eNewItem);
                        }
                    break; 
                case NotifyCollectionChangedAction.Remove:
                    if(e.OldItems is not null)
                        foreach (var eOldItem in e.OldItems)
                        {
                             await (_coreMacro?.RemoveAsync(i => i.Id == ((ActSeries)eOldItem).Id) ?? throw new InvalidOperationException("CoreMacro backend is not initialized. "));
                            
                        }
                    break; 
            }
            
            
            OnPropertyChanged(nameof(ActSeries));
        };
    }

    public ActSeries? SelectedValue
    {
        get;
        set
        {
            SetProperty(ref field, value);
            Console.WriteLine(value?.ToString());
        }
    }

    public ObservableCollection<ActSeries>? ActSeries { get; set; } = [];
    

    public void AddOne()
    {
        ActSeries?.Add(new()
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

    public void Remove()
    {
        if (SelectedValue is not null)
        {
            ActSeries?.Remove(o=>o.Id == SelectedValue.Id);
            SelectedValue = ActSeries?.FirstOrDefault();
            OnPropertyChanged(nameof(ActSeries));
        }
        
    }
    
}


