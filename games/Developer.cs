using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace games
{
    public partial class Developer : Form
    {
        public Developer()
        {
            InitializeComponent();
        }

        private void розробникиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.розробникиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.ігриDataSet);

        }

        private void Developer_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "ігриDataSet.Розробники". При необходимости она может быть перемещена или удалена.
            this.розробникиTableAdapter.Fill(this.ігриDataSet.Розробники);

        }

        private void First_Click(object sender, EventArgs e)
        {
            this.розробникиBindingSource.Position = 0;
        }

        private void btnPrior_Click(object sender, EventArgs e)
        {
            this.розробникиBindingSource.Position--;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.розробникиBindingSource.Position++;
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            this.розробникиBindingSource.Position = this.ігриDataSet.Розробники.Rows.Count;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            DataRow dr = this.ігриDataSet.Tables["Розробники"].NewRow();
            dr["Код"] = Convert.ToUInt16(textBox1.Text);
            dr["Назва"] = textBox2.Text;
            dr["Країна"] = textBox3.Text;
            this.ігриDataSet.Розробники.Rows.Add(dr);
        }

        private void bgnEdit_Click(object sender, EventArgs e)
        {
            DataRow dr = this.ігриDataSet.Розробники.Rows[this.розробникиBindingSource.Position];
            dr["Код"] = Convert.ToUInt16(textBox1.Text);
            dr["Назва"] = textBox2.Text;
            dr["Країна"] = textBox3.Text;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.розробникиBindingSource.CancelEdit();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.ігриDataSet.Розробники.Rows[this.розробникиBindingSource.Position].Delete();
        }
    }
}
