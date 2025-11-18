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
    public partial class Autorization : Form
    {
        Database database = new Database();
        public int curentCheckIndex = 0;
        string login="", password="";
        List<string> listLoginsForHR = new List<string>();
        List<string> listLoginsForNumer = new List<string>();
        List<string> listLoginsForAdmins = new List<string>();
        List<string> listPassForHR = new List<string>();
        List<string> listPassForNumer = new List<string>();
        List<string> listPassForAdmins = new List<string>();
        List<string> listPass = new List<string>();
        List<string> listLogins = new List<string>();
        List<string> listLevels = new List<string>();
        public Autorization()
        {
            InitializeComponent();
        }
        private void Autorization_Load(object sender, EventArgs e)
        {
            ClearPlace();
            LoadLoginData();
            LoadPasswordData();
            LoadLevelsData();
            SorterData();
        }
        void SorterData() {
            for (int i = 0; i < listLevels.Count; i++) {
                switch (listLevels[i]) {
                    case "1":
                        listLoginsForAdmins.Add(listLogins[i]);
                        listPassForAdmins.Add(listPass[i]);
                        break;
                    case "2":
                        listLoginsForNumer.Add(listLogins[i]);
                        listPassForNumer.Add(listPass[i]);
                        break;
                    case "3":
                        listLoginsForHR.Add(listLogins[i]);
                        listPassForHR.Add(listPass[i]);
                        break;
                }
            }
        }
        void LoadPasswordData() {
            string query = "SELECT password FROM autorization ORDER BY id";
            SQLiteCommand cmd = new SQLiteCommand(query, database.con);
            database.openDb();
            SQLiteDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    try
                    {
                        listPass.Add(reader[0].ToString());
                    }
                    catch { }
                }
            }
        }
        void LoadLoginData() {
            string query = "SELECT login FROM autorization ORDER BY id";
            SQLiteCommand cmd = new SQLiteCommand(query, database.con);
            database.openDb();
            SQLiteDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    try
                    {
                        listLogins.Add(reader[0].ToString());
                    }
                    catch { }
                }
            }
            }
        void LoadLevelsData()
        {
            string query = "SELECT level FROM autorization ORDER BY id";
            SQLiteCommand cmd = new SQLiteCommand(query, database.con);
            database.openDb();
            SQLiteDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    try
                    {
                        listLevels.Add(reader[0].ToString());
                    }
                    catch { }
                }
            }
        }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        void GetDatas() {
            login = textBox1.Text;
            password = textBox2.Text;
        }
        void ClearPlace() {
            login = ""; password = "";
            textBox1.Text = login;
            textBox2.Text = password;
        }
        void SearchAnswer(List<string>strings1, List<string> strings2) {
            bool log = false;
            bool pass = false;
            foreach (string s in strings1) {
                if (s==login)
                {
                    log = true;
                    break;
                }
            }
            foreach (string s in strings2)
            {
                if (s == password)
                {
                    pass = true;
                    break;
                }
            }
            if (!log)
            {
                MessageBox.Show("Логин или пароль введены неверно...");
            }
            else if (log && !pass) { MessageBox.Show("Пароль не подходит..."); }
            else if (log && pass) { Portal(); }
        }
        void Portal() {
            switch (curentCheckIndex)
            {
                case 1:
                    AdminMode adminMode = new AdminMode();
                    adminMode.ShowDialog();
                    break;
                case 2:
                    accountantModecs accountant = new accountantModecs();
                    accountant.ShowDialog();
                    break;
                case 3:
                    HRDepartament hr = new HRDepartament();
                    hr.ShowDialog();
                    break;
            }
            curentCheckIndex = 0;
            ClearPlace();
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            GetDatas();
            if (login != "" && password != "") {
                switch (curentCheckIndex) {
                    case 1:
                        SearchAnswer(listLoginsForAdmins, listPassForAdmins);
                        break;
                    case 2:
                        SearchAnswer(listLoginsForNumer, listPassForNumer);
                        break;
                    case 3:
                        SearchAnswer(listLoginsForHR, listPassForHR);
                        break;
                }
            }
            else { MessageBox.Show("Не все поля заполнены"); }
        }
    }
}
