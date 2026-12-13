namespace MyBrowser
{
    partial class SortingForm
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
            this.SortingDescription = new System.Windows.Forms.Label();
            this.SortedNumbersLabel = new System.Windows.Forms.Label();
            this.textboxInput = new System.Windows.Forms.TextBox();
            this.SortConfirm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SortingDescription
            // 
            this.SortingDescription.AutoSize = true;
            this.SortingDescription.Location = new System.Drawing.Point(29, 174);
            this.SortingDescription.Name = "SortingDescription";
            this.SortingDescription.Size = new System.Drawing.Size(396, 20);
            this.SortingDescription.TabIndex = 0;
            this.SortingDescription.Text = "Input integers seperated by commas in the text field -->";
            this.SortingDescription.Click += new System.EventHandler(this.SortingDescription_Click);
            // 
            // SortedNumbersLabel
            // 
            this.SortedNumbersLabel.AutoSize = true;
            this.SortedNumbersLabel.BackColor = System.Drawing.SystemColors.Control;
            this.SortedNumbersLabel.Location = new System.Drawing.Point(29, 329);
            this.SortedNumbersLabel.Name = "SortedNumbersLabel";
            this.SortedNumbersLabel.Size = new System.Drawing.Size(148, 20);
            this.SortedNumbersLabel.TabIndex = 1;
            this.SortedNumbersLabel.Text = "Sorted Numbers -->";
            this.SortedNumbersLabel.Click += new System.EventHandler(this.label1_Click);
            // 
            // textboxInput
            // 
            this.textboxInput.Location = new System.Drawing.Point(445, 171);
            this.textboxInput.Name = "textboxInput";
            this.textboxInput.Size = new System.Drawing.Size(254, 26);
            this.textboxInput.TabIndex = 2;
            this.textboxInput.TextChanged += new System.EventHandler(this.textboxInput_TextChanged);
            // 
            // SortConfirm
            // 
            this.SortConfirm.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.SortConfirm.Location = new System.Drawing.Point(713, 158);
            this.SortConfirm.Name = "SortConfirm";
            this.SortConfirm.Size = new System.Drawing.Size(75, 51);
            this.SortConfirm.TabIndex = 3;
            this.SortConfirm.Text = "Sort";
            this.SortConfirm.UseVisualStyleBackColor = false;
            this.SortConfirm.Click += new System.EventHandler(this.SortConfirm_Click);
            // 
            // SortingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SortConfirm);
            this.Controls.Add(this.textboxInput);
            this.Controls.Add(this.SortedNumbersLabel);
            this.Controls.Add(this.SortingDescription);
            this.Name = "SortingForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.SortingForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label SortingDescription;
        private System.Windows.Forms.Label SortedNumbersLabel;
        private System.Windows.Forms.TextBox textboxInput;
        private System.Windows.Forms.Button SortConfirm;
    }
}