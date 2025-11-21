using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGrid
{
    public partial class Form1 : Form
    {
        List<Student> _students;

        public Form1()
        {
            _students = new List<Student>();
            InitializeComponent();
        }

        /// <summary>
        /// Listener for close button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Listener where new student is added to the grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bAdd_Click(object sender, EventArgs e)
        {
            using (AddForm form = new AddForm())
            {
                if (DialogResult.OK != form.ShowDialog())
                    return;

                if (_students.Any(x => x.University.Equals(form.Student.University)
                    && x.FacultyNo.Equals(form.Student.FacultyNo)))
                {
                    MessageBox.Show(
                        "Duplicate entry of University and Faculty Number.",
                        "Error",
                        MessageBoxButtons.OK);
                    return;
                }

                _students.Add(form.Student);
                SetData();
            }
        }

        /// <summary>
        /// Sets grid data
        /// </summary>
        private void SetData()
        {
            gStudents.DataSource = _students.OrderBy(x => x.Name).ToArray();
        }

        /// <summary>
        /// Update already existing student
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bUpdate_Click(object sender, EventArgs e)
        {
            if (gStudents.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Please select row for update");
                return;
            }

            Student studentToUpdate = gStudents.SelectedRows[0].DataBoundItem as Student;

            using (AddForm form = new AddForm(studentToUpdate))
            {
                if (DialogResult.OK != form.ShowDialog())
                    return;

                if (_students.Any(x => x.Id != form.Student.Id
                    && x.University.Equals(form.Student.University)
                    && x.FacultyNo.Equals(form.Student.FacultyNo)))
                {
                    MessageBox.Show(
                        "Duplicate entry of University and Faculty Number.",
                        "Error",
                        MessageBoxButtons.OK);
                    return;
                }

                ReplaceStudent(form.Student);
                SetData();
            }
        }

        /// <summary>
        /// Replaces existing student in the list
        /// </summary>
        /// <param name="student"></param>
        private void ReplaceStudent(Student student)
        {
            int index = _students.FindIndex(s => s.Id == student.Id);
            if (index != -1)
                _students[index] = student;
        }

        /// <summary>
        /// Deletes existing student
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bDelete_Click(object sender, EventArgs e)
        {
            if (gStudents.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Please select row for update");
                return;
            }

            Student student = gStudents.SelectedRows[0].DataBoundItem as Student;

            _students.RemoveAll(s => s.Id == student.Id);

            SetData();
        }
    }
}
