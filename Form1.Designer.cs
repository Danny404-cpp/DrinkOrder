namespace DrinkOrder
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
            groupBox1 = new GroupBox();
            rdoLarge = new RadioButton();
            rdoMedium = new RadioButton();
            groupBox2 = new GroupBox();
            chkDouhua = new CheckBox();
            chkPudding = new CheckBox();
            chkCoconut = new CheckBox();
            chkPearl = new CheckBox();
            btnCalc = new Button();
            lblTotal = new Label();
            btnAdd = new Button();
            groupBox3 = new GroupBox();
            btnRemove = new Button();
            lstCart = new ListBox();
            lblCartTotal = new Label();
            groupBox4 = new GroupBox();
            lblChange = new Label();
            btnPay = new Button();
            txtPay = new TextBox();
            label1 = new Label();
            btnNewOrder = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoLarge);
            groupBox1.Controls.Add(rdoMedium);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 77);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "杯型";
            // 
            // rdoLarge
            // 
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(15, 47);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(66, 19);
            rdoLarge.TabIndex = 1;
            rdoLarge.TabStop = true;
            rdoLarge.Text = "大杯 50";
            rdoLarge.UseVisualStyleBackColor = true;
            rdoLarge.CheckedChanged += rdoLarge_CheckedChanged;
            // 
            // rdoMedium
            // 
            rdoMedium.AutoSize = true;
            rdoMedium.Location = new Point(15, 22);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(66, 19);
            rdoMedium.TabIndex = 0;
            rdoMedium.TabStop = true;
            rdoMedium.Text = "中杯 40";
            rdoMedium.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkDouhua);
            groupBox2.Controls.Add(chkPudding);
            groupBox2.Controls.Add(chkCoconut);
            groupBox2.Controls.Add(chkPearl);
            groupBox2.Location = new Point(12, 84);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 126);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "加料";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // chkDouhua
            // 
            chkDouhua.AutoSize = true;
            chkDouhua.Location = new Point(5, 97);
            chkDouhua.Name = "chkDouhua";
            chkDouhua.Size = new Size(76, 19);
            chkDouhua.TabIndex = 3;
            chkDouhua.Text = "豆花 +15";
            chkDouhua.UseVisualStyleBackColor = true;
            // 
            // chkPudding
            // 
            chkPudding.AutoSize = true;
            chkPudding.Location = new Point(5, 72);
            chkPudding.Name = "chkPudding";
            chkPudding.Size = new Size(76, 19);
            chkPudding.TabIndex = 2;
            chkPudding.Text = "布丁 +15";
            chkPudding.UseVisualStyleBackColor = true;
            // 
            // chkCoconut
            // 
            chkCoconut.AutoSize = true;
            chkCoconut.Location = new Point(5, 47);
            chkCoconut.Name = "chkCoconut";
            chkCoconut.Size = new Size(76, 19);
            chkCoconut.TabIndex = 1;
            chkCoconut.Text = "椰果 +10";
            chkCoconut.UseVisualStyleBackColor = true;
            // 
            // chkPearl
            // 
            chkPearl.AutoSize = true;
            chkPearl.Location = new Point(5, 22);
            chkPearl.Name = "chkPearl";
            chkPearl.Size = new Size(76, 19);
            chkPearl.TabIndex = 0;
            chkPearl.Text = "珍珠 +10";
            chkPearl.UseVisualStyleBackColor = true;
            chkPearl.CheckedChanged += chkPearl_CheckedChanged;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(12, 216);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(81, 23);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(122, 220);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(65, 15);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "總價：0 元";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 262);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(200, 23);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "加入購物車";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnRemove);
            groupBox3.Controls.Add(lstCart);
            groupBox3.Location = new Point(237, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(307, 181);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "購物車";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(24, 137);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(75, 23);
            btnRemove.TabIndex = 1;
            btnRemove.Text = "刪除選取";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lstCart
            // 
            lstCart.FormattingEnabled = true;
            lstCart.Location = new Point(24, 22);
            lstCart.Name = "lstCart";
            lstCart.Size = new Size(245, 94);
            lstCart.TabIndex = 0;
            // 
            // lblCartTotal
            // 
            lblCartTotal.AutoSize = true;
            lblCartTotal.Location = new Point(237, 220);
            lblCartTotal.Name = "lblCartTotal";
            lblCartTotal.Size = new Size(101, 15);
            lblCartTotal.TabIndex = 6;
            lblCartTotal.Text = "購物車合計：0 元";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnNewOrder);
            groupBox4.Controls.Add(lblChange);
            groupBox4.Controls.Add(btnPay);
            groupBox4.Controls.Add(txtPay);
            groupBox4.Controls.Add(label1);
            groupBox4.Location = new Point(242, 262);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(302, 85);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "付款";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(0, 53);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(62, 15);
            lblChange.TabIndex = 3;
            lblChange.Text = "找零：0元";
            lblChange.Click += lblChange_Click;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(189, 24);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(75, 23);
            btnPay.TabIndex = 2;
            btnPay.Text = "結帳";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // txtPay
            // 
            txtPay.Location = new Point(73, 24);
            txtPay.Name = "txtPay";
            txtPay.Size = new Size(100, 23);
            txtPay.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 27);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 0;
            label1.Text = "付款金額：";
            // 
            // btnNewOrder
            // 
            btnNewOrder.Location = new Point(189, 53);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(75, 23);
            btnNewOrder.TabIndex = 4;
            btnNewOrder.Text = "結束訂單";
            btnNewOrder.UseVisualStyleBackColor = true;
            btnNewOrder.Click += btnNewOrder_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 381);
            Controls.Add(groupBox4);
            Controls.Add(lblCartTotal);
            Controls.Add(groupBox3);
            Controls.Add(btnAdd);
            Controls.Add(lblTotal);
            Controls.Add(btnCalc);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private RadioButton rdoLarge;
        private RadioButton rdoMedium;
        private Button btnCalc;
        private CheckBox chkPudding;
        private CheckBox chkCoconut;
        private CheckBox chkPearl;
        private Label lblTotal;
        private Button btnAdd;
        private GroupBox groupBox3;
        private ListBox lstCart;
        private Button btnRemove;
        private Label lblCartTotal;
        private GroupBox groupBox4;
        private Label label1;
        private Label lblChange;
        private Button btnPay;
        private TextBox txtPay;
        private CheckBox chkDouhua;
        private Button btnNewOrder;
    }
}
