namespace Playfair_SHARP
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
            inputButton = new Button();
            inputLabel = new Label();
            openFileDialog1 = new OpenFileDialog();
            keyButton = new Button();
            keyLabel = new Label();
            openFileDialog2 = new OpenFileDialog();
            outputButton = new Button();
            outputLabel = new Label();
            saveFileDialog1 = new SaveFileDialog();
            decryptButton = new Button();
            encryptButton = new Button();
            SuspendLayout();
            // 
            // inputButton
            // 
            inputButton.BackColor = Color.FromArgb(192, 255, 192);
            inputButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inputButton.Location = new Point(70, 34);
            inputButton.Name = "inputButton";
            inputButton.Size = new Size(174, 29);
            inputButton.TabIndex = 0;
            inputButton.Text = "SELECT INPUT FILE";
            inputButton.UseVisualStyleBackColor = false;
            inputButton.Click += inputButton_Click;
            // 
            // inputLabel
            // 
            inputLabel.BackColor = SystemColors.Info;
            inputLabel.Location = new Point(263, 38);
            inputLabel.Name = "inputLabel";
            inputLabel.Padding = new Padding(3);
            inputLabel.Size = new Size(869, 26);
            inputLabel.TabIndex = 1;
            inputLabel.Text = "INPUT FILE PATH WILL APPEAR HERE";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // keyButton
            // 
            keyButton.BackColor = Color.Cyan;
            keyButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            keyButton.Location = new Point(70, 84);
            keyButton.Name = "keyButton";
            keyButton.Size = new Size(174, 29);
            keyButton.TabIndex = 2;
            keyButton.Text = "SELECT KEY FILE";
            keyButton.UseVisualStyleBackColor = false;
            keyButton.Click += keyButton_Click;
            // 
            // keyLabel
            // 
            keyLabel.BackColor = SystemColors.Info;
            keyLabel.Location = new Point(263, 84);
            keyLabel.Name = "keyLabel";
            keyLabel.Padding = new Padding(3);
            keyLabel.Size = new Size(869, 26);
            keyLabel.TabIndex = 3;
            keyLabel.Text = "KEY FILE PATH WILL APPEAR HERE";
            // 
            // openFileDialog2
            // 
            openFileDialog2.FileName = "openFileDialog2";
            openFileDialog2.FileOk += openFileDialog2_FileOk;
            // 
            // outputButton
            // 
            outputButton.BackColor = Color.FromArgb(192, 192, 255);
            outputButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputButton.Location = new Point(70, 139);
            outputButton.Name = "outputButton";
            outputButton.Size = new Size(174, 29);
            outputButton.TabIndex = 4;
            outputButton.Text = "SELECT OUTPUT FILE";
            outputButton.UseVisualStyleBackColor = false;
            outputButton.Click += outputButton_Click;
            // 
            // outputLabel
            // 
            outputLabel.BackColor = SystemColors.Info;
            outputLabel.Location = new Point(263, 139);
            outputLabel.Name = "outputLabel";
            outputLabel.Padding = new Padding(3);
            outputLabel.Size = new Size(869, 26);
            outputLabel.TabIndex = 5;
            outputLabel.Text = "OUTPUT FILE PATH WILL APPEAR HERE";
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.FileOk += saveFileDialog1_FileOk;
            // 
            // decryptButton
            // 
            decryptButton.BackColor = Color.Yellow;
            decryptButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            decryptButton.Location = new Point(263, 230);
            decryptButton.Name = "decryptButton";
            decryptButton.Size = new Size(174, 52);
            decryptButton.TabIndex = 6;
            decryptButton.Text = "DECRYPT";
            decryptButton.UseVisualStyleBackColor = false;
            decryptButton.Click += decryptButton_Click;
            // 
            // encryptButton
            // 
            encryptButton.BackColor = Color.Lime;
            encryptButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            encryptButton.Location = new Point(70, 230);
            encryptButton.Name = "encryptButton";
            encryptButton.Size = new Size(174, 52);
            encryptButton.TabIndex = 7;
            encryptButton.Text = "ENCRYPT";
            encryptButton.UseVisualStyleBackColor = false;
            encryptButton.Click += encryptButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HotTrack;
            ClientSize = new Size(1144, 488);
            Controls.Add(encryptButton);
            Controls.Add(decryptButton);
            Controls.Add(outputLabel);
            Controls.Add(outputButton);
            Controls.Add(keyLabel);
            Controls.Add(keyButton);
            Controls.Add(inputLabel);
            Controls.Add(inputButton);
            Name = "Form1";
            Text = "Playfair_SHARP";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button inputButton;
        private Label inputLabel;
        private OpenFileDialog openFileDialog1;
        private Button keyButton;
        private Label keyLabel;
        private OpenFileDialog openFileDialog2;
        private Button outputButton;
        private Label outputLabel;
        private SaveFileDialog saveFileDialog1;
        private Button decryptButton;
        private Button encryptButton;
    }
}
