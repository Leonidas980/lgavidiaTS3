using System.Linq;
using Microsoft.Maui.Controls;

namespace lgavidiaS2.Behaviors
{
    public class DigitsOnlyBehavior : Behavior<Entry>
    {
        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += OnTextChanged;
            base.OnAttachedTo(entry);
        }

        // 👇 Ojo: object? (nullable)
        private void OnTextChanged(object? sender, TextChangedEventArgs e)
        {
            if (sender is not Entry entry) return;
            var newText = e.NewTextValue ?? string.Empty;
            var digitsOnly = new string(newText.Where(char.IsDigit).ToArray());
            if (digitsOnly != newText)
                entry.Text = digitsOnly;
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnTextChanged;   // 👈 que coincida exactamente
            base.OnDetachingFrom(entry);
        }
    }
}
