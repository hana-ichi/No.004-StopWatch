namespace StopWatchStudy

{
    partial class frmMain
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnStart = new System.Windows.Forms.Button();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.btn1000 = new System.Windows.Forms.Button();
            this.rtbDelta = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDeleta = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(413, 100);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // txtTime
            // 
            this.txtTime.Location = new System.Drawing.Point(296, 101);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(100, 22);
            this.txtTime.TabIndex = 1;
            this.txtTime.Text = "10";
            // 
            // btn1000
            // 
            this.btn1000.Location = new System.Drawing.Point(413, 154);
            this.btn1000.Name = "btn1000";
            this.btn1000.Size = new System.Drawing.Size(75, 23);
            this.btn1000.TabIndex = 2;
            this.btn1000.Text = "1000 times";
            this.btn1000.UseVisualStyleBackColor = true;
            this.btn1000.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // rtbDelta
            // 
            this.rtbDelta.Location = new System.Drawing.Point(296, 155);
            this.rtbDelta.Name = "rtbDelta";
            this.rtbDelta.Size = new System.Drawing.Size(100, 149);
            this.rtbDelta.TabIndex = 3;
            this.rtbDelta.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(224, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "Time(ms)";
            // 
            // lblDeleta
            // 
            this.lblDeleta.AutoSize = true;
            this.lblDeleta.Location = new System.Drawing.Point(222, 158);
            this.lblDeleta.Name = "lblDeleta";
            this.lblDeleta.Size = new System.Drawing.Size(68, 15);
            this.lblDeleta.TabIndex = 6;
            this.lblDeleta.Text = "Delta(ms)";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblDeleta);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rtbDelta);
            this.Controls.Add(this.btn1000);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.btnStart);
            this.Name = "frmMain";
            this.Text = "Stop watch study";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Button btn1000;
        private System.Windows.Forms.RichTextBox rtbDelta;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDeleta;
    }
}

