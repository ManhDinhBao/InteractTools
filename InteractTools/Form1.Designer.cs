namespace InteractTools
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.lblThreadStt = new System.Windows.Forms.Label();
            this.lblRunPrvStt = new System.Windows.Forms.Label();
            this.btnReadInput = new System.Windows.Forms.Button();
            this.lblRunNextStt = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnEnd = new System.Windows.Forms.Button();
            this.gridMain = new System.Windows.Forms.DataGridView();
            this.IsSelected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.BrowserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfileId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Keywords = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numPageMax = new System.Windows.Forms.NumericUpDown();
            this.numPageMin = new System.Windows.Forms.NumericUpDown();
            this.numLike = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.numKeyword = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.numThread = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cboRunType = new System.Windows.Forms.ComboBox();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.numProduct = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.tabMain.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPageMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLike)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeyword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThread)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabPage1);
            this.tabMain.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabMain.Location = new System.Drawing.Point(15, 14);
            this.tabMain.Margin = new System.Windows.Forms.Padding(4);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1491, 1052);
            this.tabMain.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.lblThreadStt);
            this.tabPage1.Controls.Add(this.lblRunPrvStt);
            this.tabPage1.Controls.Add(this.btnReadInput);
            this.tabPage1.Controls.Add(this.lblRunNextStt);
            this.tabPage1.Controls.Add(this.btnStart);
            this.tabPage1.Controls.Add(this.btnEnd);
            this.tabPage1.Controls.Add(this.gridMain);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 33);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(1483, 1015);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Main";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label7.Location = new System.Drawing.Point(952, 115);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(182, 24);
            this.label7.TabIndex = 20;
            this.label7.Text = "Số luồng khả dụng:";
            // 
            // lblThreadStt
            // 
            this.lblThreadStt.AutoSize = true;
            this.lblThreadStt.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThreadStt.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblThreadStt.Location = new System.Drawing.Point(1132, 115);
            this.lblThreadStt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThreadStt.Name = "lblThreadStt";
            this.lblThreadStt.Size = new System.Drawing.Size(62, 24);
            this.lblThreadStt.TabIndex = 19;
            this.lblThreadStt.Text = "04/10";
            // 
            // lblRunPrvStt
            // 
            this.lblRunPrvStt.AutoSize = true;
            this.lblRunPrvStt.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRunPrvStt.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRunPrvStt.Location = new System.Drawing.Point(952, 153);
            this.lblRunPrvStt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRunPrvStt.Name = "lblRunPrvStt";
            this.lblRunPrvStt.Size = new System.Drawing.Size(357, 24);
            this.lblRunPrvStt.TabIndex = 19;
            this.lblRunPrvStt.Text = "Lần chạy gần nhất: 11:02 - 12.10.2025";
            // 
            // btnReadInput
            // 
            this.btnReadInput.Location = new System.Drawing.Point(952, 238);
            this.btnReadInput.Name = "btnReadInput";
            this.btnReadInput.Size = new System.Drawing.Size(161, 45);
            this.btnReadInput.TabIndex = 18;
            this.btnReadInput.Text = "Nhập Input";
            this.btnReadInput.UseVisualStyleBackColor = true;
            this.btnReadInput.Click += new System.EventHandler(this.btnReadInput_Click);
            // 
            // lblRunNextStt
            // 
            this.lblRunNextStt.AutoSize = true;
            this.lblRunNextStt.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRunNextStt.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRunNextStt.Location = new System.Drawing.Point(952, 191);
            this.lblRunNextStt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRunNextStt.Name = "lblRunNextStt";
            this.lblRunNextStt.Size = new System.Drawing.Size(358, 24);
            this.lblRunNextStt.TabIndex = 16;
            this.lblRunNextStt.Text = "Lần chạy tiếp theo: 11:02 - 12.10.2025";
            // 
            // btnStart
            // 
            this.btnStart.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnStart.Location = new System.Drawing.Point(1127, 238);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(161, 45);
            this.btnStart.TabIndex = 17;
            this.btnStart.Text = "Bắt đầu";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnEnd
            // 
            this.btnEnd.ForeColor = System.Drawing.Color.Firebrick;
            this.btnEnd.Location = new System.Drawing.Point(1302, 238);
            this.btnEnd.Name = "btnEnd";
            this.btnEnd.Size = new System.Drawing.Size(161, 45);
            this.btnEnd.TabIndex = 16;
            this.btnEnd.Text = "Kết thúc";
            this.btnEnd.UseVisualStyleBackColor = true;
            this.btnEnd.Click += new System.EventHandler(this.btnEnd_Click);
            // 
            // gridMain
            // 
            this.gridMain.AllowUserToAddRows = false;
            this.gridMain.AllowUserToDeleteRows = false;
            this.gridMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IsSelected,
            this.BrowserId,
            this.ProfileId,
            this.Keywords});
            this.gridMain.Location = new System.Drawing.Point(23, 290);
            this.gridMain.MultiSelect = false;
            this.gridMain.Name = "gridMain";
            this.gridMain.RowHeadersVisible = false;
            this.gridMain.RowHeadersWidth = 63;
            this.gridMain.RowTemplate.Height = 28;
            this.gridMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridMain.Size = new System.Drawing.Size(1440, 705);
            this.gridMain.TabIndex = 15;
            // 
            // IsSelected
            // 
            this.IsSelected.DataPropertyName = "IsSelected";
            this.IsSelected.HeaderText = "Chọn";
            this.IsSelected.MinimumWidth = 70;
            this.IsSelected.Name = "IsSelected";
            this.IsSelected.Width = 70;
            // 
            // BrowserId
            // 
            this.BrowserId.DataPropertyName = "BrowserId";
            this.BrowserId.HeaderText = "ID AdsPower";
            this.BrowserId.MinimumWidth = 150;
            this.BrowserId.Name = "BrowserId";
            this.BrowserId.Width = 250;
            // 
            // ProfileId
            // 
            this.ProfileId.DataPropertyName = "ProfileId";
            this.ProfileId.HeaderText = "No ID Profile";
            this.ProfileId.MinimumWidth = 150;
            this.ProfileId.Name = "ProfileId";
            this.ProfileId.Width = 250;
            // 
            // Keywords
            // 
            this.Keywords.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Keywords.DataPropertyName = "Keywords";
            this.Keywords.HeaderText = "Keywords";
            this.Keywords.MinimumWidth = 8;
            this.Keywords.Name = "Keywords";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.numPageMax);
            this.groupBox1.Controls.Add(this.numPageMin);
            this.groupBox1.Controls.Add(this.numLike);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.numKeyword);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.numThread);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cboRunType);
            this.groupBox1.Controls.Add(this.dtpStartTime);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.numProduct);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(23, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(890, 262);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cài đặt";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 45);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Số trang tìm kiếm:";
            // 
            // numPageMax
            // 
            this.numPageMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPageMax.Location = new System.Drawing.Point(359, 42);
            this.numPageMax.Margin = new System.Windows.Forms.Padding(4);
            this.numPageMax.Name = "numPageMax";
            this.numPageMax.Size = new System.Drawing.Size(76, 30);
            this.numPageMax.TabIndex = 22;
            this.numPageMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numPageMax.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numPageMin
            // 
            this.numPageMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPageMin.Location = new System.Drawing.Point(267, 42);
            this.numPageMin.Margin = new System.Windows.Forms.Padding(4);
            this.numPageMin.Name = "numPageMin";
            this.numPageMin.Size = new System.Drawing.Size(84, 30);
            this.numPageMin.TabIndex = 9;
            this.numPageMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numPageMin.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numLike
            // 
            this.numLike.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numLike.Location = new System.Drawing.Point(267, 200);
            this.numLike.Margin = new System.Windows.Forms.Padding(4);
            this.numLike.Name = "numLike";
            this.numLike.Size = new System.Drawing.Size(84, 30);
            this.numLike.TabIndex = 21;
            this.numLike.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numLike.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(44, 203);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 24);
            this.label8.TabIndex = 20;
            this.label8.Text = "Số lượt like:";
            // 
            // numKeyword
            // 
            this.numKeyword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numKeyword.Location = new System.Drawing.Point(267, 96);
            this.numKeyword.Margin = new System.Windows.Forms.Padding(4);
            this.numKeyword.Name = "numKeyword";
            this.numKeyword.Size = new System.Drawing.Size(84, 30);
            this.numKeyword.TabIndex = 19;
            this.numKeyword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numKeyword.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 99);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 24);
            this.label5.TabIndex = 18;
            this.label5.Text = "Số từ khóa sử dụng:";
            // 
            // numThread
            // 
            this.numThread.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numThread.Location = new System.Drawing.Point(764, 144);
            this.numThread.Margin = new System.Windows.Forms.Padding(4);
            this.numThread.Name = "numThread";
            this.numThread.Size = new System.Drawing.Size(84, 30);
            this.numThread.TabIndex = 17;
            this.numThread.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numThread.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numThread.ValueChanged += new System.EventHandler(this.numThread_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(568, 146);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 24);
            this.label6.TabIndex = 16;
            this.label6.Text = "Số luồng:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(568, 94);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 24);
            this.label4.TabIndex = 15;
            this.label4.Text = "Loại chạy:";
            // 
            // cboRunType
            // 
            this.cboRunType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRunType.FormattingEnabled = true;
            this.cboRunType.Items.AddRange(new object[] {
            "Lựa chọn",
            "Tất cả"});
            this.cboRunType.Location = new System.Drawing.Point(764, 91);
            this.cboRunType.Name = "cboRunType";
            this.cboRunType.Size = new System.Drawing.Size(84, 32);
            this.cboRunType.TabIndex = 14;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.CalendarFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartTime.CustomFormat = "HH:mm";
            this.dtpStartTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartTime.Location = new System.Drawing.Point(764, 42);
            this.dtpStartTime.Margin = new System.Windows.Forms.Padding(4);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.ShowUpDown = true;
            this.dtpStartTime.Size = new System.Drawing.Size(84, 30);
            this.dtpStartTime.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(568, 43);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 24);
            this.label3.TabIndex = 12;
            this.label3.Text = "Thời gian bắt đầu:";
            // 
            // numProduct
            // 
            this.numProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numProduct.Location = new System.Drawing.Point(267, 148);
            this.numProduct.Margin = new System.Windows.Forms.Padding(4);
            this.numProduct.Name = "numProduct";
            this.numProduct.Size = new System.Drawing.Size(84, 30);
            this.numProduct.TabIndex = 11;
            this.numProduct.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numProduct.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 151);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 24);
            this.label2.TabIndex = 10;
            this.label2.Text = "Số SP tương tác:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1517, 1078);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Social Interact by TGT";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabMain.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPageMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPageMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLike)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeyword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThread)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numProduct;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numPageMin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridMain;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboRunType;
        private System.Windows.Forms.Label lblRunNextStt;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnEnd;
        private System.Windows.Forms.NumericUpDown numThread;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblThreadStt;
        private System.Windows.Forms.Button btnReadInput;
        private System.Windows.Forms.DataGridViewCheckBoxColumn IsSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn BrowserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProfileId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Keywords;
        private System.Windows.Forms.Label lblRunPrvStt;
        private System.Windows.Forms.NumericUpDown numKeyword;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numLike;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numPageMax;
    }
}

