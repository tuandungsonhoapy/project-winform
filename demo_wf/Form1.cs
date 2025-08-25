using demo_wf.Repository;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace demo_wf
{
    public partial class Form1 : Form
    {
        private BindingSource pmtBindingSource1 = new BindingSource();
        private readonly StudentRepository _studentRepository = new StudentRepository();
        // Change the assignment of _studentRepository from InitializePmtBindingSource to the constructor.
        // Remove the assignment from InitializePmtBindingSource.

        public Form1()
        {
            InitializeComponent();
            this._studentRepository = new StudentRepository(); // <-- Move this here
            InitializePmtBindingSource();

            if (System.ComponentModel.LicenseManager.UsageMode !=
        System.ComponentModel.LicenseUsageMode.Designtime)
            {
                //this.pmtBindingSource1 = new BindingSource();

                //dataGridView1.DataSource = _bindingSource;
            }
        }

        private void InitializePmtBindingSource()
        {
            var studentsFromDb = _studentRepository.Student_GetList();
            pmtBindingSource1.DataSource = new BindingList<Student>(studentsFromDb);


            this.pmtBindingSource1.AllowNew = true;

            // Gán BindingSource cho DataGridView
            this.dataGridView1.DataSource = this.pmtBindingSource1;
            //this.pmtBindingSource1.GridGrouping = this.dataGridView1;

            //// Bật sự kiện undo/delete
            //this.pmtBindingSource1.AllowEventUndo = true;
            //this.pmtBindingSource1.AllowEventDelete = true;

            //// Gán các tsb
            //this.pmtBindingSource1.ToolStripButtonUndo = this.pmtTsbUndo;
            //this.pmtBindingSource1.ToolStripButtonDelete = this.pmtTsbDelete;
            //this.pmtBindingSource1.ToolStripButtonSave = this.pmtTsbSave;

            dataGridView1.AutoGenerateColumns = true;   // Tự tạo column dựa trên DataSource
            dataGridView1.AllowUserToAddRows = true;    // Cho phép thêm dòng mới
            dataGridView1.AllowUserToDeleteRows = true; // Cho phép xóa dòng
            dataGridView1.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2; // Chỉnh sửa trực tiếp

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.ReadOnly = false;
            }


            //this.pmtBindingSource1.BeforeAction += (s, e) =>
            //{
            //    if (e.Action == PMTBindingSource<Student>.EnumAction.Delete)
            //    {
            //        if (MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
            //            e.CancelAction = true;
            //    }
            //};

            //this.pmtBindingSource1.BackupData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        //private async void btnAdd_Click(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(tbName.Text) || cbbGender.SelectedItem == null)
        //    {
        //        MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
        //        return;
        //    }
        //    var name = tbName.Text;
        //    var gender = cbbGender.SelectedItem.ToString();
        //    var birthday = dtpBirthday.Value.Date;

        //    var newStudentId = await this._studentRepository.Student_Insert(
        //            new Student_Insert(name, gender, birthday)
        //        );

        //    if (newStudentId > 0)
        //    {
        //        MessageBox.Show($"Thêm thành công sinh viên mới với ID: {newStudentId}");

        //        var newStudent = new Student
        //        {
        //            Id = newStudentId,
        //            Name = name,
        //            Gender = gender,
        //            Birthday = birthday
        //        };

        //        this._bindingSource.Add(newStudent);
        //    }
        //    else
        //    {
        //        MessageBox.Show("Thêm sinh viên không thành công.");
        //    }
        //}

        //private void btnLoadData_Click(object sender, EventArgs e)
        //{
        //    var studentsFromDb = _studentRepository.Student_GetList();

        //    // Gán danh sách từ database vào BindingSource
        //    _bindingSource.DataSource = null;
        //    _bindingSource.DataSource = studentsFromDb;
        //}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pmtToolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void pmtTsbDelete_Click(object sender, EventArgs e)
        {

        }

        private void pmtTsbAddNew_Click(object sender, EventArgs e)
        {

        }

        private void pmtTsbSave_Click(object sender, EventArgs e)
        {

        }
    }
}
