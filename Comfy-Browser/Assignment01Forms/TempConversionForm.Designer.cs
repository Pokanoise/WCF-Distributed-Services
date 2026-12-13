namespace MyBrowser
{
    partial class TempConversionForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.GreetingResponse = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.F2CResult = new System.Windows.Forms.Label();
            this.C2FResult = new System.Windows.Forms.Label();
            this.fInput = new System.Windows.Forms.TextBox();
            this.cInput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 0;
            // 
            // GreetingResponse
            // 
            this.GreetingResponse.AutoSize = true;
            this.GreetingResponse.Location = new System.Drawing.Point(218, 60);
            this.GreetingResponse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.GreetingResponse.Name = "GreetingResponse";
            this.GreetingResponse.Size = new System.Drawing.Size(0, 13);
            this.GreetingResponse.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(89, 73);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Fahrenheit to Celsius Converter -->";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(89, 110);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Celsius to Fahrenheit Converter -->";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // F2CResult
            // 
            this.F2CResult.AutoSize = true;
            this.F2CResult.Location = new System.Drawing.Point(310, 77);
            this.F2CResult.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.F2CResult.Name = "F2CResult";
            this.F2CResult.Size = new System.Drawing.Size(54, 13);
            this.F2CResult.TabIndex = 10;
            this.F2CResult.Text = "Output -->";
            this.F2CResult.Click += new System.EventHandler(this.F2CResult_Click);
            // 
            // C2FResult
            // 
            this.C2FResult.AutoSize = true;
            this.C2FResult.Location = new System.Drawing.Point(310, 109);
            this.C2FResult.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.C2FResult.Name = "C2FResult";
            this.C2FResult.Size = new System.Drawing.Size(54, 13);
            this.C2FResult.TabIndex = 11;
            this.C2FResult.Text = "Output -->";
            this.C2FResult.Click += new System.EventHandler(this.C2FResult_Click);
            // 
            // fInput
            // 
            this.fInput.Location = new System.Drawing.Point(263, 73);
            this.fInput.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.fInput.Name = "fInput";
            this.fInput.Size = new System.Drawing.Size(38, 20);
            this.fInput.TabIndex = 12;
            this.fInput.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cInput
            // 
            this.cInput.Location = new System.Drawing.Point(263, 109);
            this.cInput.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cInput.Name = "cInput";
            this.cInput.Size = new System.Drawing.Size(38, 20);
            this.cInput.TabIndex = 13;
            this.cInput.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // TempConversionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 416);
            this.Controls.Add(this.cInput);
            this.Controls.Add(this.fInput);
            this.Controls.Add(this.C2FResult);
            this.Controls.Add(this.F2CResult);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.GreetingResponse);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "TempConversionForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label GreetingResponse;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label F2CResult;
        private System.Windows.Forms.Label C2FResult;
        private System.Windows.Forms.TextBox fInput;
        private System.Windows.Forms.TextBox cInput;
    }
}

