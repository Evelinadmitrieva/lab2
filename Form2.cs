namespace Лабораторная_2
{
    public partial class Form2 : Form
    {
        // Ссылка на главное меню, чтобы вернуться на него
        private Form1 mainForm;

        public Form2(Form1 form)
        {
            InitializeComponent();
            mainForm = form;
        }

        // Кнопка "Добавить книгу"
        private void button1_Click(object sender, EventArgs e)
        {
            string nazvanie = textBox1.Text.Trim();

            if (nazvanie == "")
            {
                MessageBox.Show(
                    "Введите название книги!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            listBox1.Items.Add(nazvanie);
            textBox1.Clear();
            textBox1.Focus();
        }

        // Кнопка "Вернуться на главную"
        private void button2_Click(object sender, EventArgs e)
        {
            mainForm.Show();
            this.Close();
        }

        // Чтобы при закрытии крестиком тоже показывалось главное меню
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            mainForm.Show();
        }
    }
}
