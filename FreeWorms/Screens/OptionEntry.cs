using System;

namespace WormsMonoGame
{
    /// <summary>
    /// Entrada de menu con una lista de valores ("ETIQUETA: VALOR"). Izquierda/derecha cambian el
    /// valor; Enter pasa al siguiente (con vuelta al principio).
    /// </summary>
    public class OptionEntry : MenuEntry
    {
        private readonly string label;
        private string[] values;
        private int index;

        public event EventHandler Changed;

        public OptionEntry(string label, string[] values, int index) : base("")
        {
            this.label = label;
            SetValues(values, index);
        }

        public int Index
        {
            get { return index; }
            set { index = Clamp(value); UpdateText(); }
        }

        public void SetValues(string[] newValues, int newIndex)
        {
            values = newValues;
            index = Clamp(newIndex);
            UpdateText();
        }

        private int Clamp(int i) { return values.Length == 0 ? 0 : Math.Max(0, Math.Min(i, values.Length - 1)); }

        private void UpdateText() { Text = label + ": " + (values.Length > 0 ? values[index] : "-"); }

        private void Step(int direction)
        {
            if (values.Length == 0) return;
            index = (index + direction + values.Length) % values.Length;
            UpdateText();
            if (Changed != null) Changed(this, EventArgs.Empty);
        }

        protected internal override void OnSelectEntry() { Step(1); }

        protected internal override bool OnLeftRight(int direction)
        {
            if (values.Length < 2) return false;
            Step(direction);
            return true;
        }
    }
}
