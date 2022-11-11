namespace Libraryy.Forms
{
    partial class EditBook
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnMainPagefromEdit = new System.Windows.Forms.Button();
            this.btnBackEditBook = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(126, 221);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1061, 263);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(731, 86);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(237, 62);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(456, 102);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(198, 31);
            this.textBox1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(301, 105);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "label1";
            // 
            // btnMainPagefromEdit
            // 
            this.btnMainPagefromEdit.Location = new System.Drawing.Point(1013, 609);
            this.btnMainPagefromEdit.Name = "btnMainPagefromEdit";
            this.btnMainPagefromEdit.Size = new System.Drawing.Size(227, 105);
            this.btnMainPagefromEdit.TabIndex = 4;
            this.btnMainPagefromEdit.Text = "MAIN PAGE";
            this.btnMainPagefromEdit.UseVisualStyleBackColor = true;
            this.btnMainPagefromEdit.Click += new System.EventHandler(this.btnMainPagefromEdit_Click);
            // 
            // btnBackEditBook
            // 
            this.btnBackEditBook.Location = new System.Drawing.Point(81, 612);
            this.btnBackEditBook.Name = "btnBackEditBook";
            this.btnBackEditBook.Size = new System.Drawing.Size(217, 99);
            this.btnBackEditBook.TabIndex = 5;
            this.btnBackEditBook.Text = "ALL BOOKS";
            this.btnBackEditBook.UseVisualStyleBackColor = true;
            this.btnBackEditBook.Click += new System.EventHandler(this.btnBackEditBook_Click);
            // 
            // EditBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1306, 775);
            this.Controls.Add(this.btnBackEditBook);
            this.Controls.Add(this.btnMainPagefromEdit);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "EditBook";
            this.Text = "EditBook";
            this.Load += new System.EventHandler(this.EditBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnMainPagefromEdit;
        private System.Windows.Forms.Button btnBackEditBook;
    }
}