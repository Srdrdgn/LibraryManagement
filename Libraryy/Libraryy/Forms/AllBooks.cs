using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Libraryy.Forms
{
    public partial class AllBooks : Form
    {
        public AllBooks()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=Serdar;Initial Catalog=LibraryApp;Integrated Security=True");
        DataSet daset = new DataSet();
        private void GetAllBooks()
        {
            conn.Open();
            SqlDataAdapter datap = new SqlDataAdapter(" select * from BookDAL", conn);
            datap.Fill(daset,"BookDAL");
            dataGridView1.DataSource = daset.Tables["BookDAL"];
            conn.Close();
        }
        private void AllBooks_Load(object sender, EventArgs e)
        {
            GetAllBooks();
        }

        private void btnBackAllBooks_Click(object sender, EventArgs e)
        {
            MainPage mainPage = new MainPage();
            this.Hide();
            mainPage.Show();
        }

        private void btnEditAllbooks_Click(object sender, EventArgs e)
        {
            EditBook editBook = new EditBook();
            this.Hide();
            editBook.Show();
        }
    }
}
