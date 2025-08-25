namespace demo_wf
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbGender = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.pmtToolStrip1 = new PMT.EMS.Controls.PMTToolStrip();
            this.pmtTsbEdit = new PMT.EMS.Controls.PMTToolStripButton();
            this.pmtTsbDelete = new PMT.EMS.Controls.PMTToolStripButton();
            this.pmtTsbSave = new PMT.EMS.Controls.PMTToolStripButton();
            this.pmtTsbRefresh = new PMT.EMS.Controls.PMTToolStripButton();
            this.pmtTsbUndo = new PMT.EMS.Controls.PMTToolStripButton();
            this.pmtTsbExcel = new PMT.EMS.Controls.PMTToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pmtToolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(363, 129);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(653, 353);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dataGridView1_UserAddedRow);
            this.dataGridView1.UserDeletedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dataGridView1_UserDeletedRow);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Mã sinh viên:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Họ tên:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 217);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Giới tính:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ngày sinh:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbbGender
            // 
            this.cbbGender.FormattingEnabled = true;
            this.cbbGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cbbGender.Location = new System.Drawing.Point(137, 216);
            this.cbbGender.Name = "cbbGender";
            this.cbbGender.Size = new System.Drawing.Size(200, 24);
            this.cbbGender.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(137, 172);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 22);
            this.txtName.TabIndex = 5;
            // 
            // txtStudentId
            // 
            this.txtStudentId.Location = new System.Drawing.Point(137, 129);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.Size = new System.Drawing.Size(200, 22);
            this.txtStudentId.TabIndex = 5;
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.Location = new System.Drawing.Point(137, 259);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(200, 22);
            this.dtpBirthday.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 299);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 23);
            this.label5.TabIndex = 3;
            this.label5.Text = "UserName:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtUserName
            // 
            this.txtUserName.Enabled = false;
            this.txtUserName.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Location = new System.Drawing.Point(137, 299);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(200, 27);
            this.txtUserName.TabIndex = 5;
            // 
            // pmtToolStrip1
            // 
            this.pmtToolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.pmtToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pmtTsbEdit,
            this.pmtTsbDelete,
            this.pmtTsbSave,
            this.pmtTsbRefresh,
            this.pmtTsbUndo,
            this.pmtTsbExcel});
            this.pmtToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.pmtToolStrip1.Name = "pmtToolStrip1";
            this.pmtToolStrip1.Size = new System.Drawing.Size(1052, 27);
            this.pmtToolStrip1.TabIndex = 1;
            this.pmtToolStrip1.Text = "pmtToolStrip1";
            // 
            // pmtTsbEdit
            // 
            this.pmtTsbEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtTsbEdit.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbEdit.Image")));
            this.pmtTsbEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbEdit.Name = "pmtTsbEdit";
            this.pmtTsbEdit.Size = new System.Drawing.Size(38, 24);
            this.pmtTsbEdit.Text = "Sửa";
            this.pmtTsbEdit.Type = PMT.EMS.EnumType.ToolStripType.Edit;
            this.pmtTsbEdit.Click += new System.EventHandler(this.pmtTsbEdit_Click);
            // 
            // pmtTsbDelete
            // 
            this.pmtTsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtTsbDelete.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbDelete.Image")));
            this.pmtTsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbDelete.Name = "pmtTsbDelete";
            this.pmtTsbDelete.Size = new System.Drawing.Size(39, 24);
            this.pmtTsbDelete.Text = "Xóa";
            this.pmtTsbDelete.Type = PMT.EMS.EnumType.ToolStripType.Delete;
            this.pmtTsbDelete.Click += new System.EventHandler(this.pmtTsbDelete_Click);
            // 
            // pmtTsbSave
            // 
            this.pmtTsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtTsbSave.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbSave.Image")));
            this.pmtTsbSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbSave.Name = "pmtTsbSave";
            this.pmtTsbSave.Size = new System.Drawing.Size(37, 24);
            this.pmtTsbSave.Text = "Lưu";
            this.pmtTsbSave.Type = PMT.EMS.EnumType.ToolStripType.Save;
            this.pmtTsbSave.Click += new System.EventHandler(this.pmtTsbSave_Click);
            // 
            // pmtTsbRefresh
            // 
            this.pmtTsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtTsbRefresh.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbRefresh.Image")));
            this.pmtTsbRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbRefresh.Name = "pmtTsbRefresh";
            this.pmtTsbRefresh.Size = new System.Drawing.Size(53, 24);
            this.pmtTsbRefresh.Text = "Tải lại";
            this.pmtTsbRefresh.Type = PMT.EMS.EnumType.ToolStripType.Refresh;
            this.pmtTsbRefresh.Click += new System.EventHandler(this.pmtTsbRefresh_Click);
            // 
            // pmtTsbUndo
            // 
            this.pmtTsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtTsbUndo.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbUndo.Image")));
            this.pmtTsbUndo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbUndo.Name = "pmtTsbUndo";
            this.pmtTsbUndo.Size = new System.Drawing.Size(73, 24);
            this.pmtTsbUndo.Text = "Hoàn tác";
            this.pmtTsbUndo.Type = PMT.EMS.EnumType.ToolStripType.Undo;
            // 
            // pmtTsbExcel
            // 
            this.pmtTsbExcel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtTsbExcel.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbExcel.Image")));
            this.pmtTsbExcel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbExcel.Name = "pmtTsbExcel";
            this.pmtTsbExcel.Size = new System.Drawing.Size(49, 24);
            this.pmtTsbExcel.Text = "Nhập";
            this.pmtTsbExcel.Type = PMT.EMS.EnumType.ToolStripType.Import;
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(1052, 549);
            this.Controls.Add(this.dtpBirthday);
            this.Controls.Add(this.txtStudentId);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.cbbGender);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pmtToolStrip1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pmtToolStrip1.ResumeLayout(false);
            this.pmtToolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private PMT.EMS.Controls.PMTToolStrip pmtToolStrip1;
        private PMT.EMS.Controls.PMTToolStripButton pmtTsbEdit;
        private PMT.EMS.Controls.PMTToolStripButton pmtTsbDelete;
        private PMT.EMS.Controls.PMTToolStripButton pmtTsbSave;
        private PMT.EMS.Controls.PMTToolStripButton pmtTsbRefresh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbbGender;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUserName;
        private PMT.EMS.Controls.PMTToolStripButton pmtTsbUndo;
        private PMT.EMS.Controls.PMTToolStripButton pmtTsbExcel;
    }
}