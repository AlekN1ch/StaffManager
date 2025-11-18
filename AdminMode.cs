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
    public partial class AdminMode : Form
    {
        Database database;
        string Ulogin, Upassword, Upass, idItem="";
        int Ulevel;
        public AdminMode()
        {
            InitializeComponent();
            database = new Database();
        }
        private void AdminMode_Load(object sender, EventArgs e)
        {
            ShowTable();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            CopyData();
            InsertData();
            ShowTable();
        }
        void ClearData()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            comboBox1.Text = "";
            Ulogin = textBox1.Text;
            Upassword = textBox2.Text;
            Upass = comboBox1.Text;
            Ulevel = 0;
        }
        void CopyData()
        {
            if (textBox1.Text != "" && textBox2.Text != "" && comboBox1.Text != "")
            {
                Ulogin = textBox1.Text;
                Upassword = textBox2.Text;
                Upass = comboBox1.Text;
                switch (Upass)
                {
                    case "Администратор":
                        Ulevel = 1;
                        break;
                    case "Бухгалтер":
                        Ulevel = 2;
                        break;
                    case "HR":
                        Ulevel = 3;
                        break;
                }
            }
            else { MessageBox.Show("Не во все поля введены значения"); }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            ShowTable();
        }
        void InsertData()
        {
            database.openDb();
            try
            {
                string query = "INSERT INTO autorization ('login','password','level') VALUES ('" + Ulogin + "','" + Upassword + "','" + Ulevel + "')";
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
        void ShowTable()
        {
            string query = "SELECT * FROM autorization";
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
                    dataGridView1.Rows[n].Cells[2].Value = reader[2].ToString();
                    dataGridView1.Rows[n].Cells[3].Value = reader[3].ToString();
                }
            }
            database.closeDb();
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
        private void dataGridView1_Click(object sender, EventArgs e)
        {
            try
            {
                idItem = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                PasteData();
            }
            catch { }
        }
        void PasteData() { 
            textBox1.Text= dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            string res = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            switch (res) {
                case "1":
                    comboBox1.Text = "Администратор";
                    break;
                case "2":
                    comboBox1.Text = "Бухгалтер";
                    break;
                case "3":
                    comboBox1.Text = "HR";
                    break;
            }
        }
        void UpdateData()
        {
            database.openDb();
            try
            {
                CopyData();
                string query = "UPDATE autorization SET login= '" + Ulogin + "',password = '" + Upassword + "',level ='" + Ulevel + "'WHERE id ='" + idItem + "'";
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
        void DeleteData()
        {
            database.openDb();
            try
            {
                string query = "DELETE FROM autorization WHERE id ='" + idItem + "'";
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
    }
}
