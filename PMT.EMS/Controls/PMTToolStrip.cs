using System.ComponentModel;
using System.Windows.Forms;

namespace PMT.EMS.Controls
{
    [ToolboxItem(true)] // Hiển thị trong Toolbox
    [DesignTimeVisible(true)] // Cho phép kéo thả
    public class PMTToolStrip : ToolStrip
    {
        public PMTToolStrip() : base()
        {
            // Tránh lỗi khi chạy ở Design mode
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
        }

        // Thêm nhiều button 1 lần
        public void AddRange(params PMTToolStripButton[] buttons)
        {
            if (buttons != null && buttons.Length > 0)
                base.Items.AddRange(buttons);
        }

        public void Clear() => base.Items.Clear();

        public void Remove(PMTToolStripButton button) => base.Items.Remove(button);

        public void RemoveAt(int index) => base.Items.RemoveAt(index);

        public void RemoveByKey(string key) => base.Items.RemoveByKey(key);
    }

    public static class PMTToolStripExtensions
    {
        public static void SetButtonEnabled(this PMTToolStrip toolStrip, string name, bool enabled)
        {
            if (toolStrip.Items[name] is PMTToolStripButton btn)
                btn.Enabled = enabled;
        }

        public static void SetButtonVisible(this PMTToolStrip toolStrip, string name, bool visible)
        {
            if (toolStrip.Items[name] is PMTToolStripButton btn)
                btn.Visible = visible;
        }
    }
}
