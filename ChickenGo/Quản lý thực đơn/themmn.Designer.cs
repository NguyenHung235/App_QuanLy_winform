
namespace ChickenGo
{
    partial class themmn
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
            this.dgvthemmn = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnlm = new System.Windows.Forms.Button();
            this.btnthem = new System.Windows.Forms.Button();
            this.txtgiatien = new System.Windows.Forms.TextBox();
            this.txttenmn = new System.Windows.Forms.TextBox();
            this.txtmamn = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvthemmn)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(295, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "THÊM MÓN ĂN";
            // 
            // dgvthemmn
            // 
            this.dgvthemmn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvthemmn.Location = new System.Drawing.Point(326, 88);
            this.dgvthemmn.Name = "dgvthemmn";
            this.dgvthemmn.RowHeadersWidth = 51;
            this.dgvthemmn.RowTemplate.Height = 24;
            this.dgvthemmn.Size = new System.Drawing.Size(462, 215);
            this.dgvthemmn.TabIndex = 1;
            this.dgvthemmn.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnlm);
            this.groupBox1.Controls.Add(this.btnthem);
            this.groupBox1.Controls.Add(this.txtgiatien);
            this.groupBox1.Controls.Add(this.txttenmn);
            this.groupBox1.Controls.Add(this.txtmamn);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(296, 215);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nhập thông tin";
            // 
            // btnlm
            // 
            this.btnlm.Location = new System.Drawing.Point(152, 148);
            this.btnlm.Name = "btnlm";
            this.btnlm.Size = new System.Drawing.Size(93, 37);
            this.btnlm.TabIndex = 8;
            this.btnlm.Text = "Làm mới";
            this.btnlm.UseVisualStyleBackColor = true;
            this.btnlm.Click += new System.EventHandler(this.btnlm_Click);
            // 
            // btnthem
            // 
            this.btnthem.Location = new System.Drawing.Point(41, 148);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(84, 37);
            this.btnthem.TabIndex = 3;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = true;
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            // 
            // txtgiatien
            // 
            this.txtgiatien.Location = new System.Drawing.Point(126, 102);
            this.txtgiatien.Name = "txtgiatien";
            this.txtgiatien.Size = new System.Drawing.Size(164, 27);
            this.txtgiatien.TabIndex = 7;
            // 
            // txttenmn
            // 
            this.txttenmn.Location = new System.Drawing.Point(126, 69);
            this.txttenmn.Name = "txttenmn";
            this.txttenmn.Size = new System.Drawing.Size(164, 27);
            this.txttenmn.TabIndex = 6;
            // 
            // txtmamn
            // 
            this.txtmamn.Location = new System.Drawing.Point(126, 36);
            this.txtmamn.Name = "txtmamn";
            this.txtmamn.Size = new System.Drawing.Size(164, 27);
            this.txtmamn.TabIndex = 3;
            this.txtmamn.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Giá tiền:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tên món ăn:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Mã món ăn:";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(264, 342);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(295, 34);
            this.button3.TabIndex = 3;
            this.button3.Text = "Thoát";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // themmn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 414);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvthemmn);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(840, 461);
            this.MinimumSize = new System.Drawing.Size(840, 461);
            this.Name = "themmn";
            this.Text = "Thêm món ăn";
            this.Load += new System.EventHandler(this.themmn_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvthemmn)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvthemmn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtmamn;
        private System.Windows.Forms.Button btnlm;
        private System.Windows.Forms.Button btnthem;
        private System.Windows.Forms.TextBox txtgiatien;
        private System.Windows.Forms.TextBox txttenmn;
        private System.Windows.Forms.Button button3;
    }
}