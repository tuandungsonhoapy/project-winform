using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WinControl = System.Windows.Forms.Control;
// using Syncfusion.Windows.Forms.Grid.Grouping;

namespace PMT.EMS.Control
{
    [ToolboxItem(true)]
    public class PMTGridGrouping : UserControl
    {
        // --- Properties ---

        /// <summary>Gán dữ liệu cho lưới.</summary>
        public object DataSource { get; set; }

        /// <summary>Cho phép resize cột khi thay đổi datasource.</summary>
        [DefaultValue(false)]
        public bool AllowAutoResizeWhenDataSourceChanged { get; set; } = false;

        public bool AllowAutoResizeWhenSizeChanged { get; set; } = false;

        /// <summary>Cho phép di chuyển cột.</summary>
        [DefaultValue(false)]
        public bool AllowCellMoveColumn { get; set; } = false;

        /// <summary>Cho phép edit dữ liệu.</summary>
        [DefaultValue(true)]
        public bool AllowEdit { get; set; } = true;

        /// <summary>Cho phép mở rộng group.</summary>
        [DefaultValue(true)]
        public bool AllowExpandAllGroups { get; set; } = true;

        public bool AllowMoveColumnNotResize { get; set; } = false;

        [DefaultValue(true)]
        public bool AllowNew { get; set; } = true;

        public bool AllowRemove { get; set; } = true;

        public bool AllowResizeColumnNotAutoResize { get; set; } = false;

        public bool AllowSortColumnNotResize { get; set; } = false;

        public Color ColumnColor { get; set; } = Color.Empty;

        public List<string> ColumnNotAllowResize { get; set; } = new List<string>();

        /// <summary>Control sẽ disable khi không có record.</summary>
        public WinControl ControlDisableWhenNoneRecord { get; set; } = null;

        public string DefaultCaptionText { get; set; } = "{Category} ({RecordCount})";

        public Dictionary<string, string> DicExcelFooter { get; set; } = new Dictionary<string, string>();

        public Dictionary<string, string> DicExcelRelacerData { get; set; } = new Dictionary<string, string>();

        [DefaultValue(false)]
        public bool EnableCopyAll { get; set; } = false;

        public bool EnabledDynamicFilter { get; set; } = false;

        public bool EnabledExportToExcel { get; set; } = false;

        public bool EnabledGroup { get; set; } = false;

        [DefaultValue(false)]
        public bool ExpandWhenClickCaptionRow { get; set; } = false;

        public ContextMenuStrip InternalContextMenuStripEx { get; set; }

        public bool NotAllowAutoSizeGrid { get; set; } = false;

        public Dictionary<string, int> NotAutoResizeColumn { get; set; } = new Dictionary<string, int>();

        public bool OnlyCopyAllSelectRecord { get; set; } = false;

        public bool ResizeWhenDataSourceChangedOnce { get; set; } = false;

        public Dictionary<string, int> ResizeWidths { get; set; } = new Dictionary<string, int>();

        public Color SelectionBackColor { get; set; } = Color.LightBlue;

        public DataGridViewSelectionMode SelectionMode { get; set; } = DataGridViewSelectionMode.FullRowSelect;

        public Color SelectionTextColor { get; set; } = Color.Black;

        public bool ShowedFilter { get; set; } = false;

        public bool ShowGroupCaption { get; set; } = false;

        [DefaultValue(true)]
        public bool ShowOrdinalNumber { get; set; } = true;

        // ToolStrip button binding
        public ToolStripButton ToolStripButtonAddNew { get; set; }
        public ToolStripButton ToolStripButtonExportToExcel { get; set; }
        public ToolStripButton ToolStripButtonFilter { get; set; }
        public ToolStripButton ToolStripButtonGroup { get; set; }

        // --- Methods (stub) ---

        public void AutoSizeColumn(string columnName) { /* TODO */ }
        public void AutoSizeGrid() { /* TODO */ }
        public void AutoSizeSTT() { /* TODO */ }
        public void ClearError() { /* TODO */ }
        public int CountVisCol() => 0;
        public void EndEdit() { /* TODO */ }
        public void ExportToExcel() { /* TODO */ }
        public void FillLastVisCol() { /* TODO */ }
        public void FillTable() { /* TODO */ }
        public void Filter() { /* TODO */ }
        public string GetLastColVis() => string.Empty;
        public void Group() { /* TODO */ }
        public void InitLayout() { /* TODO */ }
        public void ManualAutoResize() { /* TODO */ }
        public void Optimize() { /* TODO */ }
        public void OptimizeForReadOnlyGrid() { /* TODO */ }
        public string PrintData() => string.Empty;
        public void RefreshData() { /* TODO */ }
        public void RemoveError() { /* TODO */ }
        public void SetColorColumnHeaderCell() { /* TODO */ }
        public void SetCurrent(int rowIndex) { /* TODO */ }
        public void SetError(string columnName, string message) { /* TODO */ }
        public void SetLastRowIsCurrentRow() { /* TODO */ }
        public int TotalColWidth() => 0;

        // --- Events ---

        public event EventHandler OnToolStripMenuClicking;
        public event EventHandler DataSourceChanged;
        public event EventHandler<Exception> OnExceptionRaised;
        public event EventHandler OnQueryCellStyleInfo;
        public event EventHandler OnSizeChanged;
        public event EventHandler OnSourceListListChangedCompleted;
        public event EventHandler TableControlCurrentCellValidating;
        public event EventHandler OnTableControlCellClick;
        public event EventHandler OnTableControlCurrentCellErrorMessage;
        public event KeyEventHandler OnTableControlCurrentCellKeyDown;
        public event EventHandler TableControlQueryAllowDragColumn;
        public event EventHandler OnTableControlQueryAllowSortColumn;
        public event EventHandler OnTableControlResizingColumns;
        public event EventHandler OnTableControlResizingRows;
        public event EventHandler OnChangeRecordCellCopy;

        // --- Constructor ---
        public PMTGridGrouping()
        {
            this.DoubleBuffered = true;
        }

        private void PMTGridGrouping_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // PMTGridGrouping
            // 
            this.Name = "PMTGridGrouping";
            this.Load += new System.EventHandler(this.PMTGridGrouping_Load_1);
            this.ResumeLayout(false);

        }

        private void PMTGridGrouping_Load_1(object sender, EventArgs e)
        {

        }
    }
}
