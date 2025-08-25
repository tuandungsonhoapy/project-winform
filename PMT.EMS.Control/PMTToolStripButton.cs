using PMT.EMS.Control.Enum;
using PMT.EMS.Enum;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace PMT.EMS.Control
{
    [ToolboxItem(true)]
    public class PMTToolStripButton : ToolStripButton
    {
        private ToolStripType _type = ToolStripType.None;
        private bool _userCustomText = false;
        private PermissionType _permissionType = PermissionType.NONE;

        /// <summary>Thiết lập "Type" cho button.</summary>
        [DefaultValue(ToolStripType.None)]
        public ToolStripType Type
        {
            get { return _type; }
            set
            {
                _type = value;
                // Nếu không cho phép custom text thì set text mặc định theo Type
                if (!UserCustomText)
                    this.Text = GetDefaultTextByType(_type);
            }
        }

        /// <summary>
        /// Nếu true, bạn tự set Text; nếu false, Text sẽ theo Type.
        /// </summary>
        [DefaultValue(false)]
        public bool UserCustomText
        {
            get { return _userCustomText; }
            set
            {
                _userCustomText = value;
                if (!_userCustomText)
                    this.Text = GetDefaultTextByType(Type);
            }
        }

        /// <summary>Thiết lập permission type: NONE/ADD/SAVE/DELETE/SPECIAL.</summary>
        [DefaultValue(PermissionType.NONE)]
        public PermissionType PermissionType
        {
            get { return _permissionType; }
            set { _permissionType = value; }
        }

        public PMTToolStripButton()
        {
            this.DisplayStyle = ToolStripItemDisplayStyle.Text;
            // Đảm bảo có text hợp lệ ngay khi khởi tạo nếu không custom
            if (!UserCustomText)
                this.Text = GetDefaultTextByType(Type);
        }

        /// <summary>
        /// Gọi sự kiện Click một cách thủ công (ẩn phương thức gốc vì không virtual).
        /// Dùng khi bạn muốn "bấm" nút bằng code.
        /// </summary>
        public new void PerformClick()
        {
            // ToolStripItem.PerformClick() không virtual => gọi OnClick để raise event
            this.OnClick(EventArgs.Empty);
        }

        private string GetDefaultTextByType(ToolStripType type)
        {
            switch (type)
            {
                case ToolStripType.AddNew: return "Thêm mới";
                case ToolStripType.Edit: return "Sửa";
                case ToolStripType.Delete: return "Xóa";
                case ToolStripType.Save: return "Lưu";
                case ToolStripType.Undo: return "Hoàn tác";
                case ToolStripType.Import: return "Nhập";
                case ToolStripType.Accept: return "Duyệt";
                case ToolStripType.Refresh: return "Tải lại";
                case ToolStripType.Search: return "Tìm kiếm";
                case ToolStripType.Close: return "Đóng";
                default: return this.Text;
            }
        }
    }
}
