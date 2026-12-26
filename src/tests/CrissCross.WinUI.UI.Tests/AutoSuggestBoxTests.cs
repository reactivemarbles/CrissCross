// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media;
using ListView = Microsoft.UI.Xaml.Controls.ListView;
using Popup = Microsoft.UI.Xaml.Controls.Primitives.Popup;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text and suggestion behavior of <see cref="Controls.AutoSuggestBox"/>.</summary>
public sealed class AutoSuggestBoxTests
{
    /// <summary>The QueryText test data.</summary>
    private const string QueryText = "green apple";

    /// <summary>The AssignedText test data.</summary>
    private const string AssignedText = "assigned";

    /// <summary>The OriginalSuggestions test data.</summary>
    private static readonly string[] OriginalSuggestions = ["Red apple", "Green pear", "Green apple"];

    /// <summary>The OtherSuggestions test data.</summary>
    private static readonly string[] OtherSuggestions = ["other"];

    /// <summary>The FruitSuggestions test data.</summary>
    private static readonly string[] FruitSuggestions = ["Apple", "Pear"];

    /// <summary>Programmatic text is reported without filtering or opening the suggestions.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Text_ReportsProgrammaticChanges()
    {
        var editorText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var box = new AutoSuggestBox();
            AutoSuggestBoxTextChangedEventArgs? change = null;
            box.TextChanged += (_, args) => change = args;
            await TestWindow.Show(box, async () =>
            {
                var editor = FindEditor(box);
                box.Text = AssignedText;
                await Assert.That(await TestWindow.WaitUntil(() => change is not null)).IsTrue();
                await Assert.That(change!.Reason).IsEqualTo(AutoSuggestionBoxTextChangeReason.ProgrammaticChange);
                await Assert.That(change.Text).IsEqualTo(AssignedText);
                await Assert.That(editor.Text).IsEqualTo(AssignedText);
                await Assert.That(box.IsSuggestionListOpen).IsFalse();
                editorText = editor.Text;
            });
        });

        await Assert.That(editorText).IsEqualTo(AssignedText);
    }

    /// <summary>Editing the template text box filters the original items and opens the popup.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UserInput_FiltersSuggestionsAndOpensPopup()
    {
        var editorText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var box = new AutoSuggestBox { OriginalItemsSource = OriginalSuggestions };
            AutoSuggestBoxTextChangedEventArgs? change = null;
            box.TextChanged += (_, args) => change = args;
            await TestWindow.Show(box, async () =>
            {
                var editor = FindEditor(box);
                editor.Text = QueryText;
                await Assert.That(await TestWindow.WaitUntil(() => change is not null)).IsTrue();
                await Assert.That(change!.Reason).IsEqualTo(AutoSuggestionBoxTextChangeReason.UserInput);
                await Assert.That(box.Text).IsEqualTo(QueryText);
                var matches = (IList)box.ItemsSource;
                await Assert.That(matches.Count).IsEqualTo(1);
                await Assert.That(matches[0]).IsEqualTo("Green apple");
                await Assert.That(box.IsSuggestionListOpen).IsTrue();
                var popup = FindOpenPopup(box) ?? throw new InvalidOperationException("The suggestion popup did not open.");
                await Assert.That(popup.IsOpen).IsTrue();
                popup.IsOpen = false;
                await Assert.That(await TestWindow.WaitUntil(() => !box.IsSuggestionListOpen)).IsTrue();
                editorText = editor.Text;
            });
        });

        await Assert.That(editorText).IsEqualTo(QueryText);
    }

    /// <summary>A handled text change leaves the supplied suggestions untouched.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UserInput_HandledChangePreservesItemsSource()
    {
        var editorText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            string[] supplied = ["supplied"];
            var box = new AutoSuggestBox { ItemsSource = supplied, OriginalItemsSource = OtherSuggestions };
            var reported = false;
            box.TextChanged += (_, args) =>
            {
                args.Handled = true;
                reported = true;
            };
            await TestWindow.Show(box, async () =>
            {
                var editor = FindEditor(box);
                editor.Text = "query";
                await Assert.That(await TestWindow.WaitUntil(() => reported)).IsTrue();
                await Assert.That(box.ItemsSource).IsSameReferenceAs(supplied);
                editorText = editor.Text;
            });
        });

        await Assert.That(editorText).IsEqualTo("query");
    }

    /// <summary>Selection reports the item and copies it only when permitted.</summary>
    /// <param name="updateText">Whether the control may copy a selected suggestion.</param>
    /// <param name="handled">Whether the event handler prevents copying.</param>
    /// <param name="expected">The expected editor text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, "Apple")]
    [Arguments(false, false, "")]
    [Arguments(true, true, "")]
    public async Task Selection_RespectsTextUpdateOptions(bool updateText, bool handled, string expected)
    {
        var editorText = string.Empty;
        await WinUiThread.Run(async () =>
        {
            var box = new AutoSuggestBox { ItemsSource = FruitSuggestions, UpdateTextOnSelect = updateText };
            object? chosen = null;
            box.SuggestionChosen += (_, args) =>
            {
                chosen = args.SelectedItem;
                args.Handled = handled;
            };
            await TestWindow.Show(box, async () =>
            {
                var editor = FindEditor(box);
                box.IsSuggestionListOpen = true;
                await Assert.That(await TestWindow.WaitUntil(() => FindSuggestions(box)?.Items.Count == FruitSuggestions.Length)).IsTrue();
                var list = FindSuggestions(box) ?? throw new InvalidOperationException("The suggestion list was not created.");
                list.SelectedIndex = 0;
                await Assert.That(chosen).IsEqualTo("Apple");
                await Assert.That(await TestWindow.WaitUntil(() => editor.Text == expected)).IsTrue();
                await Assert.That(editor.Text).IsEqualTo(expected);
                editorText = editor.Text;
                box.IsSuggestionListOpen = false;
                await Assert.That(await TestWindow.WaitUntil(() => FindOpenPopup(box) is null)).IsTrue();
            });
        });

        await Assert.That(editorText).IsEqualTo(expected);
    }

    /// <summary>Choosing a non-string suggestion copies its textual representation.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Selection_CopiesNonStringSuggestionText()
    {
        const int FirstSuggestion = 42;
        const int OtherSuggestion = 73;
        const int SuggestionCount = 2;
        var selected = string.Empty;
        await WinUiThread.Run(async () =>
        {
            List<int> suggestions = [FirstSuggestion, OtherSuggestion];
            var box = new AutoSuggestBox { ItemsSource = suggestions };
            AutoSuggestBoxTextChangedEventArgs? change = null;
            box.TextChanged += (_, args) => change = args;
            await TestWindow.Show(box, async () =>
            {
                box.IsSuggestionListOpen = true;
                await Assert.That(await TestWindow.WaitUntil(() => FindSuggestions(box)?.Items.Count == SuggestionCount)).IsTrue();
                var list = FindSuggestions(box) ?? throw new InvalidOperationException("The suggestion list was not created.");
                list.SelectedIndex = 0;
                await Assert.That(await TestWindow.WaitUntil(() => change?.Reason == AutoSuggestionBoxTextChangeReason.SuggestionChosen)).IsTrue();
                selected = box.Text;
                await Assert.That(list.SelectedIndex).IsEqualTo(0);
                box.IsSuggestionListOpen = false;
                await Assert.That(await TestWindow.WaitUntil(() => FindOpenPopup(box) is null)).IsTrue();
            });
        });

        await Assert.That(selected).IsEqualTo("42");
    }

    /// <summary>Finds the editor in the applied control template.</summary>
    /// <param name="box">The control that owns the editor.</param>
    /// <returns>The editable text box.</returns>
    /// <exception cref="InvalidOperationException">The applied template did not create the editor.</exception>
    private static TextBox FindEditor(AutoSuggestBox box) =>
        TestWindow.Find<TextBox>(box, "PART_TextBox") ?? throw new InvalidOperationException("The suggestion editor was not created.");

    /// <summary>Finds the open popup in the test window.</summary>
    /// <param name="box">The control that owns the popup.</param>
    /// <returns>The popup if it is open.</returns>
    private static Popup? FindOpenPopup(AutoSuggestBox box)
    {
        var popups = VisualTreeHelper.GetOpenPopupsForXamlRoot(box.XamlRoot);
        return popups.Count == 1 ? popups[0] : null;
    }

    /// <summary>Finds the list inside the open popup.</summary>
    /// <param name="box">The control that owns the list.</param>
    /// <returns>The list if it was created.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ListView? FindSuggestions(AutoSuggestBox box) =>
        FindOpenPopup(box)?.Child is { } content ? TestWindow.Find<ListView>(content, "PART_SuggestionsList") : null;
}
