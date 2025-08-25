using System.ComponentModel;

namespace CustomControls
{
    public class PMTBindingSource
    {
        // ========== PROPERTIES ==========
        [DefaultValue(false)]
        public bool AllowEventUndo { get; set; } = false;

        [DefaultValue(false)]
        public bool AllowEventDelete { get; set; } = false;

        [DefaultValue(null)]
        public ToolStripButton ToolStripButtonUndo { get; set; }

        [DefaultValue(null)]
        public ToolStripButton ToolStripButtonDelete { get; set; }

        [DefaultValue(null)]
        public ToolStripButton ToolStripButtonSave { get; set; }

        [DefaultValue(null)]
        public ToolStripButton ToolStripButtonExcel { get; set; }

        [DefaultValue(null)]
        public ToolStripButton ToolStripButtonPrint { get; set; }

        [DefaultValue(null)]
        public ToolStripDropDownButton ToolStripDropDownButtonExcel { get; set; }

        [DefaultValue(null)]
        public ToolStripDropDownButton ToolStripDropDownButtonPrint { get; set; }

        [DefaultValue(false)]
        public bool RemoveNewObjectOnUndoOrRollback { get; set; } = false;

        public bool HasCurrent => this.Current != null;

    }
}
