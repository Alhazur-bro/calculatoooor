namespace calculatoooor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.TextBox textBoxHistory;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonSubtract;
        private System.Windows.Forms.Button buttonMultiply;
        private System.Windows.Forms.Button buttonDivide;
        private System.Windows.Forms.Button buttonEquals;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button button0;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            textBoxHistory = new TextBox();
            textBoxResult = new TextBox();
            buttonAdd = new Button();
            buttonSubtract = new Button();
            buttonMultiply = new Button();
            buttonDivide = new Button();
            buttonEquals = new Button();
            buttonClear = new Button();
            button0 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            SuspendLayout();
            // 
            // textBoxHistory
            // 
            textBoxHistory.Location = new Point(20, 20);
            textBoxHistory.Name = "textBoxHistory";
            textBoxHistory.ReadOnly = true;
            textBoxHistory.Size = new Size(225, 27);
            textBoxHistory.TabIndex = 0;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(20, 42);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(225, 27);
            textBoxResult.TabIndex = 1;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(200, 90);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(45, 45);
            buttonAdd.TabIndex = 12;
            buttonAdd.Text = "+";
            buttonAdd.Click += OperationButton_Click;
            // 
            // buttonSubtract
            // 
            buttonSubtract.Location = new Point(200, 140);
            buttonSubtract.Name = "buttonSubtract";
            buttonSubtract.Size = new Size(45, 45);
            buttonSubtract.TabIndex = 13;
            buttonSubtract.Text = "-";
            buttonSubtract.Click += OperationButton_Click;
            // 
            // buttonMultiply
            // 
            buttonMultiply.Location = new Point(200, 190);
            buttonMultiply.Name = "buttonMultiply";
            buttonMultiply.Size = new Size(45, 45);
            buttonMultiply.TabIndex = 14;
            buttonMultiply.Text = "*";
            buttonMultiply.Click += OperationButton_Click;
            // 
            // buttonDivide
            // 
            buttonDivide.Location = new Point(200, 240);
            buttonDivide.Name = "buttonDivide";
            buttonDivide.Size = new Size(45, 45);
            buttonDivide.TabIndex = 15;
            buttonDivide.Text = "/";
            buttonDivide.Click += OperationButton_Click;
            // 
            // buttonEquals
            // 
            buttonEquals.Location = new Point(140, 240);
            buttonEquals.Name = "buttonEquals";
            buttonEquals.Size = new Size(45, 45);
            buttonEquals.TabIndex = 16;
            buttonEquals.Text = "=";
            buttonEquals.Click += buttonEquals_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(20, 240);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(45, 45);
            buttonClear.TabIndex = 17;
            buttonClear.Text = "C";
            buttonClear.Click += buttonClear_Click;
            // 
            // button0
            // 
            button0.Location = new Point(80, 240);
            button0.Name = "button0";
            button0.Size = new Size(45, 45);
            button0.TabIndex = 2;
            button0.Text = "0";
            button0.Click += NumberButton_Click;
            // 
            // button1
            // 
            button1.Location = new Point(20, 90);
            button1.Name = "button1";
            button1.Size = new Size(45, 45);
            button1.TabIndex = 3;
            button1.Text = "1";
            button1.Click += NumberButton_Click;
            // 
            // button2
            // 
            button2.Location = new Point(80, 90);
            button2.Name = "button2";
            button2.Size = new Size(45, 45);
            button2.TabIndex = 4;
            button2.Text = "2";
            button2.Click += NumberButton_Click;
            // 
            // button3
            // 
            button3.Location = new Point(140, 90);
            button3.Name = "button3";
            button3.Size = new Size(45, 45);
            button3.TabIndex = 5;
            button3.Text = "3";
            button3.Click += NumberButton_Click;
            // 
            // button4
            // 
            button4.Location = new Point(20, 140);
            button4.Name = "button4";
            button4.Size = new Size(45, 45);
            button4.TabIndex = 6;
            button4.Text = "4";
            button4.Click += NumberButton_Click;
            // 
            // button5
            // 
            button5.Location = new Point(80, 140);
            button5.Name = "button5";
            button5.Size = new Size(45, 45);
            button5.TabIndex = 7;
            button5.Text = "5";
            button5.Click += NumberButton_Click;
            // 
            // button6
            // 
            button6.Location = new Point(140, 140);
            button6.Name = "button6";
            button6.Size = new Size(45, 45);
            button6.TabIndex = 8;
            button6.Text = "6";
            button6.Click += NumberButton_Click;
            // 
            // button7
            // 
            button7.Location = new Point(20, 190);
            button7.Name = "button7";
            button7.Size = new Size(45, 45);
            button7.TabIndex = 9;
            button7.Text = "7";
            button7.Click += NumberButton_Click;
            // 
            // button8
            // 
            button8.Location = new Point(80, 190);
            button8.Name = "button8";
            button8.Size = new Size(45, 45);
            button8.TabIndex = 10;
            button8.Text = "8";
            button8.Click += NumberButton_Click;
            // 
            // button9
            // 
            button9.Location = new Point(140, 190);
            button9.Name = "button9";
            button9.Size = new Size(45, 45);
            button9.TabIndex = 11;
            button9.Text = "9";
            button9.Click += NumberButton_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(265, 300);
            Controls.Add(textBoxHistory);
            Controls.Add(textBoxResult);
            Controls.Add(button0);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSubtract);
            Controls.Add(buttonMultiply);
            Controls.Add(buttonDivide);
            Controls.Add(buttonEquals);
            Controls.Add(buttonClear);
            Name = "Form1";
            Text = "Калькулятор";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
