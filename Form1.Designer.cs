namespace _123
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
            rdoMedium = new RadioButton();
            rdoLarge = new RadioButton();
            chkPearl = new CheckBox();
            chkCoconut = new CheckBox();
            chkPudding = new CheckBox();
            btnCalc = new Button();
            lblTotal = new Label();
            cboSugar = new ComboBox();
            cboIce = new ComboBox();
            chktofu = new CheckBox();
            cboTea = new ComboBox();
            SuspendLayout();
            // 
            // rdoMedium
            // 
            rdoMedium.AutoSize = true;
            rdoMedium.Location = new Point(142, 30);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(82, 23);
            rdoMedium.TabIndex = 0;
            rdoMedium.TabStop = true;
            rdoMedium.Text = "中杯 40";
            rdoMedium.UseVisualStyleBackColor = true;
            // 
            // rdoLarge
            // 
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(320, 30);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(82, 23);
            rdoLarge.TabIndex = 1;
            rdoLarge.TabStop = true;
            rdoLarge.Text = "大杯 55";
            rdoLarge.UseVisualStyleBackColor = true;
            // 
            // chkPearl
            // 
            chkPearl.AutoSize = true;
            chkPearl.Location = new Point(23, 85);
            chkPearl.Name = "chkPearl";
            chkPearl.Size = new Size(94, 23);
            chkPearl.TabIndex = 2;
            chkPearl.Text = "珍珠 +10";
            chkPearl.UseVisualStyleBackColor = true;
            // 
            // chkCoconut
            // 
            chkCoconut.AutoSize = true;
            chkCoconut.Location = new Point(23, 133);
            chkCoconut.Name = "chkCoconut";
            chkCoconut.Size = new Size(94, 23);
            chkCoconut.TabIndex = 3;
            chkCoconut.Text = "椰果 +10";
            chkCoconut.UseVisualStyleBackColor = true;
            // 
            // chkPudding
            // 
            chkPudding.AutoSize = true;
            chkPudding.Location = new Point(23, 179);
            chkPudding.Name = "chkPudding";
            chkPudding.Size = new Size(94, 23);
            chkPudding.TabIndex = 4;
            chkPudding.Text = "布丁 +15";
            chkPudding.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(202, 164);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(94, 29);
            btnCalc.TabIndex = 5;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(338, 174);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(82, 19);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "總價：0 元";
            // 
            // cboSugar
            // 
            cboSugar.FormattingEnabled = true;
            cboSugar.Location = new Point(352, 116);
            cboSugar.Name = "cboSugar";
            cboSugar.Size = new Size(151, 27);
            cboSugar.TabIndex = 7;
            // 
            // cboIce
            // 
            cboIce.FormattingEnabled = true;
            cboIce.Location = new Point(352, 83);
            cboIce.Name = "cboIce";
            cboIce.Size = new Size(151, 27);
            cboIce.TabIndex = 8;
            // 
            // chktofu
            // 
            chktofu.AutoSize = true;
            chktofu.Location = new Point(23, 218);
            chktofu.Name = "chktofu";
            chktofu.Size = new Size(90, 23);
            chktofu.TabIndex = 9;
            chktofu.Text = "豆花+15";
            chktofu.UseVisualStyleBackColor = true;
            // 
            // cboTea
            // 
            cboTea.FormattingEnabled = true;
            cboTea.Location = new Point(159, 85);
            cboTea.Name = "cboTea";
            cboTea.Size = new Size(151, 27);
            cboTea.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 296);
            Controls.Add(cboTea);
            Controls.Add(chktofu);
            Controls.Add(cboIce);
            Controls.Add(cboSugar);
            Controls.Add(lblTotal);
            Controls.Add(btnCalc);
            Controls.Add(chkPudding);
            Controls.Add(chkCoconut);
            Controls.Add(chkPearl);
            Controls.Add(rdoLarge);
            Controls.Add(rdoMedium);
            Name = "Form1";
            Text = "飲料";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoMedium;
        private RadioButton rdoLarge;
        private CheckBox chkPearl;
        private CheckBox chkCoconut;
        private CheckBox chkPudding;
        private Button btnCalc;
        private Label lblTotal;
        private ComboBox cboSugar;
        private ComboBox cboIce;
        private CheckBox chktofu;
        private ComboBox cboTea;
    }
}
