// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Windows;

namespace Impression.UI.Translation;

public class LanguageChangedEventManager : WeakEventManager
{
    /// <summary>
    /// https://www.wpftutorial.net/LocalizeMarkupExtension.html
    /// </summary>
    private static LanguageChangedEventManager CurrentManager
    {
        get
        {
            var managerType = typeof(LanguageChangedEventManager);
            var manager = (LanguageChangedEventManager)GetCurrentManager(managerType);
            if (manager == null)
            {
                manager = new LanguageChangedEventManager();
                SetCurrentManager(managerType, manager);
            }
            return manager;
        }
    }

    public static void AddListener(TranslationManager source, IWeakEventListener weakEventListener)
    {
        CurrentManager.ProtectedAddListener(source, weakEventListener);
    }

    public static void RemoveListener(TranslationManager source, IWeakEventListener weakEventListener)
    {
        CurrentManager.ProtectedRemoveListener(source, weakEventListener);
    }

    private void OnLanguageChanged(object sender, EventArgs e)
    {
        DeliverEvent(sender, e);
    }

    protected override void StartListening(object source)
    {
        var manager = (TranslationManager)source;
        manager.LanguageChanged += OnLanguageChanged;
    }

    protected override void StopListening(object source)
    {
        var manager = (TranslationManager)source;
        manager.LanguageChanged -= OnLanguageChanged;
    }
}
