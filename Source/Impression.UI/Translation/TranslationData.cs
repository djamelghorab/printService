// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.ComponentModel;
using System.Windows;

namespace Impression.UI.Translation;

public class TranslationData : IWeakEventListener, INotifyPropertyChanged
{
    private readonly string _key;

    public event PropertyChangedEventHandler PropertyChanged;

    public object Value => TranslationManager.Instance.Translate(_key);

    public TranslationData(string key)
    {
        _key = key;
        LanguageChangedEventManager.AddListener(TranslationManager.Instance, this);
    }

    ~TranslationData()
    {
        LanguageChangedEventManager.RemoveListener(TranslationManager.Instance, this);
    }

    public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
    {
        if (managerType == typeof(LanguageChangedEventManager))
        {
            OnLanguageChanged(sender, e);
            return true;
        }
        return false;
    }

    private void OnLanguageChanged(object sender, EventArgs _)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
    }
}
