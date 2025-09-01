using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace games
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGame_Click(object sender, EventArgs e)
        {
            Games f = new Games();
            f.ShowDialog();
        }

        private void btnGenre_Click(object sender, EventArgs e)
        {
            Genre f = new Genre();
            f.ShowDialog();
        }

        private void btnDeveloper_Click(object sender, EventArgs e)
        {
            Developer f = new Developer();
            f.ShowDialog();
        }

        private void btnPublisher_Click(object sender, EventArgs e)
        {
            Publisher f = new Publisher();
            f.ShowDialog();
        }

        private void btnAge_Click(object sender, EventArgs e)
        {
            Age f = new Age();
            f.ShowDialog();
        }
    }
}
