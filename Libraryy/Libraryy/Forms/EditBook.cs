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
    public partial class EditBook : Form
    {
        public EditBook()
        {
            InitializeComponent();
        }

        AllBooks allBooks = new AllBooks();
        SqlConnection conn = new SqlConnection("Data Source=Serdar;Initial Catalog=LibraryApp;Integrated Security=True");
        DataSet daset = new DataSet();

        private void btnMainPagefromEdit_Click(object sender, EventArgs e)
        {
            MainPage mainPage = new MainPage();
            this.Hide();
            mainPage.Show();
        }

        private void btnBackEditBook_Click(object sender, EventArgs e)
        {
            AllBooks allBooks = new AllBooks();
            this.Hide();
            allBooks.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void EditBook_Load(object sender, EventArgs e)
        {
            allBooks.GetAllBooks();
        }
    }
}
