using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLy.Views
{
    internal static class KeyboardFormBehavior
    {
        public static void HandleEnter(KeyEventArgs e, Control[] inputs, Action save)
        {
            if (e.Key != Key.Enter)
                return;

            int currentIndex = Array.FindIndex(inputs, input => input.IsKeyboardFocusWithin);
            if (currentIndex < 0)
                return;

            Control current = inputs[currentIndex];
            if (current is TextBox { AcceptsReturn: true })
            {
                if (Keyboard.Modifiers == ModifierKeys.Control && currentIndex == inputs.Length - 1)
                {
                    e.Handled = true;
                    save();
                }
                return;
            }

            if (Keyboard.Modifiers != ModifierKeys.None
                || current is ComboBox { IsDropDownOpen: true }
                || current is DatePicker { IsDropDownOpen: true })
                return;

            e.Handled = true;
            if (currentIndex < inputs.Length - 1)
            {
                inputs[currentIndex + 1].Focus();
                return;
            }

            save();
        }
    }
}
