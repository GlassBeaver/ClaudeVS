using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ClaudeVS
{
    public partial class CommandInputDialog : Window
    {
        private sealed class CommandRow
        {
            public CommandPreset Preset { get; set; }
            public string Label { get; set; }
            public string Command { get; set; }
            public bool Selected { get; set; }
        }

        private readonly List<CommandRow> rows = new List<CommandRow>();

        internal CommandPreset SelectedPreset { get; private set; }
        internal Dictionary<CommandPreset, string> Commands { get; private set; }

        internal CommandInputDialog(CommandPreset selected, IReadOnlyDictionary<CommandPreset, string> commands)
        {
            InitializeComponent();
            foreach (var preset in PresetCommands.Defaults.Keys)
            {
                rows.Add(new CommandRow
                {
                    Preset = preset,
                    Label = preset == CommandPreset.GoogleAntigravity ? "Google Antigravity" : preset.ToString(),
                    Command = commands[preset],
                    Selected = preset == selected
                });
            }
            CommandRows.ItemsSource = rows;
        }

        private void CommandField_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (((TextBox)sender).Tag is RadioButton preset)
                preset.SetCurrentValue(RadioButton.IsCheckedProperty, true);
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var row = (CommandRow)button.DataContext;
            var field = (TextBox)button.Tag;
            field.SetCurrentValue(TextBox.TextProperty, PresetCommands.Defaults[row.Preset]);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = rows.First(row => row.Selected);
            if (selected.Preset == CommandPreset.Custom && string.IsNullOrWhiteSpace(selected.Command))
            {
                MessageBox.Show(this, "Enter a custom command or select a preset.", Title);
                return;
            }

            SelectedPreset = selected.Preset;
            Commands = rows.ToDictionary(row => row.Preset, row => string.IsNullOrWhiteSpace(row.Command)
                ? PresetCommands.Defaults[row.Preset] : row.Command.Trim());
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
