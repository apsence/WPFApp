using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Chipher.Helpers.Properties;
    /// <summary>
    /// Attached property, включающее выделение и копирование текста
    /// на любом TextBlock, сохраняя при этом все Inlines и подсветку.
    /// </summary>
    public static class TextBlockSelection
    {
        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsEnabled",
                typeof(bool),
                typeof(TextBlockSelection),
                new PropertyMetadata(false, OnIsEnabledChanged));

        public static bool GetIsEnabled(DependencyObject obj) => (bool)obj.GetValue(IsEnabledProperty);
        public static void SetIsEnabled(DependencyObject obj, bool value) => obj.SetValue(IsEnabledProperty, value);

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TextBlock tb) return;

            if ((bool)e.NewValue)
                TextEditorWrapper.Attach(tb);
            else
                TextEditorWrapper.Detach(tb);
        }
    }

    /// <summary>
    /// Обёртка над внутренним классом WPF System.Windows.Documents.TextEditor.
    /// Использует reflection, потому что класс internal.
    /// </summary>
    internal static class TextEditorWrapper
    {
        private const string PresentationFramework =
            ", PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

        private static readonly Type TextEditorType =
            Type.GetType("System.Windows.Documents.TextEditor" + PresentationFramework);

        private static readonly Type TextContainerType =
            Type.GetType("System.Windows.Documents.ITextContainer" + PresentationFramework);

        private static readonly PropertyInfo IsReadOnlyProp =
            TextEditorType.GetProperty("IsReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly PropertyInfo TextViewProp =
            TextEditorType.GetProperty("TextView", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly MethodInfo RegisterCommandHandlersMethod =
            TextEditorType.GetMethod("RegisterCommandHandlers", BindingFlags.Static | BindingFlags.NonPublic,
                null, new[] { typeof(Type), typeof(bool), typeof(bool), typeof(bool) }, null);

        private static readonly PropertyInfo TextContainerTextViewProp =
            TextContainerType.GetProperty("TextView");

        private static readonly PropertyInfo TextContainerProp =
            typeof(TextBlock).GetProperty("TextContainer", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly MethodInfo OnDetachMethod =
            TextEditorType.GetMethod("OnDetach", BindingFlags.Instance | BindingFlags.NonPublic);

        // Хранит созданные редакторы по TextBlock, чтобы можно было корректно отцепить
        private static readonly ConditionalWeakTable<TextBlock, object> AttachedEditors = new();

        private static bool _handlersRegistered;

        internal static void Attach(TextBlock tb)
        {
            // Регистрируем обработчики команд один раз на всё приложение
            if (!_handlersRegistered)
            {
                RegisterCommandHandlersMethod.Invoke(null,
                    new object[] { typeof(TextBlock), false, true, true });
                _handlersRegistered = true;
            }

            // Focusable = true обязателен, иначе Ctrl+C и клавиатурное выделение не работают
            tb.Focusable = true;

            // TextEditor должен знать про TextContainer, иначе выделение не появится
            var textContainer = TextContainerProp.GetValue(tb);
            var editor = CreateEditor(tb, textContainer);

            AttachedEditors.AddOrUpdate(tb, editor);
        }

        internal static void Detach(TextBlock tb)
        {
            if (!AttachedEditors.TryGetValue(tb, out var editor)) return;

            // Снимаем TextEditor с TextBlock — освобождает подписки на команды и события
            OnDetachMethod.Invoke(editor, null);
            AttachedEditors.Remove(tb);
        }

        private static object CreateEditor(TextBlock tb, object textContainer)
        {
            if (TextEditorType is null || textContainer is null)
                throw new InvalidOperationException("TextEditor или ITextContainer недоступен.");
            
            // TextEditor создаётся через внутренний конструктор с параметрами
            // (ITextContainer, ITextContainer) — в разных версиях WPF сигнатура одна и та же
            var editor = Activator.CreateInstance(
                TextEditorType,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.CreateInstance,
                null,
                new object[] { textContainer, tb, false },
                null)
                         ?? throw new InvalidOperationException("Ошибка создания TextEditor инстанса.");
            
            // IsReadOnly = true — чтобы нельзя было редактировать, но можно выделять и копировать
            IsReadOnlyProp.SetValue(editor, true);

            // TextView должен указывать на TextBlock, иначе выделение не будет отображаться
            TextViewProp.SetValue(editor, TextContainerTextViewProp.GetValue(textContainer));

            return editor;
        }
}
