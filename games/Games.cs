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
    public partial class Games : Form
    {
        public Games()
        {
            InitializeComponent();
        }

        private void ігриBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ігриBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.ігриDataSet);

        }

        private void Games_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "ігриDataSet.Ігри". При необходимости она может быть перемещена или удалена.
            this.ігриTableAdapter.Fill(this.ігриDataSet.Ігри);

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            int code;
            int.TryParse(tbCode.Text, out code);

            DataRow row = this.ігриDataSet.Tables["Ігри"].Rows.Find(code);
            if (row != null)
            {
                tbFindName.Text = row[1].ToString();
                tbReiting.Text = row[5].ToString();
            }
            else
            {
                tbFindName.Text = string.Empty;
                tbReiting.Text = string.Empty;

                MessageBox.Show("No data");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = tbName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введіть назву");
                return;
            }
            DataRow[] foundRows = this.ігриDataSet.Tables["Ігри"].Select($"[Назва] = '{name.Replace("'", "''")}'");

            if (foundRows.Length > 0)
            {
                DataRow row = foundRows[0];

                textBox7.Text = row[6].ToString();
                textBox4.Text = row[5].ToString();
            }
            else
            {
                textBox7.Text = string.Empty;
                textBox4.Text = string.Empty;

                MessageBox.Show("Дані не знайдені");
            }
        }
    }
}
