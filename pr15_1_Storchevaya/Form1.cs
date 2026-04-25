using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace pr15_1_Storchevaya
{
    public partial class Form1 : Form
    {
        private AddressManager manager = new AddressManager();
        private int editIndex = -1; // режим добавления

        public Form1()
        {
            InitializeComponent();
            var dlg = new OpenFileDialog();
            dlg.Filter = "Текстовые файлы|*.txt";
            dlg.Title = "Выберите файл с адресами";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadFromFile(dlg.FileName);
            }
        }
        private void LoadFromFile(string path)
        {
            try
            {
                manager = new AddressManager();
                string[] lines = System.IO.File.ReadAllLines(path);

                foreach (string line in lines)
                {
                    string[] p = line.Split('|');
                    if (p.Length == 8)
                    {
                        PostalAddress a = new PostalAddress(p[0], p[1], p[2], p[3], p[4], p[5], p[6], p[7]);
                        manager.Add(a);
                    }
                }
                ClearFields();
                editIndex = -1;
                textBox9.Clear();
                UpdateList();
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки файла!");
            }
        }
        private void label4_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = listBox1.SelectedIndex;
            if (i < 0) return;

            editIndex = i;
            PostalAddress a = manager.Get(i);
            textBox1.Text = a.Full();
            textBox2.Text = a.Org;
            textBox3.Text = a.Street;
            textBox4.Text = a.Build;
            textBox5.Text = a.Office;
            textBox6.Text = a.City;
            textBox7.Text = a.Region;
            textBox8.Text = a.Index;
            textBox9.Text = a.Country;
        }
        private void UpdateList()
        {
            listBox1.Items.Clear();
            foreach (PostalAddress a in manager.All)
                listBox1.Items.Add(a.ToString());
        }

        private void ClearFields()
        {
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void добавитьАдресToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Введите организацию!");
                return;
            }
            foreach (PostalAddress addr in manager.All)
            {
                if (addr.Org.ToLower() == textBox2.Text.ToLower())
                {
                    MessageBox.Show("Такая организация уже есть в списке!");
                    return;
                }
            }
            PostalAddress a = new PostalAddress( textBox2.Text, textBox3.Text, textBox4.Text, textBox5.Text,
                           textBox6.Text, textBox7.Text, textBox8.Text, textBox9.Text );
            manager.Add(a);
            ClearFields();
            UpdateList();
        }

        private void изменитьАдресToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите адрес в списке!");
                return;
            }
            PostalAddress a = new PostalAddress( textBox2.Text, textBox3.Text, textBox4.Text, textBox5.Text,
                textBox6.Text, textBox7.Text, textBox8.Text, textBox9.Text);
            manager.Remove(editIndex);
            manager.Add(a);
            editIndex = -1;
            ClearFields();
            UpdateList();
        }

        private void удалитьАдресToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите адрес в списке!");
                return;
            }
            manager.Remove(listBox1.SelectedIndex);
            ClearFields();
            editIndex = -1;
            textBox9.Clear();
            UpdateList();
        }

        private void поискПоГородуToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            var cities = manager.All.Cast<PostalAddress>().Select(a => a.City).Distinct().ToList();
            if (cities.Count == 0)
            {
                MessageBox.Show("Нет адресов!");
                return;
            }
            textBox1.Clear();
            textBox1.Text = "Все адреса по городам:\r\n\r\n";

            foreach (string city in cities)
            {
                textBox1.Text +=  city + "\r\n";
                var addrs = manager.All.Cast<PostalAddress>()
                                       .Where(a => a.City == city)
                                       .ToList();
                foreach (var a in addrs)
                    textBox1.Text += a.Full() + "\r\n";
                textBox1.Text += "\r\n";
            }
        }

        private void сортировкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var results = manager.All.Cast<PostalAddress>().OrderBy(a => a.City).ToList();
            textBox1.Clear();
            textBox1.Text = "Сортировка по городу:\r\n\r\n";
            foreach (var a in results)
                textBox1.Text += a.Full() + "\r\n\r\n";
        }

        private void загрузитьИзФайлаToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Текстовые файлы|*.txt";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadFromFile(dlg.FileName);
            }
        }

        private void сохранитьВФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.Filter = "Текстовые файлы|*.txt";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var lines = new List<string>();
                foreach (PostalAddress a in manager.All)
                {
                    string line = a.Org + "|" + a.Street + "|" + a.Build + "|" +
                                 a.Office + "|" + a.City + "|" + a.Region + "|" +
                                 a.Index + "|" + a.Country;
                    lines.Add(line);
                }
                System.IO.File.WriteAllLines(dlg.FileName, lines);
                MessageBox.Show("Сохранено: " + lines.Count + " адресов");
            }
        }
    }
}