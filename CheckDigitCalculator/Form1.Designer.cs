namespace CheckDigitCalculator
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            // Declare UI elements
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSerialInput = new System.Windows.Forms.Label();
            this.txtSerialInput = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblResultLabel = new System.Windows.Forms.Label();
            this.lblCheckDigitResult = new System.Windows.Forms.Label();
            this.lblTraceTitle = new System.Windows.Forms.Label();
            this.rtbTrace = new System.Windows.Forms.RichTextBox();
            this.lblInstructions = new System.Windows.Forms.Label();

            // Form Setup
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 600);
            this.Text = "Serial Number Check Digit Calculator";
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(255))))); // Ghost White

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100))))); // Dark Blue
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Size = new System.Drawing.Size(425, 41);
            this.lblTitle.Text = "Serial Number Check Digit Tool";
            this.Controls.Add(this.lblTitle);

            //
            // lblInstructions
            //
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100))))); // Gray
            this.lblInstructions.Location = new System.Drawing.Point(35, 75);
            this.lblInstructions.Size = new System.Drawing.Size(350, 20);
            this.lblInstructions.Text = "Enter the 8-digit serial number below (e.g., 73564513):";
            this.Controls.Add(this.lblInstructions);

            // 
            // lblSerialInput
            // 
            this.lblSerialInput.AutoSize = true;
            this.lblSerialInput.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSerialInput.Location = new System.Drawing.Point(30, 120);
            this.lblSerialInput.Size = new System.Drawing.Size(130, 28);
            this.lblSerialInput.Text = "Serial Number:";
            this.Controls.Add(this.lblSerialInput);

            // 
            // txtSerialInput
            // 
            this.txtSerialInput.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // FIXED: Moved X from 170 to 200
            this.txtSerialInput.Location = new System.Drawing.Point(200, 115);
            this.txtSerialInput.Size = new System.Drawing.Size(220, 35);
            this.txtSerialInput.MaxLength = 8;
            this.txtSerialInput.TabIndex = 0;
            this.Controls.Add(this.txtSerialInput);

            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.ForeColor = System.Drawing.Color.White;

            this.btnCalculate.Location = new System.Drawing.Point(450, 110);
            this.btnCalculate.Size = new System.Drawing.Size(200, 45);
            this.btnCalculate.Text = "Calculate Check Digit";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.TabIndex = 1;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            this.Controls.Add(this.btnCalculate);

            // 
            // lblResultLabel
            // 
            this.lblResultLabel.AutoSize = true;
            this.lblResultLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultLabel.Location = new System.Drawing.Point(30, 200);
            this.lblResultLabel.Size = new System.Drawing.Size(210, 37);
            this.lblResultLabel.Text = "Check Digit is:";
            this.Controls.Add(this.lblResultLabel);

            // 
            // lblCheckDigitResult
            // 
            this.lblCheckDigitResult.AutoSize = true;
            this.lblCheckDigitResult.Font = new System.Drawing.Font("Consolas", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckDigitResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69))))); // Red
            this.lblCheckDigitResult.Location = new System.Drawing.Point(240, 160);
            this.lblCheckDigitResult.Size = new System.Drawing.Size(89, 94);
            this.lblCheckDigitResult.Text = "?";
            this.Controls.Add(this.lblCheckDigitResult);

            // 
            // lblTraceTitle
            // 
            this.lblTraceTitle.AutoSize = true;
            this.lblTraceTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTraceTitle.Location = new System.Drawing.Point(30, 280);
            this.lblTraceTitle.Size = new System.Drawing.Size(248, 32);
            this.lblTraceTitle.Text = "Calculation Steps/Trace:";
            this.Controls.Add(this.lblTraceTitle);

            // 
            // rtbTrace
            // 
            this.rtbTrace.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbTrace.Location = new System.Drawing.Point(35, 320);
            this.rtbTrace.Size = new System.Drawing.Size(615, 230);
            this.rtbTrace.ReadOnly = true;
            this.rtbTrace.BackColor = System.Drawing.Color.White;
            this.rtbTrace.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Controls.Add(this.rtbTrace);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSerialInput;
        private System.Windows.Forms.TextBox txtSerialInput;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblResultLabel;
        private System.Windows.Forms.Label lblCheckDigitResult;
        private System.Windows.Forms.Label lblTraceTitle;
        private System.Windows.Forms.RichTextBox rtbTrace;
        private System.Windows.Forms.Label lblInstructions;

        #endregion
    }
}