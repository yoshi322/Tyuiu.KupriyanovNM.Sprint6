namespace Tyuiu.KupriyanovNM.Sprint6.Task0.V18
{
    partial class FormMain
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
            textBoxVarX = new TextBox();
            groupBox1 = new GroupBox();
            SuspendLayout();
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(112, 149);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(100, 23);
            textBoxVarX.TabIndex = 0;
            textBoxVarX.Text = "Поле ввода X:";
            textBoxVarX.KeyPress += textBoxVarX_KeyPress;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(-6, -2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(291, 89);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(textBoxVarX);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxVarX;
        private GroupBox groupBox1;
    }
}
