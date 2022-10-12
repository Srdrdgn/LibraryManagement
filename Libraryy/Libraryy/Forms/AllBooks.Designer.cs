namespace Libraryy.Forms
{
    partial class AllBooks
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
            this.btnBackAllBooks = new System.Windows.Forms.Button();
            this.btnEditAllbooks = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(146, 91);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1136, 450);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnBackAllBooks
            // 
            this.btnBackAllBooks.Location = new System.Drawing.Point(70, 630);
            this.btnBackAllBooks.Name = "btnBackAllBooks";
            this.btnBackAllBooks.Size = new System.Drawing.Size(247, 101);
            this.btnBackAllBooks.TabIndex = 1;
            this.btnBackAllBooks.Text = "Back";
            this.btnBackAllBooks.UseVisualStyleBackColor = true;
            this.btnBackAllBooks.Click += new System.EventHandler(this.btnBackAllBooks_Click);
            // 
            // btnEditAllbooks
            // 
            this.btnEditAllbooks.Location = new System.Drawing.Point(1112, 630);
            this.btnEditAllbooks.Name = "btnEditAllbooks";
            this.btnEditAllbooks.Size = new System.Drawing.Size(247, 101);
            this.btnEditAllbooks.TabIndex = 2;
            this.btnEditAllbooks.Text = "Edit a Book";
            this.btnEditAllbooks.UseVisualStyleBackColor = true;
            this.btnEditAllbooks.Click += new System.EventHandler(this.btnEditAllbooks_Click);
            // 
            // AllBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1416, 783);
            this.Controls.Add(this.btnEditAllbooks);
            this.Controls.Add(this.btnBackAllBooks);
            this.Controls.Add(this.dataGridView1);
            this.Name = "AllBooks";
            this.Text = "AllBooks";
            this.Load += new System.EventHandler(this.AllBooks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnBackAllBooks;
        private System.Windows.Forms.Button btnEditAllbooks;
    }
}