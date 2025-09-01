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
    public partial class Genre : Form
    {
        public Genre()
        {
            InitializeComponent();
        }

        private void жанрBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.жанрBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.ігриDataSet);

        }

        private void Genre_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "ігриDataSet.Жанр". При необходимости она может быть перемещена или удалена.
            this.жанрTableAdapter.Fill(this.ігриDataSet.Жанр);

        }
    }
}
