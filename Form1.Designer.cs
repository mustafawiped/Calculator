namespace Calculator
{
    partial class calculatorForm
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
            calculateBtn = new Button();
            calculationInputTxt = new TextBox();
            SuspendLayout();
            // 
            // calculateBtn
            // 
            calculateBtn.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            calculateBtn.Location = new Point(54, 102);
            calculateBtn.Name = "calculateBtn";
            calculateBtn.Size = new Size(347, 55);
            calculateBtn.TabIndex = 0;
            calculateBtn.Text = "Calculate";
            calculateBtn.UseVisualStyleBackColor = true;
            calculateBtn.Click += calculateBtn_Click;
            // 
            // calculationInputTxt
            // 
            calculationInputTxt.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            calculationInputTxt.Location = new Point(54, 36);
            calculationInputTxt.Name = "calculationInputTxt";
            calculationInputTxt.Size = new Size(347, 43);
            calculationInputTxt.TabIndex = 1;
            // 
            // calculatorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 193);
            Controls.Add(calculationInputTxt);
            Controls.Add(calculateBtn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "calculatorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculateBtn;
        private TextBox calculationInputTxt;
    }
}
