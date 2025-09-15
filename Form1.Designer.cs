namespace Math_Quiz_App
{
    partial class mathQuiz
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
            components = new System.ComponentModel.Container();
            timeLabel = new Label();
            timeLeft = new Label();
            plusLeftLabel = new Label();
            plus = new Label();
            plusRightLabel = new Label();
            plusEquals = new Label();
            sum = new NumericUpDown();
            difference = new NumericUpDown();
            minusEquals = new Label();
            minusRightLabel = new Label();
            minus = new Label();
            minusLeftLabel = new Label();
            product = new NumericUpDown();
            timesEquals = new Label();
            timesRightLabel = new Label();
            times = new Label();
            timesLeftLabel = new Label();
            quotient = new NumericUpDown();
            dividedEquals = new Label();
            dividedRightLabel = new Label();
            divided = new Label();
            dividedLeftLabel = new Label();
            startButton = new Button();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)sum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)difference).BeginInit();
            ((System.ComponentModel.ISupportInitialize)product).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quotient).BeginInit();
            SuspendLayout();
            // 
            // timeLabel
            // 
            timeLabel.BorderStyle = BorderStyle.Fixed3D;
            timeLabel.Font = new Font("Segoe UI", 15.75F);
            timeLabel.Location = new Point(272, 9);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(200, 30);
            timeLabel.TabIndex = 0;
            // 
            // timeLeft
            // 
            timeLeft.AutoSize = true;
            timeLeft.Font = new Font("Segoe UI", 15.75F);
            timeLeft.Location = new Point(162, 9);
            timeLeft.Name = "timeLeft";
            timeLeft.Size = new Size(104, 30);
            timeLeft.TabIndex = 1;
            timeLeft.Text = "Time Left:";
            // 
            // plusLeftLabel
            // 
            plusLeftLabel.Font = new Font("Segoe UI", 18F);
            plusLeftLabel.Location = new Point(50, 75);
            plusLeftLabel.Name = "plusLeftLabel";
            plusLeftLabel.Size = new Size(60, 50);
            plusLeftLabel.TabIndex = 2;
            plusLeftLabel.Text = "?";
            plusLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // plus
            // 
            plus.Font = new Font("Segoe UI", 18F);
            plus.Location = new Point(116, 75);
            plus.Name = "plus";
            plus.Size = new Size(60, 50);
            plus.TabIndex = 3;
            plus.Text = "+";
            plus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // plusRightLabel
            // 
            plusRightLabel.Font = new Font("Segoe UI", 18F);
            plusRightLabel.Location = new Point(182, 75);
            plusRightLabel.Name = "plusRightLabel";
            plusRightLabel.Size = new Size(60, 50);
            plusRightLabel.TabIndex = 4;
            plusRightLabel.Text = "?";
            plusRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // plusEquals
            // 
            plusEquals.Font = new Font("Segoe UI", 18F);
            plusEquals.Location = new Point(248, 75);
            plusEquals.Name = "plusEquals";
            plusEquals.Size = new Size(60, 50);
            plusEquals.TabIndex = 5;
            plusEquals.Text = "=";
            plusEquals.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sum
            // 
            sum.Font = new Font("Segoe UI", 18F);
            sum.Location = new Point(313, 82);
            sum.Margin = new Padding(2);
            sum.Name = "sum";
            sum.Size = new Size(100, 39);
            sum.TabIndex = 1;
            // 
            // difference
            // 
            difference.Font = new Font("Segoe UI", 18F);
            difference.Location = new Point(313, 132);
            difference.Margin = new Padding(2);
            difference.Name = "difference";
            difference.Size = new Size(100, 39);
            difference.TabIndex = 2;
            // 
            // minusEquals
            // 
            minusEquals.Font = new Font("Segoe UI", 18F);
            minusEquals.Location = new Point(248, 125);
            minusEquals.Name = "minusEquals";
            minusEquals.Size = new Size(60, 50);
            minusEquals.TabIndex = 10;
            minusEquals.Text = "=";
            minusEquals.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // minusRightLabel
            // 
            minusRightLabel.Font = new Font("Segoe UI", 18F);
            minusRightLabel.Location = new Point(182, 125);
            minusRightLabel.Name = "minusRightLabel";
            minusRightLabel.Size = new Size(60, 50);
            minusRightLabel.TabIndex = 9;
            minusRightLabel.Text = "?";
            minusRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // minus
            // 
            minus.Font = new Font("Segoe UI", 18F);
            minus.Location = new Point(116, 125);
            minus.Name = "minus";
            minus.Size = new Size(60, 50);
            minus.TabIndex = 8;
            minus.Text = "-";
            minus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // minusLeftLabel
            // 
            minusLeftLabel.Font = new Font("Segoe UI", 18F);
            minusLeftLabel.Location = new Point(50, 125);
            minusLeftLabel.Name = "minusLeftLabel";
            minusLeftLabel.Size = new Size(60, 50);
            minusLeftLabel.TabIndex = 7;
            minusLeftLabel.Text = "?";
            minusLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // product
            // 
            product.Font = new Font("Segoe UI", 18F);
            product.Location = new Point(313, 182);
            product.Margin = new Padding(2);
            product.Name = "product";
            product.Size = new Size(100, 39);
            product.TabIndex = 3;
            // 
            // timesEquals
            // 
            timesEquals.Font = new Font("Segoe UI", 18F);
            timesEquals.Location = new Point(248, 175);
            timesEquals.Name = "timesEquals";
            timesEquals.Size = new Size(60, 50);
            timesEquals.TabIndex = 15;
            timesEquals.Text = "=";
            timesEquals.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timesRightLabel
            // 
            timesRightLabel.Font = new Font("Segoe UI", 18F);
            timesRightLabel.Location = new Point(182, 175);
            timesRightLabel.Name = "timesRightLabel";
            timesRightLabel.Size = new Size(60, 50);
            timesRightLabel.TabIndex = 14;
            timesRightLabel.Text = "?";
            timesRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // times
            // 
            times.Font = new Font("Segoe UI", 18F);
            times.Location = new Point(116, 175);
            times.Name = "times";
            times.Size = new Size(60, 50);
            times.TabIndex = 13;
            times.Text = "*";
            times.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timesLeftLabel
            // 
            timesLeftLabel.Font = new Font("Segoe UI", 18F);
            timesLeftLabel.Location = new Point(50, 175);
            timesLeftLabel.Name = "timesLeftLabel";
            timesLeftLabel.Size = new Size(60, 50);
            timesLeftLabel.TabIndex = 12;
            timesLeftLabel.Text = "?";
            timesLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // quotient
            // 
            quotient.Font = new Font("Segoe UI", 18F);
            quotient.Location = new Point(313, 232);
            quotient.Margin = new Padding(2);
            quotient.Name = "quotient";
            quotient.Size = new Size(100, 39);
            quotient.TabIndex = 4;
            // 
            // dividedEquals
            // 
            dividedEquals.Font = new Font("Segoe UI", 18F);
            dividedEquals.Location = new Point(248, 225);
            dividedEquals.Name = "dividedEquals";
            dividedEquals.Size = new Size(60, 50);
            dividedEquals.TabIndex = 20;
            dividedEquals.Text = "=";
            dividedEquals.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dividedRightLabel
            // 
            dividedRightLabel.Font = new Font("Segoe UI", 18F);
            dividedRightLabel.Location = new Point(182, 225);
            dividedRightLabel.Name = "dividedRightLabel";
            dividedRightLabel.Size = new Size(60, 50);
            dividedRightLabel.TabIndex = 19;
            dividedRightLabel.Text = "?";
            dividedRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // divided
            // 
            divided.Font = new Font("Segoe UI", 18F);
            divided.Location = new Point(116, 225);
            divided.Name = "divided";
            divided.Size = new Size(60, 50);
            divided.TabIndex = 18;
            divided.Text = "÷";
            divided.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dividedLeftLabel
            // 
            dividedLeftLabel.Font = new Font("Segoe UI", 18F);
            dividedLeftLabel.Location = new Point(50, 225);
            dividedLeftLabel.Name = "dividedLeftLabel";
            dividedLeftLabel.Size = new Size(60, 50);
            dividedLeftLabel.TabIndex = 17;
            dividedLeftLabel.Text = "?";
            dividedLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // startButton
            // 
            startButton.AutoSize = true;
            startButton.Font = new Font("Segoe UI", 14F);
            startButton.Location = new Point(50, 290);
            startButton.Name = "startButton";
            startButton.Size = new Size(104, 35);
            startButton.TabIndex = 0;
            startButton.Text = "Start Quiz";
            startButton.UseVisualStyleBackColor = true;
            startButton.Click += startButton_Click;
            // 
            // timer
            // 
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // mathQuiz
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 361);
            Controls.Add(startButton);
            Controls.Add(quotient);
            Controls.Add(dividedEquals);
            Controls.Add(dividedRightLabel);
            Controls.Add(divided);
            Controls.Add(dividedLeftLabel);
            Controls.Add(product);
            Controls.Add(timesEquals);
            Controls.Add(timesRightLabel);
            Controls.Add(times);
            Controls.Add(timesLeftLabel);
            Controls.Add(difference);
            Controls.Add(minusEquals);
            Controls.Add(minusRightLabel);
            Controls.Add(minus);
            Controls.Add(minusLeftLabel);
            Controls.Add(sum);
            Controls.Add(plusEquals);
            Controls.Add(plusRightLabel);
            Controls.Add(plus);
            Controls.Add(plusLeftLabel);
            Controls.Add(timeLeft);
            Controls.Add(timeLabel);
            Name = "mathQuiz";
            ShowIcon = false;
            Text = "Math Quiz";
            ((System.ComponentModel.ISupportInitialize)sum).EndInit();
            ((System.ComponentModel.ISupportInitialize)difference).EndInit();
            ((System.ComponentModel.ISupportInitialize)product).EndInit();
            ((System.ComponentModel.ISupportInitialize)quotient).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label timeLabel;
        private Label timeLeft;
        private Label plusLeftLabel;
        private Label plus;
        private Label plusRightLabel;
        private Label plusEquals;
        private NumericUpDown sum;
        private NumericUpDown difference;
        private Label minusEquals;
        private Label minusRightLabel;
        private Label minus;
        private Label minusLeftLabel;
        private NumericUpDown product;
        private Label timesEquals;
        private Label timesRightLabel;
        private Label times;
        private Label timesLeftLabel;
        private NumericUpDown quotient;
        private Label dividedEquals;
        private Label dividedRightLabel;
        private Label divided;
        private Label dividedLeftLabel;
        private Button startButton;
        private System.Windows.Forms.Timer timer;
    }
}
