namespace Calculator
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			this.button1 = new System.Windows.Forms.Button();
			this.codeBox = new System.Windows.Forms.TextBox();
			this.txtCurrType = new System.Windows.Forms.Label();
			this.txtError = new System.Windows.Forms.Label();
			this.varTable = new System.Windows.Forms.DataGridView();
			this.varName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.varType = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.varValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.txtType = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.txtCharRes = new System.Windows.Forms.TextBox();
			this.txtBinRes = new System.Windows.Forms.TextBox();
			this.txtHexRes = new System.Windows.Forms.TextBox();
			this.txtCurrTypRes = new System.Windows.Forms.TextBox();
			this.checkShowVars = new System.Windows.Forms.CheckBox();
			this.checkOnTop = new System.Windows.Forms.CheckBox();
			this.checkUseComma = new System.Windows.Forms.CheckBox();
			((System.ComponentModel.ISupportInitialize)(this.varTable)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.button1.Location = new System.Drawing.Point(232, 168);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(67, 23);
			this.button1.TabIndex = 1;
			this.button1.Text = "Calculate";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// codeBox
			// 
			this.codeBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.codeBox.Location = new System.Drawing.Point(12, 22);
			this.codeBox.Name = "codeBox";
			this.codeBox.Size = new System.Drawing.Size(287, 20);
			this.codeBox.TabIndex = 0;
			this.codeBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.codeBox_KeyPress);
			// 
			// txtCurrType
			// 
			this.txtCurrType.AutoSize = true;
			this.txtCurrType.Location = new System.Drawing.Point(6, 17);
			this.txtCurrType.Name = "txtCurrType";
			this.txtCurrType.Size = new System.Drawing.Size(48, 13);
			this.txtCurrType.TabIndex = 3;
			this.txtCurrType.Text = "Decimal:";
			// 
			// txtError
			// 
			this.txtError.AutoSize = true;
			this.txtError.ForeColor = System.Drawing.Color.Red;
			this.txtError.Location = new System.Drawing.Point(15, 6);
			this.txtError.Name = "txtError";
			this.txtError.Size = new System.Drawing.Size(0, 13);
			this.txtError.TabIndex = 4;
			// 
			// varTable
			// 
			this.varTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.varTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.varTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.varTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.varName,
            this.varType,
            this.varValue});
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.varTable.DefaultCellStyle = dataGridViewCellStyle2;
			this.varTable.Location = new System.Drawing.Point(13, 199);
			this.varTable.Name = "varTable";
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.varTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.varTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.varTable.Size = new System.Drawing.Size(286, 127);
			this.varTable.TabIndex = 5;
			this.varTable.Visible = false;
			this.varTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.varTable_CellContentClick);
			this.varTable.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.varTable_CellValueChanged);
			// 
			// varName
			// 
			this.varName.HeaderText = "Name";
			this.varName.Name = "varName";
			this.varName.Width = 70;
			// 
			// varType
			// 
			this.varType.HeaderText = "Type";
			this.varType.Items.AddRange(new object[] {
            "char",
            "byte",
            "UInt16",
            "UInt32",
            "sbyte",
            "Int16",
            "Int32",
            "decimal",
            "double",
            "float"});
			this.varType.Name = "varType";
			this.varType.Width = 80;
			// 
			// varValue
			// 
			this.varValue.HeaderText = "Value";
			this.varValue.Name = "varValue";
			this.varValue.Width = 80;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(6, 53);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(39, 13);
			this.label2.TabIndex = 6;
			this.label2.Text = "Binary:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(6, 35);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(29, 13);
			this.label3.TabIndex = 8;
			this.label3.Text = "Hex:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(6, 71);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(32, 13);
			this.label4.TabIndex = 10;
			this.label4.Text = "Char:";
			// 
			// groupBox1
			// 
			this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.groupBox1.Controls.Add(this.txtType);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.txtCharRes);
			this.groupBox1.Controls.Add(this.txtBinRes);
			this.groupBox1.Controls.Add(this.txtHexRes);
			this.groupBox1.Controls.Add(this.txtCurrTypRes);
			this.groupBox1.Controls.Add(this.txtCurrType);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Location = new System.Drawing.Point(12, 48);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(287, 113);
			this.groupBox1.TabIndex = 12;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Result";
			// 
			// txtType
			// 
			this.txtType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtType.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.txtType.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtType.Location = new System.Drawing.Point(66, 89);
			this.txtType.Name = "txtType";
			this.txtType.Size = new System.Drawing.Size(215, 13);
			this.txtType.TabIndex = 16;
			this.txtType.Text = "??";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(6, 89);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(34, 13);
			this.label5.TabIndex = 15;
			this.label5.Text = "Type:";
			// 
			// txtCharRes
			// 
			this.txtCharRes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtCharRes.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.txtCharRes.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtCharRes.Location = new System.Drawing.Point(66, 71);
			this.txtCharRes.Name = "txtCharRes";
			this.txtCharRes.Size = new System.Drawing.Size(215, 13);
			this.txtCharRes.TabIndex = 14;
			this.txtCharRes.Text = "??";
			// 
			// txtBinRes
			// 
			this.txtBinRes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtBinRes.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.txtBinRes.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtBinRes.Location = new System.Drawing.Point(66, 53);
			this.txtBinRes.Name = "txtBinRes";
			this.txtBinRes.Size = new System.Drawing.Size(215, 13);
			this.txtBinRes.TabIndex = 13;
			this.txtBinRes.Text = "??";
			// 
			// txtHexRes
			// 
			this.txtHexRes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtHexRes.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.txtHexRes.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtHexRes.Location = new System.Drawing.Point(66, 35);
			this.txtHexRes.Name = "txtHexRes";
			this.txtHexRes.Size = new System.Drawing.Size(215, 13);
			this.txtHexRes.TabIndex = 12;
			this.txtHexRes.Text = "??";
			// 
			// txtCurrTypRes
			// 
			this.txtCurrTypRes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtCurrTypRes.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.txtCurrTypRes.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtCurrTypRes.Location = new System.Drawing.Point(66, 17);
			this.txtCurrTypRes.Name = "txtCurrTypRes";
			this.txtCurrTypRes.Size = new System.Drawing.Size(215, 13);
			this.txtCurrTypRes.TabIndex = 11;
			this.txtCurrTypRes.Text = "??";
			// 
			// checkShowVars
			// 
			this.checkShowVars.AutoSize = true;
			this.checkShowVars.Location = new System.Drawing.Point(13, 172);
			this.checkShowVars.Name = "checkShowVars";
			this.checkShowVars.Size = new System.Drawing.Size(76, 17);
			this.checkShowVars.TabIndex = 13;
			this.checkShowVars.Text = "Show vars";
			this.checkShowVars.UseVisualStyleBackColor = true;
			this.checkShowVars.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
			// 
			// checkOnTop
			// 
			this.checkOnTop.AutoSize = true;
			this.checkOnTop.Checked = global::Calculator.Properties.Settings.Default.AlwaysOnTop;
			this.checkOnTop.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::Calculator.Properties.Settings.Default, "AlwaysOnTop", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
			this.checkOnTop.Location = new System.Drawing.Point(174, 172);
			this.checkOnTop.Name = "checkOnTop";
			this.checkOnTop.Size = new System.Drawing.Size(58, 17);
			this.checkOnTop.TabIndex = 15;
			this.checkOnTop.Text = "On top";
			this.checkOnTop.UseVisualStyleBackColor = true;
			this.checkOnTop.CheckedChanged += new System.EventHandler(this.checkOnTop_CheckedChanged);
			// 
			// checkUseComma
			// 
			this.checkUseComma.AutoSize = true;
			this.checkUseComma.Checked = global::Calculator.Properties.Settings.Default.UseComma;
			this.checkUseComma.DataBindings.Add(new System.Windows.Forms.Binding("Checked", global::Calculator.Properties.Settings.Default, "UseComma", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
			this.checkUseComma.Location = new System.Drawing.Point(91, 172);
			this.checkUseComma.Name = "checkUseComma";
			this.checkUseComma.Size = new System.Drawing.Size(82, 17);
			this.checkUseComma.TabIndex = 14;
			this.checkUseComma.Text = "Use comma";
			this.checkUseComma.UseVisualStyleBackColor = true;
			this.checkUseComma.CheckedChanged += new System.EventHandler(this.checkUseComma_CheckedChanged);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(313, 338);
			this.Controls.Add(this.checkOnTop);
			this.Controls.Add(this.checkUseComma);
			this.Controls.Add(this.checkShowVars);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.varTable);
			this.Controls.Add(this.txtError);
			this.Controls.Add(this.codeBox);
			this.Controls.Add(this.button1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimumSize = new System.Drawing.Size(329, 235);
			this.Name = "Form1";
			this.Text = "C# Calculator - ";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			this.Load += new System.EventHandler(this.Form1_Load);
			((System.ComponentModel.ISupportInitialize)(this.varTable)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
		private System.Windows.Forms.TextBox codeBox;
		private System.Windows.Forms.Label txtCurrType;
		private System.Windows.Forms.Label txtError;
		private System.Windows.Forms.DataGridView varTable;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.CheckBox checkShowVars;
		private System.Windows.Forms.TextBox txtCharRes;
		private System.Windows.Forms.TextBox txtBinRes;
		private System.Windows.Forms.TextBox txtHexRes;
		private System.Windows.Forms.TextBox txtCurrTypRes;
		private System.Windows.Forms.TextBox txtType;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.CheckBox checkUseComma;
		private System.Windows.Forms.DataGridViewTextBoxColumn varName;
		private System.Windows.Forms.DataGridViewComboBoxColumn varType;
		private System.Windows.Forms.DataGridViewTextBoxColumn varValue;
		private System.Windows.Forms.CheckBox checkOnTop;
	}
}

