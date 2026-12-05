using System;
using System.Collections.Generic;

namespace ClaudeVS
{
    internal enum CommandPreset
    {
        Copilot,
        Claude,
        Codex,
        GoogleAntigravity,
        Custom
    }

    internal static class PresetCommands
    {
        public static readonly IReadOnlyDictionary<CommandPreset, string> Defaults = new Dictionary<CommandPreset, string>
        {
            { CommandPreset.Copilot, "copilot" },
            { CommandPreset.Claude, @"%USERPROFILE%\.local\bin\claude.exe" },
            { CommandPreset.Codex, "codex" },
            { CommandPreset.GoogleAntigravity, "agy" },
            { CommandPreset.Custom, "" }
        };

        public static CommandPreset ImportLastCommand(string command, IDictionary<CommandPreset, string> commands)
        {
            if (string.IsNullOrWhiteSpace(command))
                return CommandPreset.Claude;

            if (string.Equals(command, "gemini", StringComparison.OrdinalIgnoreCase))
                return CommandPreset.GoogleAntigravity;

            if (string.Equals(command, "claude", StringComparison.OrdinalIgnoreCase))
            {
                commands[CommandPreset.Claude] = command;
                return CommandPreset.Claude;
            }

            foreach (var preset in Defaults)
            {
                if (string.Equals(command, preset.Value, StringComparison.OrdinalIgnoreCase))
                    return preset.Key;
            }

            commands[CommandPreset.Custom] = command;
            return CommandPreset.Custom;
        }
    }
}
