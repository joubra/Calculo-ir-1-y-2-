namespace Calculo_ir_1__y_2_
{
    partial class Form1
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
            label1 = new Label();
            txtSubtotal = new TextBox();
            label2 = new Label();
            txtIva = new TextBox();
            btnCalculoIr1 = new Button();
            button2 = new Button();
            label3 = new Label();
            txtIr1 = new TextBox();
            label4 = new Label();
            txtIr2 = new TextBox();
            txtNetoAPagar = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(61, 38);
            label1.Name = "label1";
            label1.Size = new Size(155, 25);
            label1.TabIndex = 0;
            label1.Text = "Cantidad Subtotal";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(42, 82);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(190, 31);
            txtSubtotal.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ButtonHighlight;
            label2.ForeColor = Color.DarkBlue;
            label2.Location = new Point(61, 166);
            label2.Name = "label2";
            label2.Size = new Size(111, 25);
            label2.TabIndex = 2;
            label2.Text = "Cantidad Iva";
            // 
            // txtIva
            // 
            txtIva.Location = new Point(42, 236);
            txtIva.Name = "txtIva";
            txtIva.Size = new Size(190, 31);
            txtIva.TabIndex = 3;
            // 
            // btnCalculoIr1
            // 
            btnCalculoIr1.BackColor = SystemColors.ActiveCaption;
            btnCalculoIr1.Location = new Point(42, 304);
            btnCalculoIr1.Name = "btnCalculoIr1";
            btnCalculoIr1.Size = new Size(180, 34);
            btnCalculoIr1.TabIndex = 4;
            btnCalculoIr1.Text = "Calculo IR 1%";
            btnCalculoIr1.UseVisualStyleBackColor = false;
            btnCalculoIr1.Click += btnCalculoIr1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSeaGreen;
            button2.Location = new Point(34, 406);
            button2.Name = "button2";
            button2.Size = new Size(188, 41);
            button2.TabIndex = 5;
            button2.Text = "Calculo IR 1% y 2%";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonHighlight;
            label3.ForeColor = Color.DarkBlue;
            label3.Location = new Point(403, 38);
            label3.Name = "label3";
            label3.Size = new Size(134, 25);
            label3.TabIndex = 6;
            label3.Text = "Cantidad IR 1%";
            // 
            // txtIr1
            // 
            txtIr1.Enabled = false;
            txtIr1.Location = new Point(377, 82);
            txtIr1.Name = "txtIr1";
            txtIr1.Size = new Size(190, 31);
            txtIr1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ButtonHighlight;
            label4.ForeColor = Color.DarkBlue;
            label4.Location = new Point(403, 144);
            label4.Name = "label4";
            label4.Size = new Size(134, 25);
            label4.TabIndex = 8;
            label4.Text = "Cantidad IR 2%";
            // 
            // txtIr2
            // 
            txtIr2.Enabled = false;
            txtIr2.Location = new Point(377, 205);
            txtIr2.Name = "txtIr2";
            txtIr2.Size = new Size(190, 31);
            txtIr2.TabIndex = 9;
            // 
            // txtNetoAPagar
            // 
            txtNetoAPagar.Enabled = false;
            txtNetoAPagar.Location = new Point(377, 337);
            txtNetoAPagar.Name = "txtNetoAPagar";
            txtNetoAPagar.Size = new Size(190, 31);
            txtNetoAPagar.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ButtonHighlight;
            label5.ForeColor = Color.DarkBlue;
            label5.Location = new Point(403, 284);
            label5.Name = "label5";
            label5.Size = new Size(119, 25);
            label5.TabIndex = 11;
            label5.Text = "Neto a Pagar ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 509);
            Controls.Add(label5);
            Controls.Add(txtNetoAPagar);
            Controls.Add(txtIr2);
            Controls.Add(label4);
            Controls.Add(txtIr1);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(btnCalculoIr1);
            Controls.Add(txtIva);
            Controls.Add(label2);
            Controls.Add(txtSubtotal);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSubtotal;
        private Label label2;
        private TextBox txtIva;
        private Button btnCalculoIr1;
        private Button button2;
        private Label label3;
        private TextBox txtIr1;
        private Label label4;
        private TextBox txtIr2;
        private TextBox txtNetoAPagar;
        private Label label5;
    }
}
