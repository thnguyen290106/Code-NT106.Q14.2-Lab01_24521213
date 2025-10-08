namespace Code_NT106.Q14._2_Lab01_24521213
{
    partial class Bai3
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
            txtResult = new TextBox();
            label2 = new Label();
            btnExit = new Button();
            btnClear = new Button();
            btnRead = new Button();
            txtNumber = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtResult
            // 
            txtResult.BackColor = Color.FromArgb(224, 224, 224);
            txtResult.Location = new Point(7, 375);
            txtResult.Margin = new Padding(3, 4, 3, 4);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(525, 172);
            txtResult.TabIndex = 13;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 13.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(2, 318);
            label2.Name = "label2";
            label2.Size = new Size(87, 26);
            label2.TabIndex = 12;
            label2.Text = "Kết quả";
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 10.8F);
            btnExit.Location = new Point(559, 330);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(105, 61);
            btnExit.TabIndex = 11;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10.8F);
            btnClear.Location = new Point(559, 212);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 71);
            btnClear.TabIndex = 10;
            btnClear.Text = "Xóa";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRead
            // 
            btnRead.Font = new Font("Segoe UI", 10.8F);
            btnRead.Location = new Point(559, 112);
            btnRead.Margin = new Padding(3, 4, 3, 4);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(105, 70);
            btnRead.TabIndex = 9;
            btnRead.Text = "Đọc";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(422, 74);
            txtNumber.Margin = new Padding(3, 4, 3, 4);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(204, 27);
            txtNumber.TabIndex = 8;
            txtNumber.TextChanged += txtNumber_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 13.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(2, 74);
            label1.Name = "label1";
            label1.Size = new Size(370, 26);
            label1.TabIndex = 7;
            label1.Text = "Nhập vào số nguyên tối đa 12 chữ số";
            // 
            // Bai3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 562);
            Controls.Add(txtResult);
            Controls.Add(label2);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnRead);
            Controls.Add(txtNumber);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Bai3";
            Text = "Bài 3.1 - Đọc số nâng cao";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.Label label1;
    }
}