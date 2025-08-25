namespace demo_wf
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tbName = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.lblBirthday = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cbbGender = new System.Windows.Forms.ComboBox();
            this.btnLoadData = new System.Windows.Forms.Button();
            this.pmtToolStrip1 = new PMT.EMS.Control.PMTToolStrip();
            this.pmtTsbAddNew = new PMT.EMS.Control.PMTToolStripButton();
            this.pmtTsbSave = new PMT.EMS.Control.PMTToolStripButton();
            this.pmtTsbDelete = new PMT.EMS.Control.PMTToolStripButton();
            this.pmtTsbRefresh = new PMT.EMS.Control.PMTToolStripButton();
            this.pmtTsbUndo = new PMT.EMS.Control.PMTToolStripButton();
            this.pmtToolStripButton1 = new PMT.EMS.Control.PMTToolStripButton();
            this.pmtToolStripButton2 = new PMT.EMS.Control.PMTToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pmtToolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(126, 93);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(200, 22);
            this.tbName.TabIndex = 0;
            this.tbName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblGender
            // 
            this.lblGender.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGender.Location = new System.Drawing.Point(12, 144);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(95, 31);
            this.lblGender.TabIndex = 1;
            this.lblGender.Text = "Giới tính:";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGender.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(12, 88);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(95, 31);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Họ tên:";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName.Click += new System.EventHandler(this.label1_Click);
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.Location = new System.Drawing.Point(126, 206);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(200, 22);
            this.dtpBirthday.TabIndex = 2;
            // 
            // lblBirthday
            // 
            this.lblBirthday.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBirthday.Location = new System.Drawing.Point(12, 203);
            this.lblBirthday.Name = "lblBirthday";
            this.lblBirthday.Size = new System.Drawing.Size(95, 31);
            this.lblBirthday.TabIndex = 1;
            this.lblBirthday.Text = "Ngày sinh:";
            this.lblBirthday.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBirthday.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(95, 275);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(111, 43);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = true;
            //this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(332, 88);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(698, 303);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // cbbGender
            // 
            this.cbbGender.FormattingEnabled = true;
            this.cbbGender.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.cbbGender.Location = new System.Drawing.Point(126, 144);
            this.cbbGender.Name = "cbbGender";
            this.cbbGender.Size = new System.Drawing.Size(200, 24);
            this.cbbGender.TabIndex = 5;
            // 
            // btnLoadData
            // 
            this.btnLoadData.Location = new System.Drawing.Point(645, 433);
            this.btnLoadData.Name = "btnLoadData";
            this.btnLoadData.Size = new System.Drawing.Size(120, 44);
            this.btnLoadData.TabIndex = 6;
            this.btnLoadData.Text = "Load Data";
            this.btnLoadData.UseVisualStyleBackColor = true;
            //this.btnLoadData.Click += new System.EventHandler(this.btnLoadData_Click);
            // 
            // pmtToolStrip1
            // 
            this.pmtToolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.pmtToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pmtTsbAddNew,
            this.pmtTsbSave,
            this.pmtTsbDelete,
            this.pmtTsbRefresh,
            this.pmtTsbUndo});
            this.pmtToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.pmtToolStrip1.Name = "pmtToolStrip1";
            this.pmtToolStrip1.Size = new System.Drawing.Size(1059, 31);
            this.pmtToolStrip1.TabIndex = 7;
            this.pmtToolStrip1.Text = "pmtToolStrip1";
            // 
            // pmtTsbAddNew
            // 
            this.pmtTsbAddNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pmtTsbAddNew.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbAddNew.Image")));
            this.pmtTsbAddNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbAddNew.Name = "pmtTsbAddNew";
            this.pmtTsbAddNew.Size = new System.Drawing.Size(29, 28);
            this.pmtTsbAddNew.Text = "Thêm mới";
            this.pmtTsbAddNew.Type = PMT.EMS.Control.Enum.ToolStripType.AddNew;
            this.pmtTsbAddNew.Click += new System.EventHandler(this.pmtTsbAddNew_Click);
            // 
            // pmtTsbSave
            // 
            this.pmtTsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pmtTsbSave.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbSave.Image")));
            this.pmtTsbSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbSave.Name = "pmtTsbSave";
            this.pmtTsbSave.Size = new System.Drawing.Size(29, 24);
            this.pmtTsbSave.Text = "Lưu";
            this.pmtTsbSave.Type = PMT.EMS.Control.Enum.ToolStripType.Save;
            this.pmtTsbSave.Click += new System.EventHandler(this.pmtTsbSave_Click);
            // 
            // pmtTsbDelete
            // 
            this.pmtTsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pmtTsbDelete.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbDelete.Image")));
            this.pmtTsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbDelete.Name = "pmtTsbDelete";
            this.pmtTsbDelete.Size = new System.Drawing.Size(29, 24);
            this.pmtTsbDelete.Text = "Xóa";
            this.pmtTsbDelete.Type = PMT.EMS.Control.Enum.ToolStripType.Delete;
            this.pmtTsbDelete.Click += new System.EventHandler(this.pmtTsbDelete_Click);
            // 
            // pmtTsbRefresh
            // 
            this.pmtTsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pmtTsbRefresh.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbRefresh.Image")));
            this.pmtTsbRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbRefresh.Name = "pmtTsbRefresh";
            this.pmtTsbRefresh.Size = new System.Drawing.Size(29, 24);
            this.pmtTsbRefresh.Text = "Tải lại";
            this.pmtTsbRefresh.Type = PMT.EMS.Control.Enum.ToolStripType.Refresh;
            // 
            // pmtTsbUndo
            // 
            this.pmtTsbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pmtTsbUndo.Image = ((System.Drawing.Image)(resources.GetObject("pmtTsbUndo.Image")));
            this.pmtTsbUndo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtTsbUndo.Name = "pmtTsbUndo";
            this.pmtTsbUndo.Size = new System.Drawing.Size(29, 24);
            this.pmtTsbUndo.Text = "Hoàn tác";
            this.pmtTsbUndo.Type = PMT.EMS.Control.Enum.ToolStripType.Undo;
            // 
            // pmtToolStripButton1
            // 
            this.pmtToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pmtToolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("pmtToolStripButton1.Image")));
            this.pmtToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pmtToolStripButton1.Name = "pmtToolStripButton1";
            this.pmtToolStripButton1.Size = new System.Drawing.Size(29, 24);
            this.pmtToolStripButton1.Text = "Hoàn tác";
            // 
            // pmtToolStripButton2
            // 
            this.pmtToolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.pmtToolStripButton2.Name = "pmtToolStripButton2";
            this.pmtToolStripButton2.Size = new System.Drawing.Size(23, 23);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1059, 494);
            this.Controls.Add(this.pmtToolStrip1);
            this.Controls.Add(this.btnLoadData);
            this.Controls.Add(this.cbbGender);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dtpBirthday);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblBirthday);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.tbName);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmStudent";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pmtToolStrip1.ResumeLayout(false);
            this.pmtToolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.Label lblBirthday;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cbbGender;
        private System.Windows.Forms.Button btnLoadData;
        private PMT.EMS.Control.PMTToolStripButton pmtToolStripButton1;
        private PMT.EMS.Control.PMTToolStripButton pmtToolStripButton2;
        private PMT.EMS.Control.PMTToolStrip pmtToolStrip1;
        private PMT.EMS.Control.PMTToolStripButton pmtTsbAddNew;
        private PMT.EMS.Control.PMTToolStripButton pmtTsbSave;
        private PMT.EMS.Control.PMTToolStripButton pmtTsbDelete;
        private PMT.EMS.Control.PMTToolStripButton pmtTsbRefresh;
        private PMT.EMS.Control.PMTToolStripButton pmtTsbUndo;
    }
}

