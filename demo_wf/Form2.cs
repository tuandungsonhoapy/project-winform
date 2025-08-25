using DataAccess;
using DataAccess.DataObject;
using DataAccess.Repository;
using PMT.EMS.Controls;
using PMT.EMS.Entity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace demo_wf
{
    public partial class Form2 : Form
    {

        private readonly StudentRepository _studentRepository = new StudentRepository();
        private PMTBindingSource bindingSource = new PMTBindingSource();

        private List<Student> _originalData;
        private List<Student> _addedRows = new List<Student>();
        private List<Student> _modifiedRows = new List<Student>();
        private List<Student> _deletedRows = new List<Student>();

        private bool isEditMode = false;

        public Form2()
        {
            InitializeComponent();
            //LoadTableConfig();
            LoadData();
            LoadConfig();

            SetEditMode(false);
        }

        private void LoadConfig()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Cho phép chỉnh sửa trực tiếp
            dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.AllowUserToDeleteRows = true;

            // Thiết lập chọn cả dòng
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false; // Chỉ cho phép chọn một dòng tại một thời điểm

            // Hiển thị visual đẹp hơn khi chọn
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.RowHeadersDefaultCellStyle.SelectionBackColor = Color.LightBlue;

            // Tự động điều chỉnh kích thước cột
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Gắn toolstrip button vào PMTBindingSource
            this.bindingSource.ToolStripButtonUndo = this.pmtTsbUndo;
            this.bindingSource.ToolStripButtonDelete = this.pmtTsbDelete;
            this.bindingSource.ToolStripButtonSave = this.pmtTsbSave;
            this.bindingSource.ToolStripButtonExcel = this.pmtTsbExcel;

            // Sự kiện để xử lý ComboBox
            dataGridView1.EditingControlShowing += DataGridView1_EditingControlShowing;
            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;

            // Gắn sự kiện binding source
            this.bindingSource.OnSaveRequested += BindingSource_OnSaveRequested;
        }

        private async void BindingSource_OnSaveRequested(object sender, EventArgs e)
        {
            try
            {
                var bs = sender as PMTBindingSource;

                List<Student> students = bs.ToList<Student>();

                var studentsToInsert = this.bindingSource.Cast<Student>()
                                    .Where(x => x.State == ObjectState.Added)
                                    .ToList();

                var studentsToUpdate = this.bindingSource.Cast<Student>()
                                    .Where(x => x.State == ObjectState.Modified)
                                    .ToList();

                List<Student_Insert> student_Inserts = new List<Student_Insert>();

                foreach (var student in studentsToInsert)
                {
                    student_Inserts.Add(new Student_Insert
                    {
                        UserName = student.UserName,
                        Password = student.Password,
                        Name = student.Name,
                        Birthday = student.Birthday,
                        Gender = student.Gender
                    });
                }

                List<int> studentIdsToDelete = new List<int>();

                foreach (Student student in bs.DeletedObjects)
                {
                    studentIdsToDelete.Add(student.Id);
                }

                var (inserted, updated, deleted) = await _studentRepository.SaveAllAsync(
                    student_Inserts, studentsToUpdate, studentIdsToDelete
                    );

                MessageBox.Show($"Inserted: {inserted}, Updated: {updated}, Deleted: {deleted}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void DataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridView1.CurrentCell.ColumnIndex == dataGridView1.Columns["Gender"].Index && e.Control is ComboBox comboBox)
            {
                // Đảm bảo ComboBox có thể xổ xuống
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                comboBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox comboBox && dataGridView1.CurrentCell != null)
            {
                // Áp dụng giá trị được chọn vào ô
                dataGridView1.CurrentCell.Value = comboBox.SelectedItem;
                dataGridView1.EndEdit(); // Kết thúc chỉnh sửa để trigger ListChanged
            }
        }

        private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Đảm bảo UI được làm mới sau khi binding
            dataGridView1.Refresh();
        }

        private void LoadTableConfig()
        {
            dataGridView1.AutoGenerateColumns = false;

            // Cột CheckBox
            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Check",
                HeaderText = "Select"
            });

            // Cột Id
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                ReadOnly = true // ID không cho chỉnh sửa
            });

            // Cột Name
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                DataPropertyName = "Name",
                HeaderText = "Name"
            });

            // Cột Gender (ComboBox)
            var genderColumn = new DataGridViewComboBoxColumn
            {
                Name = "Gender",
                DataPropertyName = "Gender",
                HeaderText = "Gender",
                DataSource = new List<string> { "Male", "Female" },
                ValueType = typeof(string),
                FlatStyle = FlatStyle.Flat // Cải thiện giao diện
            };
            dataGridView1.Columns.Add(genderColumn);

            // Cột Birthday
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Birthday",
                DataPropertyName = "Birthday",
                HeaderText = "Birthday"
            });
        }
        private async void LoadData()
        {
            try
            {
                var students = await _studentRepository.Student_GetListAsync();
                bindingSource.DataSource = students;
                dataGridView1.DataSource = bindingSource;

                // Binding controls
                txtName.DataBindings.Clear();
                cbbGender.DataBindings.Clear();
                dtpBirthday.DataBindings.Clear();
                txtStudentId.DataBindings.Clear();
                txtUserName.DataBindings.Clear();

                txtName.DataBindings.Add("Text", bindingSource, "Name", true, DataSourceUpdateMode.OnPropertyChanged);
                cbbGender.DataBindings.Add("Text", bindingSource, "Gender", true, DataSourceUpdateMode.OnPropertyChanged);
                dtpBirthday.DataBindings.Add("Value", bindingSource, "Birthday", true, DataSourceUpdateMode.OnPropertyChanged);
                txtStudentId.DataBindings.Add("Text", bindingSource, "Id", true, DataSourceUpdateMode.OnPropertyChanged);
                txtUserName.DataBindings.Add("Text", bindingSource, "UserName", true, DataSourceUpdateMode.OnPropertyChanged);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

        private async void RefreshData()
        {
            try
            {
                var students = await _studentRepository.Student_GetListAsync();
                bindingSource.DataSource = students;
                dataGridView1.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetEditMode(bool editMode)
        {
            isEditMode = editMode;

            // Cập nhật giao diện dựa trên chế độ chỉnh sửa
            dataGridView1.AllowUserToAddRows = editMode;
            dataGridView1.AllowUserToDeleteRows = editMode;
            dataGridView1.ReadOnly = !editMode;

            this.pmtTsbDelete.Enabled = editMode;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < bindingSource.Count)
            {
                var student = (Student)bindingSource[e.RowIndex];
                // Kiểm tra xem dòng có phải là dòng mới được thêm hay không
                if (!_addedRows.Contains(student) && !_modifiedRows.Contains(student))
                {
                    _modifiedRows.Add(student);
                }
            }
        }

        private void dataGridView1_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            var newStudent = (Student)e.Row.DataBoundItem;
            if (newStudent != null && !_addedRows.Contains(newStudent))
            {
                _addedRows.Add(newStudent);
            }
        }

        private void dataGridView1_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {

        }

        private void pmtTsbEdit_Click(object sender, System.EventArgs e)
        {
            if (!isEditMode)
            {
                // Chuyển sang chế độ chỉnh sửa
                SetEditMode(true);
            }
            else
            {
                // Lưu thay đổi và thoát chế độ chỉnh sửa
                SetEditMode(false);
            }
        }

        private void pmtTsbDelete_Click(object sender, System.EventArgs e)
        {
            //if (!isEditMode)
            //{
            //    MessageBox.Show("Vui lòng bật chế độ chỉnh sửa trước khi xóa.");
            //    return;
            //}

            //if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0 || dataGridView1.CurrentRow.Index > dataGridView1.RowCount)
            //{
            //    MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo",
            //                  MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}

            //int rowIndex = dataGridView1.CurrentRow.Index;

            //var student = (Student)bindingSource[rowIndex];

            //var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên {student.Name} không?", "Xác nhận xóa",
            //                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //if (result == DialogResult.Yes)
            //{
            //    bindingSource.RemoveAt(rowIndex);

            //    if (this._addedRows.Contains(student))
            //    {
            //        // Nếu là dòng mới được thêm, xóa khỏi danh sách _addedRows
            //        this._addedRows.Remove(student);
            //    }
            //    else if (this._modifiedRows.Contains(student))
            //    {
            //        // Nếu là dòng đã chỉnh sửa, xóa khỏi danh sách _modifiedRows
            //        this._modifiedRows.Remove(student);
            //    }
            //    else
            //    {
            //        // Nếu là dòng đã xóa, thêm vào danh sách _deletedRows
            //        this._deletedRows.Add(student);
            //    }
            //}
        }

        private async void pmtTsbSave_Click(object sender, System.EventArgs e)
        {
            //try
            //{
            //    List<Student_Insert> student_Inserts = new List<Student_Insert>();

            //    foreach (var student in _addedRows)
            //    {
            //        student_Inserts.Add(new Student_Insert
            //        {
            //            Name = student.Name,
            //            Birthday = student.Birthday,
            //            Gender = student.Gender
            //        });
            //    }

            //    List<int> studentIdsToDelete = new List<int>();

            //    foreach (var student in _deletedRows)
            //    {
            //        studentIdsToDelete.Add(student.Id);
            //    }

            //    var (inserted, updated, deleted) = await _studentRepository.SaveAllAsync(
            //        student_Inserts, this._modifiedRows, studentIdsToDelete
            //        );

            //    MessageBox.Show($"Inserted: {inserted}, Updated: {updated}, Deleted: {deleted}");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
        }

        private void pmtTsbRefresh_Click(object sender, EventArgs e)
        {
            // Xóa tất cả các thay đổi đã thực hiện
            _addedRows.Clear();
            _modifiedRows.Clear();
            _deletedRows.Clear();


            int? selectedRowIndex = dataGridView1.CurrentRow?.Index;

            // Tải lại dữ liệu từ cơ sở dữ liệu
            RefreshData();

            if (selectedRowIndex.HasValue && selectedRowIndex < dataGridView1.Rows.Count)
            {
                dataGridView1.CurrentCell = dataGridView1.Rows[selectedRowIndex.Value].Cells[0];
            }

            MessageBox.Show("Dữ liệu đã được làm mới thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
