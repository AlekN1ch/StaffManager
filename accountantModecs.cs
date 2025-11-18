using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StaffManager
{
    public partial class accountantModecs : Form
    {
        Database database = new Database();
        string idItem = "";
        float workPriceF = 0, ndflF = 0, bonusF = 0, salaryF = 0,insuranceF=0;
        private void button2_Click(object sender, EventArgs e)
        {
            if (idItem != "")
            {
                DialogResult dialogResult = MessageBox.Show("Вы уверены в обновлении данного элемента?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    CalculateResults();
                    UpdateData();
                    ShowTable();
                }
            }
            else { MessageBox.Show("Не выбран элемент для обновления"); }
        }
        private void UpdateData()
        {
            database.openDb();
            try
            {
                string query = "UPDATE staffSalary SET workPrice= '" + workPriceF.ToString() + "',insurance ='" + insuranceF.ToString() + "',bonus = '" + bonusF.ToString() + "',ndfl = '" + ndflF.ToString() + "',salary = '" + salaryF.ToString() + "'WHERE id ='" + idItem + "'";
                SQLiteCommand cmd = new SQLiteCommand(query, database.con);
                cmd.ExecuteNonQuery();
                ClearData();
                database.closeDb();
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
            idItem = "";
        }

        private void ClearData()
        {
            workPriceF = 0; ndflF = 0; bonusF = 0; salaryF = 0; insuranceF = 0;
            textBox1.Text = workPriceF.ToString();
            textBox2.Text = bonusF.ToString();
            label5.Text = "НЕ ВЫБРАН";
            label6.Text = "НЕ ВЫБРАН";
        }
        public accountantModecs()
        {InitializeComponent(); }
        void ShowTable()
        {
            string query = "SELECT * FROM staffSalary";
            SQLiteCommand cmd = new SQLiteCommand(query, database.con);
            database.openDb();
            SQLiteDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                dataGridView1.Rows.Clear();
                while (reader.Read())
                {
                    int n = dataGridView1.Rows.Add();
                    dataGridView1.Rows[n].Cells[0].Value = reader[1].ToString();
                    dataGridView1.Rows[n].Cells[1].Value = reader[7].ToString();
                    dataGridView1.Rows[n].Cells[2].Value = reader[2].ToString();
                    dataGridView1.Rows[n].Cells[3].Value = reader[3].ToString();
                    dataGridView1.Rows[n].Cells[4].Value = reader[4].ToString();
                    dataGridView1.Rows[n].Cells[5].Value = reader[5].ToString();
                    dataGridView1.Rows[n].Cells[6].Value = reader[6].ToString();
                    dataGridView1.Rows[n].Cells[7].Value = reader[0].ToString();
                }
            }
            database.closeDb();
        }
        private void accountantModecs_Load(object sender, EventArgs e)
        { ShowTable(); }
        private void dataGridView1_Click(object sender, EventArgs e)
        {
            try
            {
                idItem = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();
                PasteData();
            } catch { }
        }
        private void PasteData()
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            label5.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            label6.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
        }
        void CalculateResults() {
            try
            {
                workPriceF = float.Parse(textBox1.Text);
                bonusF = float.Parse(textBox2.Text);
            }catch { MessageBox.Show("В данные поля необходимо вводить числа"); }
            float workF = workPriceF - bonusF;
            ndflF = (workF / 100) * 13;
            insuranceF = (workPriceF / 100) * 30.2f;
            salaryF = workPriceF - ndflF - insuranceF;
        }
    }
}
