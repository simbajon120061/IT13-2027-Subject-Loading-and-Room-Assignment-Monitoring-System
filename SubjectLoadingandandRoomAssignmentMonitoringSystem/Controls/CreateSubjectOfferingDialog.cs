using System;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class CreateSubjectOfferingDialog : Form
    {
        public CreateSubjectOfferingDialog()
        {
            InitializeComponent();
            btnCreate.Click += BtnCreate_Click;
            btnCancel.Click += (sender, e) => DialogResult = DialogResult.Cancel;
        }

        public string SubjectName { get { return Convert.ToString(cboSubject.SelectedItem); } }
        public string ProgramCode
        {
            get
            {
                if (cboProgram.SelectedIndex == 1) return "BSIT";
                if (cboProgram.SelectedIndex == 2) return "BSCPE";
                return "BSCS";
            }
        }
        public string ProgramYear { get { return ProgramCode + " • " + Convert.ToString(cboYear.SelectedItem); } }
        public string YearLevel { get { return Convert.ToString(cboYear.SelectedItem); } }
        public string SelectedSections
        {
            get
            {
                return string.Join(", ", checkedSections.CheckedItems.Cast<object>().Select(item => Convert.ToString(item)));
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cboSubject.SelectedItem == null || cboProgram.SelectedItem == null || cboYear.SelectedItem == null)
            {
                MessageBox.Show("Choose a subject, program, and year level.", "Create Subject Offering",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (checkedSections.CheckedItems.Count == 0)
            {
                MessageBox.Show("Select at least one section for this offering.", "Create Subject Offering",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
