using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            DbManager.Instance.Connect();
            MessageBox.Show("Підключення");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fileName = "example_document.txt";
            string content = "Документ створено " + DateTime.Now.ToString();
            DocumentSaver.Instance.SaveDocument(fileName, content);
            MessageBox.Show("Документ збережено!");
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            Logger.Instance.Log("Користувач натиснув кнопку 'Додати запис у лог'.");
            MessageBox.Show("Подію додано до логів.");
        }

        private void btnShowLog_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = Logger.Instance.ReadAll();
            if (string.IsNullOrEmpty(richTextBox1.Text))
                richTextBox1.Text = "Файл логів порожній або ще не створено.";
        }
    }
}
