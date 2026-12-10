namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int[] t= new int[7] {0,0,0,0,0,0,0};
            string[] m = new string[] { "一千元鈔票", "五百元鈔票", "一百元鈔票", "五十元銅板", "十元銅板", "五元銅板", "一元銅板" };
            string msg = $"總金額:{textBox1.Text}元\n";
            int sum;
            sum = Convert.ToInt32(textBox2.Text) - Convert.ToInt32(textBox1.Text);
            msg += $"應找零:{sum.ToString()}元\n";
            for (int i = sum; i > 999; i -= 1000)
                t[0]++;
            for (int i = sum % 1000; i > 499; i -= 500)
                t[1]++;
            for (int i = sum % 500; i > 99; i -= 100)
                t[2]++;
            for (int i = sum % 100; i > 49; i -= 50)
                t[3]++;
            for (int i = sum % 50; i > 9; i -= 10)
                t[4]++;
            for (int i = sum % 10; i > 4; i -= 5)
                t[5]++;
            for (int i = sum % 5; i > 0; i--)
                t[6]++;
            for (int i = 0; i < 7; i++)
            {
                msg += $"{m[i]}:{t[i]}個\n";
            }
            MessageBox.Show(msg, "找零統計");
        }
    }
}
