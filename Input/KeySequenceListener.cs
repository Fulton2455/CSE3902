using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{
    /// <summary>
    /// Watches fresh key presses and runs an action when a registered sequence is typed.
    /// Keys can be aliased (for example W counts as Up) so one sequence works with either key set.
    /// The keyboard source is injectable so the matching can be unit tested without a keyboard.
    /// </summary>
    public sealed class KeySequenceListener
    {
        private const float MaxSecondsBetweenKeys = 1.0f;

        private sealed class Entry
        {
            public string Name;
            public Keys[] Sequence;
            public Action Action;
        }

        private readonly Func<KeyboardState> readKeyboard;
        private readonly IReadOnlyDictionary<Keys, Keys> aliases;
        private readonly List<Entry> entries = new List<Entry>();
        private readonly List<Keys> typed = new List<Keys>();

        private KeyboardState previous;
        private float secondsSinceLastKey;
        private int longestSequence;

        public KeySequenceListener(
            Func<KeyboardState> readKeyboard = null,
            IReadOnlyDictionary<Keys, Keys> aliases = null)
        {
            this.readKeyboard = readKeyboard ?? Keyboard.GetState;
            this.aliases = aliases ?? new Dictionary<Keys, Keys>();
            previous = this.readKeyboard();
        }

        /// <summary>Raised with the sequence name each time one fires (hook the event log here).</summary>
        public event Action<string> SequenceTriggered;

        public void Register(string name, Action action, params Keys[] sequence)
        {
            if (sequence == null || sequence.Length == 0)
                throw new ArgumentException("A sequence needs at least one key.", nameof(sequence));

            entries.Add(new Entry { Name = name, Sequence = sequence, Action = action });
            longestSequence = Math.Max(longestSequence, sequence.Length);
        }

        public void Update(GameTime gameTime)
        {
            secondsSinceLastKey += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (secondsSinceLastKey > MaxSecondsBetweenKeys)
                typed.Clear();

            KeyboardState current = readKeyboard();

            foreach (Keys key in current.GetPressedKeys())
            {
                if (previous.IsKeyDown(key))
                    continue;   // held from last frame, not a new press

                Record(key);
                if (TryFireMatch())
                    break;
            }

            previous = current;
        }

        private void Record(Keys key)
        {
            typed.Add(aliases.TryGetValue(key, out Keys canonical) ? canonical : key);
            secondsSinceLastKey = 0f;

            if (typed.Count > longestSequence)
                typed.RemoveAt(0);
        }

        private bool TryFireMatch()
        {
            foreach (Entry entry in entries)
            {
                if (!EndsWith(entry.Sequence))
                    continue;

                typed.Clear();
                entry.Action();
                SequenceTriggered?.Invoke(entry.Name);
                return true;
            }

            return false;
        }

        private bool EndsWith(Keys[] sequence)
        {
            int offset = typed.Count - sequence.Length;
            if (offset < 0)
                return false;

            for (int i = 0; i < sequence.Length; i++)
            {
                if (typed[offset + i] != sequence[i])
                    return false;
            }

            return true;
        }
    }
}