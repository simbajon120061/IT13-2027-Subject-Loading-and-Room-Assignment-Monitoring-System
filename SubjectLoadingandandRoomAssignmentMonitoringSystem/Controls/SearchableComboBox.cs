using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal sealed class SearchableComboBox : ComboBox
    {
        private List<Choice> choices = new List<Choice>();
        public SearchableComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDown;
            DropDownHeight = 240;
            IntegralHeight = false;
        }

        public void SetChoices<T>(IEnumerable<T> values, Func<T, string> display)
        {
            choices = values.Select(value => new Choice { Value = value, Text = display(value) }).ToList();
            BeginUpdate();
            Items.Clear();
            Items.AddRange(choices.Cast<object>().ToArray());
            EndUpdate();
            SelectedIndex = -1;
            Text = "";
        }

        public T SelectedObject<T>()
            where T : class
        {
            Choice choice = SelectedItem as Choice;
            return choice != null && string.Equals(Text, choice.Text, StringComparison.Ordinal) ? choice.Value as T : null;
        }

        public void Choose(object value)
        {
            Choice choice = choices.FirstOrDefault(item => ReferenceEquals(item.Value, value));
            if (choice != null && !Items.Contains(choice))
                Items.Add(choice);
            SelectedItem = choice;
        }

        protected override void OnTextUpdate(EventArgs e)
        {
            string query = Text;
            BeginUpdate();
            Items.Clear();
            Items.AddRange(choices.Where(item => item.Text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).Cast<object>().ToArray());
            SelectedIndex = -1;
            Text = query;
            SelectionStart = query.Length;
            SelectionLength = 0;
            EndUpdate();
            if (Focused && Items.Count > 0)
            {
                DroppedDown = true;
                Cursor.Current = Cursors.IBeam;
            }

            base.OnTextUpdate(e);
        }

        private sealed class Choice
        {
            public object Value;
            public string Text;
            public override string ToString()
            {
                return Text;
            }
        }
    }
}
