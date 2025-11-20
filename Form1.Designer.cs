namespace _20251120_WinFormsDelegatesDemo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnShowMessage = new Button();
            btnExit = new Button();
            lblMouseCoordinate = new Label();
            btnAddDoubleMessage = new Button();
            SuspendLayout();
            // 
            // btnShowMessage
            // 
            btnShowMessage.Location = new Point(511, 390);
            btnShowMessage.Name = "btnShowMessage";
            btnShowMessage.Size = new Size(133, 29);
            btnShowMessage.TabIndex = 0;
            btnShowMessage.Text = "Show Message";
            btnShowMessage.UseVisualStyleBackColor = true;
            btnShowMessage.Click += btnShowMessage_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(650, 390);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblMouseCoordinate
            // 
            lblMouseCoordinate.AutoSize = true;
            lblMouseCoordinate.Location = new Point(26, 400);
            lblMouseCoordinate.Name = "lblMouseCoordinate";
            lblMouseCoordinate.Size = new Size(38, 20);
            lblMouseCoordinate.TabIndex = 2;
            lblMouseCoordinate.Text = "(-, -)";
            // 
            // btnAddDoubleMessage
            // 
            btnAddDoubleMessage.Location = new Point(650, 355);
            btnAddDoubleMessage.Name = "btnAddDoubleMessage";
            btnAddDoubleMessage.Size = new Size(138, 29);
            btnAddDoubleMessage.TabIndex = 3;
            btnAddDoubleMessage.Text = "Double Message";
            btnAddDoubleMessage.UseVisualStyleBackColor = true;
            btnAddDoubleMessage.Click += btnAddDoubleMessage_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAddDoubleMessage);
            Controls.Add(lblMouseCoordinate);
            Controls.Add(btnExit);
            Controls.Add(btnShowMessage);
            Name = "Form1";
            Text = "Form1";
            MouseMove += Form1_MouseMove;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnShowMessage;
        private Button btnExit;
        private Label lblMouseCoordinate;
        private Button btnAddDoubleMessage;
    }
}
