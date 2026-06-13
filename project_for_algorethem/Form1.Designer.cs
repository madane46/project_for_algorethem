using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace SortingComparer
{
    partial class Form1
    {
        private IContainer components = null;

        private Label lblCountText;
        private NumericUpDown nudCount;
        private Button btnGenerate;
        private Label lblStatus;
        private Button btnStart;
        private GroupBox groupBoxAlgorithms;
        private Label lblBubbleName;
        private Label lblBubbleTime;
        private Label lblSelectionName;
        private Label lblSelectionTime;
        private Label lblInsertionName;
        private Label lblInsertionTime;
        private Label lblMergeName;
        private Label lblMergeTime;
        private Label lblQuickName;
        private Label lblQuickTime;
        private GroupBox groupBoxResults;
        private Label lblBestAlgText;
        private Label lblBestAlgName;
        private Label lblBestTimeText;
        private Label lblBestTimeValue;

        /// <summary>
        /// تنظيف الموارد.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblCountText = new System.Windows.Forms.Label();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.groupBoxAlgorithms = new System.Windows.Forms.GroupBox();
            this.lblBubbleTime = new System.Windows.Forms.Label();
            this.lblBubbleName = new System.Windows.Forms.Label();
            this.lblSelectionTime = new System.Windows.Forms.Label();
            this.lblSelectionName = new System.Windows.Forms.Label();
            this.lblInsertionTime = new System.Windows.Forms.Label();
            this.lblInsertionName = new System.Windows.Forms.Label();
            this.lblMergeTime = new System.Windows.Forms.Label();
            this.lblMergeName = new System.Windows.Forms.Label();
            this.lblQuickTime = new System.Windows.Forms.Label();
            this.lblQuickName = new System.Windows.Forms.Label();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.lblBestTimeValue = new System.Windows.Forms.Label();
            this.lblBestTimeText = new System.Windows.Forms.Label();
            this.lblBestAlgName = new System.Windows.Forms.Label();
            this.lblBestAlgText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.groupBoxAlgorithms.SuspendLayout();
            this.groupBoxResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCountText
            // 
            this.lblCountText.AutoSize = true;
            this.lblCountText.Location = new System.Drawing.Point(20, 20);
            this.lblCountText.Name = "lblCountText";
            this.lblCountText.Size = new System.Drawing.Size(67, 16);
            this.lblCountText.TabIndex = 0;
            this.lblCountText.Text = "عدد العناصر:";
            // 
            // nudCount
            // 
            this.nudCount.Location = new System.Drawing.Point(120, 18);
            this.nudCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(100, 22);
            this.nudCount.TabIndex = 1;
            this.nudCount.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(240, 15);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(120, 27);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "توليد المصفوفة";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 55);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(34, 16);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "جاهز";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(240, 50);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 27);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "ابدأ الفرز";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // groupBoxAlgorithms
            // 
            this.groupBoxAlgorithms.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBoxAlgorithms.Controls.Add(this.lblBubbleTime);
            this.groupBoxAlgorithms.Controls.Add(this.lblBubbleName);
            this.groupBoxAlgorithms.Controls.Add(this.lblSelectionTime);
            this.groupBoxAlgorithms.Controls.Add(this.lblSelectionName);
            this.groupBoxAlgorithms.Controls.Add(this.lblInsertionTime);
            this.groupBoxAlgorithms.Controls.Add(this.lblInsertionName);
            this.groupBoxAlgorithms.Controls.Add(this.lblMergeTime);
            this.groupBoxAlgorithms.Controls.Add(this.lblMergeName);
            this.groupBoxAlgorithms.Controls.Add(this.lblQuickTime);
            this.groupBoxAlgorithms.Controls.Add(this.lblQuickName);
            this.groupBoxAlgorithms.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.groupBoxAlgorithms.Location = new System.Drawing.Point(20, 90);
            this.groupBoxAlgorithms.Name = "groupBoxAlgorithms";
            this.groupBoxAlgorithms.Size = new System.Drawing.Size(340, 200);
            this.groupBoxAlgorithms.TabIndex = 5;
            this.groupBoxAlgorithms.TabStop = false;
            this.groupBoxAlgorithms.Text = "نتائج الخوارزميات";
            // 
            // lblBubbleTime
            // 
            this.lblBubbleTime.AutoSize = true;
            this.lblBubbleTime.Location = new System.Drawing.Point(150, 30);
            this.lblBubbleTime.Name = "lblBubbleTime";
            this.lblBubbleTime.Size = new System.Drawing.Size(62, 16);
            this.lblBubbleTime.TabIndex = 1;
            this.lblBubbleTime.Text = "لم يتم التنفيذ";
            // 
            // lblBubbleName
            // 
            this.lblBubbleName.AutoSize = true;
            this.lblBubbleName.Location = new System.Drawing.Point(20, 30);
            this.lblBubbleName.Name = "lblBubbleName";
            this.lblBubbleName.Size = new System.Drawing.Size(73, 16);
            this.lblBubbleName.TabIndex = 0;
            this.lblBubbleName.Text = "ترتيب الفقاعة:";
            // 
            // lblSelectionTime
            // 
            this.lblSelectionTime.AutoSize = true;
            this.lblSelectionTime.Location = new System.Drawing.Point(150, 60);
            this.lblSelectionTime.Name = "lblSelectionTime";
            this.lblSelectionTime.Size = new System.Drawing.Size(62, 16);
            this.lblSelectionTime.TabIndex = 3;
            this.lblSelectionTime.Text = "لم يتم التنفيذ";
            // 
            // lblSelectionName
            // 
            this.lblSelectionName.AutoSize = true;
            this.lblSelectionName.Location = new System.Drawing.Point(20, 60);
            this.lblSelectionName.Name = "lblSelectionName";
            this.lblSelectionName.Size = new System.Drawing.Size(77, 16);
            this.lblSelectionName.TabIndex = 2;
            this.lblSelectionName.Text = "ترتيب الاختيار:";
            // 
            // lblInsertionTime
            // 
            this.lblInsertionTime.AutoSize = true;
            this.lblInsertionTime.Location = new System.Drawing.Point(150, 90);
            this.lblInsertionTime.Name = "lblInsertionTime";
            this.lblInsertionTime.Size = new System.Drawing.Size(62, 16);
            this.lblInsertionTime.TabIndex = 5;
            this.lblInsertionTime.Text = "لم يتم التنفيذ";
            // 
            // lblInsertionName
            // 
            this.lblInsertionName.AutoSize = true;
            this.lblInsertionName.Location = new System.Drawing.Point(20, 90);
            this.lblInsertionName.Name = "lblInsertionName";
            this.lblInsertionName.Size = new System.Drawing.Size(73, 16);
            this.lblInsertionName.TabIndex = 4;
            this.lblInsertionName.Text = "ترتيب الإدراج:";
            // 
            // lblMergeTime
            // 
            this.lblMergeTime.AutoSize = true;
            this.lblMergeTime.Location = new System.Drawing.Point(150, 120);
            this.lblMergeTime.Name = "lblMergeTime";
            this.lblMergeTime.Size = new System.Drawing.Size(62, 16);
            this.lblMergeTime.TabIndex = 7;
            this.lblMergeTime.Text = "لم يتم التنفيذ";
            // 
            // lblMergeName
            // 
            this.lblMergeName.AutoSize = true;
            this.lblMergeName.Location = new System.Drawing.Point(20, 120);
            this.lblMergeName.Name = "lblMergeName";
            this.lblMergeName.Size = new System.Drawing.Size(66, 16);
            this.lblMergeName.TabIndex = 6;
            this.lblMergeName.Text = "ترتيب الدمج:";
            // 
            // lblQuickTime
            // 
            this.lblQuickTime.AutoSize = true;
            this.lblQuickTime.Location = new System.Drawing.Point(150, 150);
            this.lblQuickTime.Name = "lblQuickTime";
            this.lblQuickTime.Size = new System.Drawing.Size(62, 16);
            this.lblQuickTime.TabIndex = 9;
            this.lblQuickTime.Text = "لم يتم التنفيذ";
            // 
            // lblQuickName
            // 
            this.lblQuickName.AutoSize = true;
            this.lblQuickName.Location = new System.Drawing.Point(20, 150);
            this.lblQuickName.Name = "lblQuickName";
            this.lblQuickName.Size = new System.Drawing.Size(79, 16);
            this.lblQuickName.TabIndex = 8;
            this.lblQuickName.Text = "الترتيب السريع:";
            // 
            // groupBoxResults
            // 
            this.groupBoxResults.Controls.Add(this.lblBestTimeValue);
            this.groupBoxResults.Controls.Add(this.lblBestTimeText);
            this.groupBoxResults.Controls.Add(this.lblBestAlgName);
            this.groupBoxResults.Controls.Add(this.lblBestAlgText);
            this.groupBoxResults.Location = new System.Drawing.Point(20, 300);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(340, 100);
            this.groupBoxResults.TabIndex = 6;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "الملخص";
            // 
            // lblBestTimeValue
            // 
            this.lblBestTimeValue.AutoSize = true;
            this.lblBestTimeValue.Location = new System.Drawing.Point(150, 60);
            this.lblBestTimeValue.Name = "lblBestTimeValue";
            this.lblBestTimeValue.Size = new System.Drawing.Size(11, 16);
            this.lblBestTimeValue.TabIndex = 3;
            this.lblBestTimeValue.Text = "-";
            // 
            // lblBestTimeText
            // 
            this.lblBestTimeText.AutoSize = true;
            this.lblBestTimeText.Location = new System.Drawing.Point(20, 60);
            this.lblBestTimeText.Name = "lblBestTimeText";
            this.lblBestTimeText.Size = new System.Drawing.Size(75, 16);
            this.lblBestTimeText.TabIndex = 2;
            this.lblBestTimeText.Text = "أقل زمن تنفيذ:";
            // 
            // lblBestAlgName
            // 
            this.lblBestAlgName.AutoSize = true;
            this.lblBestAlgName.Location = new System.Drawing.Point(150, 30);
            this.lblBestAlgName.Name = "lblBestAlgName";
            this.lblBestAlgName.Size = new System.Drawing.Size(11, 16);
            this.lblBestAlgName.TabIndex = 1;
            this.lblBestAlgName.Text = "-";
            // 
            // lblBestAlgText
            // 
            this.lblBestAlgText.AutoSize = true;
            this.lblBestAlgText.Location = new System.Drawing.Point(20, 30);
            this.lblBestAlgText.Name = "lblBestAlgText";
            this.lblBestAlgText.Size = new System.Drawing.Size(85, 16);
            this.lblBestAlgText.TabIndex = 0;
            this.lblBestAlgText.Text = "أفضل خوارزمية:";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1182, 753);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.groupBoxAlgorithms);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.nudCount);
            this.Controls.Add(this.lblCountText);
            this.Name = "Form1";
            this.Text = "مقارنة خوارزميات الفرز";
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.groupBoxAlgorithms.ResumeLayout(false);
            this.groupBoxAlgorithms.PerformLayout();
            this.groupBoxResults.ResumeLayout(false);
            this.groupBoxResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
