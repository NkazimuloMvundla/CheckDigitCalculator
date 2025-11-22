using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace CheckDigitCalculator
{
    public partial class Form1 : Form 
    {
        public Form1()
        {
            InitializeComponent();
            // Set initial state for result display
            lblCheckDigitResult.Text = "?";
        }

        /// <summary>
        /// Handles the click event for the Calculate Check Digit button.
        /// </summary>
        private void btnCalculate_Click(object sender, EventArgs e)
        {

            string input = txtSerialInput.Text.Replace(" ", "").Trim();
            List<string> trace = new List<string>();
            rtbTrace.Clear();


            if (input.Length != 8 || !input.All(char.IsDigit))
            {
                MessageBox.Show("Please enter an exactly 8-digit numeric serial number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblCheckDigitResult.Text = "X";
                return;
            }

            try
            {
     
                int checkDigit = CheckDigitCalculator.CalculateCheckDigit(input, out trace);

                lblCheckDigitResult.Text = checkDigit.ToString();
                lblCheckDigitResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(100)))));

                DisplayTrace(trace);
            }
            catch (ArgumentException ex)
            {

                MessageBox.Show(ex.Message, "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblCheckDigitResult.Text = "X";
                lblCheckDigitResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69))))); // Red on error
            }
            catch (Exception ex)
            {
     
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblCheckDigitResult.Text = "X";
            }
        }

        /// <summary>
        /// Formats and displays the calculation trace steps in the RichTextBox.
        /// </summary>
        private void DisplayTrace(List<string> traceSteps)
        {
            if (traceSteps == null || traceSteps.Count == 0) return;

            rtbTrace.AppendText("Starting Serial: " + traceSteps[0] + Environment.NewLine + Environment.NewLine);

            for (int i = 0; i < traceSteps.Count - 1; i++)
            {
                string current = traceSteps[i];
                string next = traceSteps[i + 1];

                rtbTrace.AppendText($"Step {i + 1}: {current}");
                rtbTrace.AppendText(Environment.NewLine);

                rtbTrace.AppendText($"  -> Next Sequence: {next}");
                rtbTrace.AppendText(Environment.NewLine);

                if (i < traceSteps.Count - 2)
                {
                    rtbTrace.AppendText(Environment.NewLine);
                }
            }

            rtbTrace.AppendText(Environment.NewLine);
            rtbTrace.AppendText("-------------------------------------" + Environment.NewLine);
            rtbTrace.AppendText($"FINAL CHECK DIGIT: {traceSteps.Last()}" + Environment.NewLine);
        }
    }
}