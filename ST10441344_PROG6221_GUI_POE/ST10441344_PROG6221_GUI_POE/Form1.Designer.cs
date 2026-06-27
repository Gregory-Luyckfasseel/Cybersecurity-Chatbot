namespace ST10441344_PROG6221_GUI_POE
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
            txtInput = new TextBox();
            txtChat = new RichTextBox();
            btnSend = new Button();
            btnTaskList = new Button();
            txtTaskList = new RichTextBox();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(12, 293);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(494, 23);
            txtInput.TabIndex = 0;
            // 
            // txtChat
            // 
            txtChat.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtChat.Location = new Point(12, 12);
            txtChat.Name = "txtChat";
            txtChat.Size = new Size(593, 275);
            txtChat.TabIndex = 1;
            txtChat.Text = "";
            txtChat.WordWrap = false;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(512, 293);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(93, 23);
            btnSend.TabIndex = 2;
            btnSend.Text = "Send Message";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnTaskList
            // 
            btnTaskList.Location = new Point(650, 296);
            btnTaskList.Name = "btnTaskList";
            btnTaskList.Size = new Size(132, 23);
            btnTaskList.TabIndex = 3;
            btnTaskList.Text = "Display task list";
            btnTaskList.UseVisualStyleBackColor = true;
            btnTaskList.Click += button1_Click;
            // 
            // txtTaskList
            // 
            txtTaskList.Location = new Point(650, 11);
            txtTaskList.Name = "txtTaskList";
            txtTaskList.Size = new Size(132, 275);
            txtTaskList.TabIndex = 4;
            txtTaskList.Text = "";
            txtTaskList.TextChanged += txtTaskList_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(794, 331);
            Controls.Add(txtTaskList);
            Controls.Add(btnTaskList);
            Controls.Add(btnSend);
            Controls.Add(txtChat);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Cybersecurity awareness chatbot";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private RichTextBox txtChat;
        private Button btnSend;
        private Button btnTaskList;
        private RichTextBox txtTaskList;
    }
}
