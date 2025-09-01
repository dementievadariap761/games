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
    public partial class Publisher : Form
    {
        public Publisher()
        {
            InitializeComponent();
        }

        private void видавціBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.видавціBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.ігриDataSet);

        }

        private void Publisher_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "ігриDataSet.Видавці". При необходимости она может быть перемещена или удалена.
            this.видавціTableAdapter.Fill(this.ігриDataSet.Видавці);

        }
    }
}
