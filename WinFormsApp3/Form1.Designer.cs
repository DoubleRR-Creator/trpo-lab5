namespace WinFormsApp3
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
            textDisplay = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button0 = new Button();
            buttonPLUS = new Button();
            buttonMINUS = new Button();
            buttonDEL = new Button();
            buttonUMN = new Button();
            buttonRavno = new Button();
            buttonCLEAR = new Button();
            buttonZNAK = new Button();
            buttonTOCHKA = new Button();
            buttonGeoDirect = new Button();
            buttonGeoClear = new Button();
            SuspendLayout();
            // 
            // textDisplay
            // 
            textDisplay.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textDisplay.Location = new Point(10, 46);
            textDisplay.Multiline = true;
            textDisplay.Name = "textDisplay";
            textDisplay.ReadOnly = true;
            textDisplay.RightToLeft = RightToLeft.No;
            textDisplay.Size = new Size(402, 76);
            textDisplay.TabIndex = 0;
            textDisplay.TextAlign = HorizontalAlignment.Right;
            textDisplay.TextChanged += textDisplay_TextChanged;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(20, 149);
            button1.Name = "button1";
            button1.Size = new Size(67, 70);
            button1.TabIndex = 1;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += numberClick;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(93, 149);
            button2.Name = "button2";
            button2.Size = new Size(67, 70);
            button2.TabIndex = 2;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += numberClick;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(166, 149);
            button3.Name = "button3";
            button3.Size = new Size(67, 70);
            button3.TabIndex = 3;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += numberClick;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button4.Location = new Point(20, 233);
            button4.Name = "button4";
            button4.Size = new Size(67, 70);
            button4.TabIndex = 4;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += numberClick;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button5.Location = new Point(93, 233);
            button5.Name = "button5";
            button5.Size = new Size(67, 70);
            button5.TabIndex = 5;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += numberClick;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button6.Location = new Point(166, 233);
            button6.Name = "button6";
            button6.Size = new Size(67, 70);
            button6.TabIndex = 6;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += numberClick;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button7.Location = new Point(20, 321);
            button7.Name = "button7";
            button7.Size = new Size(67, 70);
            button7.TabIndex = 7;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += numberClick;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button8.Location = new Point(93, 321);
            button8.Name = "button8";
            button8.Size = new Size(67, 70);
            button8.TabIndex = 8;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += numberClick;
            // 
            // button9
            // 
            button9.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button9.Location = new Point(166, 321);
            button9.Name = "button9";
            button9.Size = new Size(67, 70);
            button9.TabIndex = 9;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += numberClick;
            // 
            // button0
            // 
            button0.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button0.Location = new Point(93, 397);
            button0.Name = "button0";
            button0.Size = new Size(67, 70);
            button0.TabIndex = 10;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += numberClick;
            // 
            // buttonPLUS
            // 
            buttonPLUS.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonPLUS.Location = new Point(260, 149);
            buttonPLUS.Name = "buttonPLUS";
            buttonPLUS.Size = new Size(67, 70);
            buttonPLUS.TabIndex = 11;
            buttonPLUS.Text = "+";
            buttonPLUS.UseVisualStyleBackColor = true;
            buttonPLUS.Click += buttonPLUS_Click;
            // 
            // buttonMINUS
            // 
            buttonMINUS.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonMINUS.Location = new Point(260, 233);
            buttonMINUS.Name = "buttonMINUS";
            buttonMINUS.Size = new Size(67, 70);
            buttonMINUS.TabIndex = 12;
            buttonMINUS.Text = "-";
            buttonMINUS.UseVisualStyleBackColor = true;
            buttonMINUS.Click += buttonMINUS_Click;
            // 
            // buttonDEL
            // 
            buttonDEL.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDEL.Location = new Point(260, 321);
            buttonDEL.Name = "buttonDEL";
            buttonDEL.Size = new Size(67, 70);
            buttonDEL.TabIndex = 13;
            buttonDEL.Text = "/";
            buttonDEL.UseVisualStyleBackColor = true;
            buttonDEL.Click += buttonDEL_Click;
            // 
            // buttonUMN
            // 
            buttonUMN.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonUMN.Location = new Point(260, 397);
            buttonUMN.Name = "buttonUMN";
            buttonUMN.Size = new Size(67, 70);
            buttonUMN.TabIndex = 14;
            buttonUMN.Text = "*";
            buttonUMN.UseVisualStyleBackColor = true;
            buttonUMN.Click += buttonUMN_Click;
            // 
            // buttonRavno
            // 
            buttonRavno.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonRavno.Location = new Point(166, 397);
            buttonRavno.Name = "buttonRavno";
            buttonRavno.Size = new Size(67, 70);
            buttonRavno.TabIndex = 15;
            buttonRavno.Text = "=";
            buttonRavno.UseVisualStyleBackColor = true;
            buttonRavno.Click += buttonRavno_Click;
            // 
            // buttonCLEAR
            // 
            buttonCLEAR.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonCLEAR.Location = new Point(333, 149);
            buttonCLEAR.Name = "buttonCLEAR";
            buttonCLEAR.Size = new Size(67, 70);
            buttonCLEAR.TabIndex = 16;
            buttonCLEAR.Text = "C";
            buttonCLEAR.UseVisualStyleBackColor = true;
            buttonCLEAR.Click += buttonCLEAR_Click;
            // 
            // buttonZNAK
            // 
            buttonZNAK.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonZNAK.Location = new Point(333, 233);
            buttonZNAK.Name = "buttonZNAK";
            buttonZNAK.Size = new Size(67, 70);
            buttonZNAK.TabIndex = 17;
            buttonZNAK.Text = "+/-";
            buttonZNAK.UseVisualStyleBackColor = true;
            buttonZNAK.Click += button1_Click;
            // 
            // buttonTOCHKA
            // 
            buttonTOCHKA.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonTOCHKA.Location = new Point(20, 397);
            buttonTOCHKA.Name = "buttonTOCHKA";
            buttonTOCHKA.Size = new Size(67, 70);
            buttonTOCHKA.TabIndex = 18;
            buttonTOCHKA.Text = ",";
            buttonTOCHKA.UseVisualStyleBackColor = true;
            buttonTOCHKA.Click += buttonTOCHKA_Click;
            // 
            // buttonGeoDirect
            // 
            buttonGeoDirect.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonGeoDirect.Location = new Point(333, 321);
            buttonGeoDirect.Name = "buttonGeoDirect";
            buttonGeoDirect.Size = new Size(67, 70);
            buttonGeoDirect.TabIndex = 19;
            buttonGeoDirect.Text = "ГЕО";
            buttonGeoDirect.UseVisualStyleBackColor = true;
            buttonGeoDirect.Click += buttonGeoDirect_Click;
            // 
            // buttonGeoClear
            // 
            buttonGeoClear.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonGeoClear.Location = new Point(333, 397);
            buttonGeoClear.Name = "buttonGeoClear";
            buttonGeoClear.Size = new Size(67, 70);
            buttonGeoClear.TabIndex = 20;
            buttonGeoClear.Text = "СБРОС";
            buttonGeoClear.UseVisualStyleBackColor = true;
            buttonGeoClear.Click += buttonGeoClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 537);
            Controls.Add(buttonGeoClear);
            Controls.Add(buttonGeoDirect);
            Controls.Add(buttonTOCHKA);
            Controls.Add(buttonZNAK);
            Controls.Add(buttonCLEAR);
            Controls.Add(buttonRavno);
            Controls.Add(buttonUMN);
            Controls.Add(buttonDEL);
            Controls.Add(buttonMINUS);
            Controls.Add(buttonPLUS);
            Controls.Add(button0);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textDisplay);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            RightToLeft = RightToLeft.No;
            Text = "KALKULATOR";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textDisplay;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button0;
        private Button buttonPLUS;
        private Button buttonMINUS;
        private Button buttonDEL;
        private Button buttonUMN;
        private Button buttonRavno;
        private Button buttonCLEAR;
        private Button buttonZNAK;
        private Button buttonTOCHKA;
        private Button buttonGeoDirect;
        private Button buttonGeoClear;
    }
}