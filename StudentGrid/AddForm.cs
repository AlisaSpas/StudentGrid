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
    public partial class AddForm : Form
    {
        /// <summary>
        /// Public property to get Student data
        /// </summary>
        public Student Student { get; set; }


        /// <summary>
        /// Constructor for new students
        /// </summary>
        public AddForm()
        {
            InitializeComponent();
            SetComboboxValues();
        }

        /// <summary>
        /// Constructor to populate with students data
        /// </summary>
        /// <param name="student"></param>
        public AddForm(Student student)
        {
            InitializeComponent();
            SetComboboxValues();
            Student = student;
            SetStudentValuesForUpdate(student);
        }

        /// <summary>
        /// Sets already populated data from student
        /// </summary>
        /// <param name="student"></param>
        private void SetStudentValuesForUpdate(Student student)
        {
            tFaculty.Text = student.FacultyNo;
            tName.Text = student.Name;
            tSecondName.Text = student.SecondName;
            tSurname.Text = student.Surname;
            nSemester.Value = student.Semester;
            cbSpeciality.SelectedItem = student.Speciality;
            cUni.SelectedItem = student.University;
            cDegree.SelectedItem = student.Degree;
        }

        /// <summary>
        /// Sets static values for comboboxes
        /// </summary>
        private void SetComboboxValues()
        {
            cbSpeciality.Items.AddRange(StaticData.Specialities);
            cUni.Items.AddRange(StaticData.Univerisies);
            cDegree.Items.AddRange(StaticData.Degrees);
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
        /// Listener for save button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bSave_Click(object sender, EventArgs e)
        {
            string error = ValidateFields();

            if (!string.IsNullOrWhiteSpace(error))
            {
                MessageBox.Show($"Field {error} cannot be empty!", "Error", MessageBoxButtons.OK);
                return;
            }

            DialogResult = DialogResult.OK;
            int id = Student is null ? StaticData.IdCounter++ : Student.Id;

            Student = new Student()
            {
                Id = id,
                FacultyNo = tFaculty.Text,
                Name = tName.Text,
                SecondName = tSecondName.Text,
                Surname = tSurname.Text,
                Semester = (int) nSemester.Value,
                Speciality = cbSpeciality.SelectedItem as string,
                Degree = cDegree.SelectedItem as string,
                University = cUni.SelectedItem as string
            };

            Close();
        }
        
        /// <summary>
        /// Validation for empty student data
        /// </summary>
        /// <returns></returns>
        private string ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(tFaculty.Text))
                return tFaculty.Name;

            if (string.IsNullOrWhiteSpace(tName.Text))
                return tName.Name;

            if (string.IsNullOrEmpty(tSecondName.Text))
                return tSecondName.Name;

            if (string.IsNullOrEmpty(tSurname.Text))
                return tSurname.Name;

            if (cbSpeciality.SelectedItem == null)
                return cbSpeciality.Name;

            if (cDegree.SelectedItem == null)
                return cDegree.Name;

            if (cUni.SelectedItem == null)
                return cUni.Name;

            return string.Empty;
        }
    }
}
