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
    public partial class HRDepartament : Form
    {
        Database database = new Database();
        string fio="", staffPost="",idItem = "";
        public HRDepartament()
        {
            InitializeComponent();
        }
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
                    dataGridView1.Rows[n].Cells[0].Value = reader[0].ToString();
                    dataGridView1.Rows[n].Cells[1].Value = reader[1].ToString();
                    dataGridView1.Rows[n].Cells[2].Value = reader[7].ToString();
                }
            }
            database.closeDb();
        }
        void GetDatas() {
           fio = textBox1.Text;
           staffPost = textBox2.Text;

        }

        void InsertData()
        {
            database.openDb();
            try
            {
                string query = "INSERT INTO staffSalary ('fullname','post','workPrice','bonus','salary','insurance','ndfl') VALUES ('" + fio + "','" + staffPost + "',0,0,0,0,0)";
                SQLiteCommand cmd = new SQLiteCommand(query, database.con);
                cmd.ExecuteNonQuery();
                ClearData();
                database.closeDb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearData()
        {
            fio = ""; staffPost = "";
            textBox1.Text = fio;textBox2.Text = staffPost;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GetDatas();
            InsertData();
            ClearData();
            ShowTable();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            try
            {
                idItem = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                PasteData();
            }
            catch { }
        }
        void UpdateData()
        {
            database.openDb();
            try
            {
                GetDatas();
                string query = "UPDATE staffSalary SET fullname= '" + fio + "',post = '" + staffPost + "'WHERE id ='" + idItem + "'";
                SQLiteCommand cmd = new SQLiteCommand(query, database.con);
                cmd.ExecuteNonQuery();
                ClearData();
                database.closeDb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            idItem = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (idItem != "")
            {
                DialogResult dialogResult = MessageBox.Show("Вы уверены в обновлении данного элемента?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    UpdateData();
                    ShowTable();
                }
            }
            else { MessageBox.Show("Не выбран элемент для обновления"); }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (idItem != "")
            {
                DialogResult dialogResult = MessageBox.Show("Вы уверены в удалении данного элемента?", "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    DeleteData();
                    ShowTable();
                }
            }
            else { MessageBox.Show("Не выбран элемент для удаления"); }
        }

        private void DeleteData()
        {
            database.openDb();
            try
            {
                string query = "DELETE FROM staffSalary WHERE id ='" + idItem + "'";
                SQLiteCommand cmd = new SQLiteCommand(query, database.con);
                cmd.ExecuteNonQuery();
                database.closeDb();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            idItem = "";
            ClearData();
        }

        private void PasteData()
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void HRDepartament_Load(object sender, EventArgs e)
        {
            ShowTable();
        }
    }
}
