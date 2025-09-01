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
    public partial class Age : Form
    {
        public Age()
        {
            InitializeComponent();
        }

        private void вікові_категоріїBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.вікові_категоріїBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.ігриDataSet);

        }

        private void Age_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "ігриDataSet.Вікові_категорії". При необходимости она может быть перемещена или удалена.
            this.вікові_категоріїTableAdapter.Fill(this.ігриDataSet.Вікові_категорії);

        }
    }
}
