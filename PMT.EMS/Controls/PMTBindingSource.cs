using PMT.EMS.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace PMT.EMS.Controls
{
    public class PMTBindingSource : BindingSource
    {
        private bool _allowEventUndo = true;
        private bool _allowEventDelete = true;
        private ToolStripButton _toolStripButtonUndo;
        private ToolStripButton _toolStripButtonDelete;
        private ToolStripButton _toolStripButtonSave;
        private ToolStripButton _toolStripButtonExcel;
        private ToolStripButton _toolStripButtonPrint;
        private ToolStripDropDownButton _toolStripDropDownButtonExcel;
        private ToolStripDropDownButton _toolStripDropDownButtonPrint;
        private Control _gridGrouping;
        private bool _removeNewObjectOnUndoOrRollback = true;

        private readonly List<EntityBase> _deletedObjects = new List<EntityBase>();

        public event EventHandler OnSaveRequested;

        private readonly Dictionary<EntityBase, EntityBase> _snapshotData
            = new Dictionary<EntityBase, EntityBase>();

        public IReadOnlyList<EntityBase> DeletedObjects => _deletedObjects;
        public IReadOnlyDictionary<EntityBase, EntityBase> SnapshotData => _snapshotData;

        private bool _isUndoing = false;

        private bool _isSaving = false;

        // Constructor cơ bản
        public PMTBindingSource() : base()
        {
            this.ListChanged += CustomBindingSource_ListChanged;
            this.DataSourceChanged += CustomBindingSource_DataSourceChanged;
        }

        // Override nếu cần để hỗ trợ tracking
        protected override void OnListChanged(ListChangedEventArgs e)
        {
            base.OnListChanged(e);
            // Sau này dùng để update UI buttons (enable/disable)
        }

        // Thuộc tính: AllowEventUndo
        [DefaultValue(true)]
        public bool AllowEventUndo
        {
            get => _allowEventUndo;
            set => _allowEventUndo = value;
        }

        // Thuộc tính: AllowEventDelete
        [DefaultValue(true)]
        public bool AllowEventDelete
        {
            get => _allowEventDelete;
            set => _allowEventDelete = value;
        }

        // Thuộc tính: ToolStripButtonUndo
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripButton ToolStripButtonUndo
        {
            get => _toolStripButtonUndo;
            set
            {
                if (_toolStripButtonUndo != value)
                {
                    // Hủy đăng ký event cũ nếu có
                    if (_toolStripButtonUndo != null)
                        _toolStripButtonUndo.Click -= ToolStripButtonUndo_Click;

                    _toolStripButtonUndo = value;

                    // Đăng ký event mới
                    if (_toolStripButtonUndo != null)
                    {
                        _toolStripButtonUndo.Click += ToolStripButtonUndo_Click;
                        UpdateButtonStates(); // Update enable/disable
                    }
                }
            }
        }

        // Thuộc tính: ToolStripButtonDelete
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripButton ToolStripButtonDelete
        {
            get => _toolStripButtonDelete;
            set
            {
                if (_toolStripButtonDelete != value)
                {
                    if (_toolStripButtonDelete != null)
                        _toolStripButtonDelete.Click -= ToolStripButtonDelete_Click;

                    _toolStripButtonDelete = value;

                    if (_toolStripButtonDelete != null)
                    {
                        _toolStripButtonDelete.Click += ToolStripButtonDelete_Click;
                        UpdateButtonStates();
                    }
                }
            }
        }

        // Thuộc tính: ToolStripButtonSave
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripButton ToolStripButtonSave
        {
            get => _toolStripButtonSave;
            set
            {
                if (_toolStripButtonSave != value)
                {
                    if (_toolStripButtonSave != null)
                        _toolStripButtonSave.Click -= ToolStripButtonSave_Click;

                    _toolStripButtonSave = value;

                    if (_toolStripButtonSave != null)
                    {
                        _toolStripButtonSave.Click += ToolStripButtonSave_Click;
                        UpdateButtonStates();
                    }
                }
            }
        }

        // Thuộc tính: ToolStripButtonExcel
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripButton ToolStripButtonExcel
        {
            get => _toolStripButtonExcel;
            set
            {
                if (_toolStripButtonExcel != value)
                {
                    if (_toolStripButtonExcel != null)
                        _toolStripButtonExcel.Click -= ToolStripButtonExcel_Click;

                    _toolStripButtonExcel = value;

                    if (_toolStripButtonExcel != null)
                    {
                        _toolStripButtonExcel.Click += ToolStripButtonExcel_Click;
                        UpdateButtonStates();
                    }
                }
            }
        }

        // Thuộc tính: ToolStripButtonPrint
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripButton ToolStripButtonPrint
        {
            get => _toolStripButtonPrint;
            set
            {
                if (_toolStripButtonPrint != null)
                    _toolStripButtonPrint.Click -= ToolStripButtonPrint_Click;

                _toolStripButtonPrint = value;

                if (_toolStripButtonPrint != null)
                {
                    _toolStripButtonPrint.Click += ToolStripButtonPrint_Click;
                    UpdateButtonStates();
                }
            }
        }

        // Thuộc tính: ToolStripDropDownButtonExcel
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripDropDownButton ToolStripDropDownButtonExcel
        {
            get => _toolStripDropDownButtonExcel;
            set => _toolStripDropDownButtonExcel = value; // Event DropDownItemClicked sẽ thêm sau
        }

        // Thuộc tính: ToolStripDropDownButtonPrint
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ToolStripDropDownButton ToolStripDropDownButtonPrint
        {
            get => _toolStripDropDownButtonPrint;
            set => _toolStripDropDownButtonPrint = value; // Event DropDownItemClicked sẽ thêm sau
        }

        // Thuộc tính: GridGrouping (giả sử là Control, thay bằng type cụ thể nếu cần)
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Control GridGrouping
        {
            get => _gridGrouping;
            set
            {
                _gridGrouping = value;
                if (_gridGrouping != null)
                {
                    // Có thể thêm logic để refresh grid khi data thay đổi
                    UpdateButtonStates();
                }
            }
        }

        // Thuộc tính: RemoveNewObjectOnUndoOrRollback
        [DefaultValue(true)]
        public bool RemoveNewObjectOnUndoOrRollback
        {
            get => _removeNewObjectOnUndoOrRollback;
            set => _removeNewObjectOnUndoOrRollback = value;
        }

        // Thuộc tính: HasCurrent
        [DefaultValue(false)]
        public bool HasCurrent => Current != null;

        public EntityBase GetCurrentObject()
        {
            return Current as EntityBase;
        }

        public T GetGenericCurrent<T>() where T : class
        {
            return Current as T;
        }

        public List<T> ToList<T>()
        {
            return this.Cast<T>().ToList();
        }

        public bool HasModifiedData()
        {
            return this.Cast<EntityBase>().Any(item => item.State == ObjectState.Modified);
        }

        public bool HasAddedData()
        {
            return this.Cast<EntityBase>().Any(item => item.State == ObjectState.Added);
        }

        public bool HasDeleteData()
        {
            return _deletedObjects.Any();
        }

        public bool HasChangedData()
        {
            return HasModifiedData() || HasAddedData() || HasDeleteData();
        }

        public void DeleteCurrent()
        {
            if (!AllowEventDelete || !HasCurrent)
                return;

            var current = GetCurrentObject();
            if (current != null)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa bản ghi này?", "Xác nhận xóa",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    if (current.State == ObjectState.Added)
                    {
                        // Nếu là mới, xóa trực tiếp
                        RemoveCurrent();
                    }
                    else
                    {
                        // Đánh dấu xóa và lưu vào _deletedObjects để Undo
                        current.State = ObjectState.Deleted;
                        _deletedObjects.Add(current);
                        RemoveCurrent();
                    }
                }
            }
        }

        public new void EndEdit()
        {
            base.EndEdit();
            if (_isUndoing) return;
            // Đảm bảo tất cả pending edits được áp dụng
            if (Current is EntityBase entity)
            {
                if (entity.State == ObjectState.Unchanged)
                    entity.State = ObjectState.Modified;
            }
        }

        public void Undo()
        {
            if (!AllowEventUndo)
                return;

            _isUndoing = true;

            try
            {
                // Khôi phục các object đã xóa
                foreach (var deleted in _deletedObjects.ToList())
                {
                    deleted.State = ObjectState.Unchanged;
                    Add(deleted);
                }
                _deletedObjects.Clear();

                // Xóa các object mới nếu RemoveNewObjectOnUndoOrRollback = true
                if (RemoveNewObjectOnUndoOrRollback)
                {
                    var newItems = this.Cast<EntityBase>().Where(item => item.State == ObjectState.Added).ToList();
                    foreach (var item in newItems)
                    {
                        Remove(item);
                    }
                }

                // Reset các object Modified về Unchanged
                foreach (var kvp in _snapshotData.ToList())
                {
                    var entity = kvp.Key;
                    var snapshot = kvp.Value;
                    if (entity.State == ObjectState.Modified)
                    {
                        int index = IndexOf(entity);
                        if (index >= 0)
                        {
                            this[index] = snapshot.Clone();
                            ((EntityBase)this[index]).State = ObjectState.Unchanged;
                        }
                    }
                }

                // Refresh UI
                ResetBindings(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thực hiện Undo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isUndoing = false;
            }
        }
        public void RollBack()
        {
            Undo();
        }

        public List<T> GetCheckedItems<T>() where T : class
        {
            // Giả sử GridGrouping hoặc DataGridView có checkbox column
            if (_gridGrouping is DataGridView grid)
            {
                var checkedItems = new List<T>();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.Cells.OfType<DataGridViewCheckBoxCell>().Any(cell => cell.Value is bool && (bool)cell.Value))
                    {
                        if (row.DataBoundItem is T item)
                            checkedItems.Add(item);
                    }
                }
                return checkedItems;
            }
            return new List<T>();
        }

        // Event handlers cho ToolStrip buttons (tạm thời để trống, sẽ implement ở bước sau)
        private void ToolStripButtonUndo_Click(object sender, EventArgs e)
        {
            Undo();
        }

        private void ToolStripButtonDelete_Click(object sender, EventArgs e)
        {
            DeleteCurrent();
        }

        private void ToolStripButtonSave_Click(object sender, EventArgs e)
        {
            _isSaving = true;

            try
            {
                OnSaveRequested?.Invoke(this, EventArgs.Empty);

                // Làm mới dữ liệu snapshot
                RefreshSnapShotData();

                // Đưa trạng thái toàn bộ dữ liệu về Unchanged
                foreach (var item in this.Cast<EntityBase>())
                {
                    item.State = ObjectState.Unchanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
            }
        }

        private void ToolStripButtonExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Export Excel (chưa implement).");
        }

        private void ToolStripButtonPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print (chưa implement).");
        }

        public void RefreshSnapShotData()
        {
            _snapshotData.Clear();
            if (DataSource is IEnumerable<EntityBase> entities)
            {
                foreach (var entity in entities)
                {
                    if (!_snapshotData.ContainsKey(entity))
                    {
                        _snapshotData[entity] = entity.Clone();
                    }
                }
            }
        }

        // Cập nhật trạng thái buttons dựa trên data
        private void UpdateButtonStates()
        {
            if (_toolStripButtonUndo != null)
                _toolStripButtonUndo.Enabled = AllowEventUndo && HasCurrent; // Ví dụ, sẽ cải tiến sau khi có HasModifiedData

            if (_toolStripButtonDelete != null)
                _toolStripButtonDelete.Enabled = AllowEventDelete && HasCurrent;

            if (_toolStripButtonSave != null)
                _toolStripButtonSave.Enabled = HasCurrent; // Sẽ cải tiến với HasChangedData

            if (_toolStripButtonExcel != null)
                _toolStripButtonExcel.Enabled = Count > 0;

            if (_toolStripButtonPrint != null)
                _toolStripButtonPrint.Enabled = Count > 0;
        }

        // Xử lý ListChanged để update UI
        private void CustomBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (_isUndoing || _isSaving) return;

            if (e.ListChangedType == ListChangedType.ItemChanged && Current is EntityBase entity)
            {
                if (entity.State == ObjectState.Unchanged)
                {
                    entity.State = ObjectState.Modified;
                }
            }

            UpdateButtonStates();
        }

        private void CustomBindingSource_DataSourceChanged(object sender, EventArgs e)
        {
            // Xóa snapshot cũ
            _snapshotData.Clear();
            _deletedObjects.Clear();

            // Lưu snapshot cho tất cả items trong DataSource
            RefreshSnapShotData();
        }
    }
}
