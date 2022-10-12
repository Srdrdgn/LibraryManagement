using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Libraryy.Forms
{
    public partial class IssueBook : Form
    {
        public IssueBook()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection("Data Source=Serdar;Initial Catalog=LibraryApp;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            MainPage mainPage = new MainPage();
            this.Hide();
            mainPage.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand comm = new SqlCommand(" insert into BookDAL(title,pages,publicationDate,author,description,genre) values(@title,@pages,@publicationDate,@author,@description,@genre)", conn);
            comm.Parameters.AddWithValue("@title", txtTitle.Text);
            comm.Parameters.AddWithValue("@pages", txtPages.Text);
            comm.Parameters.AddWithValue("@publicationDate", dtPublicationDate.Text);
            comm.Parameters.AddWithValue("@author", txtAuthor.Text);
            comm.Parameters.AddWithValue("@description", rtxtDescription.Text);
            comm.Parameters.AddWithValue("@genre", txtGenre.Text);
            comm.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("The book has been issued successfully!");
        }

        private void IssueBook_Load(object sender, EventArgs e)
        {

        }
    }
}
