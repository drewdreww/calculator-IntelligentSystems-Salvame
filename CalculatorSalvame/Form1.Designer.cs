namespace CalculatorSalvame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            textBox1 = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            buttonDivide = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            buttonMult = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            buttonMinus = new Button();
            button0 = new Button();
            buttonClear = new Button();
            buttonEquals = new Button();
            buttonPlus = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Black;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Top;
            textBox1.Font = new Font("Segoe UI", 45F, FontStyle.Bold);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(400, 80);
            textBox1.TabIndex = 1;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Black;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(button7, 0, 0);
            tableLayoutPanel1.Controls.Add(button8, 1, 0);
            tableLayoutPanel1.Controls.Add(button9, 2, 0);
            tableLayoutPanel1.Controls.Add(buttonDivide, 3, 0);
            tableLayoutPanel1.Controls.Add(button4, 0, 1);
            tableLayoutPanel1.Controls.Add(button5, 1, 1);
            tableLayoutPanel1.Controls.Add(button6, 2, 1);
            tableLayoutPanel1.Controls.Add(buttonMult, 3, 1);
            tableLayoutPanel1.Controls.Add(button1, 0, 2);
            tableLayoutPanel1.Controls.Add(button2, 1, 2);
            tableLayoutPanel1.Controls.Add(button3, 2, 2);
            tableLayoutPanel1.Controls.Add(buttonMinus, 3, 2);
            tableLayoutPanel1.Controls.Add(button0, 0, 3);
            tableLayoutPanel1.Controls.Add(buttonClear, 1, 3);
            tableLayoutPanel1.Controls.Add(buttonEquals, 2, 3);
            tableLayoutPanel1.Controls.Add(buttonPlus, 3, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 80);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(400, 420);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // button7
            // 
            button7.Dock = DockStyle.Fill;
            button7.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button7.ForeColor = Color.Black;
            button7.Location = new Point(3, 3);
            button7.Name = "button7";
            button7.Size = new Size(94, 99);
            button7.TabIndex = 0;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Dock = DockStyle.Fill;
            button8.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button8.ForeColor = Color.Black;
            button8.Location = new Point(103, 3);
            button8.Name = "button8";
            button8.Size = new Size(94, 99);
            button8.TabIndex = 1;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.Dock = DockStyle.Fill;
            button9.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button9.ForeColor = Color.Black;
            button9.Location = new Point(203, 3);
            button9.Name = "button9";
            button9.Size = new Size(94, 99);
            button9.TabIndex = 2;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // buttonDivide
            // 
            buttonDivide.BackColor = Color.DarkOrange;
            buttonDivide.Dock = DockStyle.Fill;
            buttonDivide.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            buttonDivide.ForeColor = Color.Black;
            buttonDivide.Location = new Point(303, 3);
            buttonDivide.Name = "buttonDivide";
            buttonDivide.Size = new Size(94, 99);
            buttonDivide.TabIndex = 3;
            buttonDivide.Text = "/";
            buttonDivide.UseVisualStyleBackColor = false;
            buttonDivide.Click += buttonDivide_Click;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Fill;
            button4.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button4.ForeColor = Color.Black;
            button4.Location = new Point(3, 108);
            button4.Name = "button4";
            button4.Size = new Size(94, 99);
            button4.TabIndex = 4;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Fill;
            button5.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button5.ForeColor = Color.Black;
            button5.Location = new Point(103, 108);
            button5.Name = "button5";
            button5.Size = new Size(94, 99);
            button5.TabIndex = 5;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Fill;
            button6.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button6.ForeColor = Color.Black;
            button6.Location = new Point(203, 108);
            button6.Name = "button6";
            button6.Size = new Size(94, 99);
            button6.TabIndex = 6;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // buttonMult
            // 
            buttonMult.BackColor = Color.DarkOrange;
            buttonMult.Dock = DockStyle.Fill;
            buttonMult.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            buttonMult.ForeColor = Color.Black;
            buttonMult.Location = new Point(303, 108);
            buttonMult.Name = "buttonMult";
            buttonMult.Size = new Size(94, 99);
            buttonMult.TabIndex = 7;
            buttonMult.Text = "x";
            buttonMult.UseVisualStyleBackColor = false;
            buttonMult.Click += buttonMult_Click;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Fill;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(3, 213);
            button1.Name = "button1";
            button1.Size = new Size(94, 99);
            button1.TabIndex = 8;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Fill;
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(103, 213);
            button2.Name = "button2";
            button2.Size = new Size(94, 99);
            button2.TabIndex = 9;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Fill;
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(203, 213);
            button3.Name = "button3";
            button3.Size = new Size(94, 99);
            button3.TabIndex = 10;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // buttonMinus
            // 
            buttonMinus.BackColor = Color.DarkOrange;
            buttonMinus.Dock = DockStyle.Fill;
            buttonMinus.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            buttonMinus.ForeColor = Color.Black;
            buttonMinus.Location = new Point(303, 213);
            buttonMinus.Name = "buttonMinus";
            buttonMinus.Size = new Size(94, 99);
            buttonMinus.TabIndex = 11;
            buttonMinus.Text = "-";
            buttonMinus.UseVisualStyleBackColor = false;
            buttonMinus.Click += buttonMinus_Click;
            // 
            // button0
            // 
            button0.Dock = DockStyle.Fill;
            button0.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button0.ForeColor = Color.Black;
            button0.Location = new Point(3, 318);
            button0.Name = "button0";
            button0.Size = new Size(94, 99);
            button0.TabIndex = 12;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += button0_Click;
            // 
            // buttonClear
            // 
            buttonClear.BackColor = Color.DimGray;
            buttonClear.Dock = DockStyle.Fill;
            buttonClear.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            buttonClear.ForeColor = Color.Black;
            buttonClear.Location = new Point(103, 318);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(94, 99);
            buttonClear.TabIndex = 13;
            buttonClear.Text = "C";
            buttonClear.UseVisualStyleBackColor = false;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonEquals
            // 
            buttonEquals.BackColor = Color.DarkOrange;
            buttonEquals.Dock = DockStyle.Fill;
            buttonEquals.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            buttonEquals.ForeColor = Color.Black;
            buttonEquals.Location = new Point(203, 318);
            buttonEquals.Name = "buttonEquals";
            buttonEquals.Size = new Size(94, 99);
            buttonEquals.TabIndex = 14;
            buttonEquals.Text = "=";
            buttonEquals.UseVisualStyleBackColor = false;
            buttonEquals.Click += buttonEquals_Click;
            // 
            // buttonPlus
            // 
            buttonPlus.BackColor = Color.DarkOrange;
            buttonPlus.Dock = DockStyle.Fill;
            buttonPlus.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            buttonPlus.ForeColor = Color.Black;
            buttonPlus.Location = new Point(303, 318);
            buttonPlus.Name = "buttonPlus";
            buttonPlus.Size = new Size(94, 99);
            buttonPlus.TabIndex = 15;
            buttonPlus.Text = "+";
            buttonPlus.UseVisualStyleBackColor = false;
            buttonPlus.Click += buttonPlus_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 500);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "calcu by ralph salvs";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button buttonDivide;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button buttonMult;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button buttonMinus;
        private Button button0;
        private Button buttonClear;
        private Button buttonEquals;
        private Button buttonPlus;
    }
}