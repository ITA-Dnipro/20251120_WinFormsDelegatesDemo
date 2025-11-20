namespace _20251120_WinFormsDelegatesDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowMessage_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hello!");
        }

        private void btnShow2Message_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Second message!");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            lblMouseCoordinate.Text = $"({e.X}, {e.Y})";
        }

        private void btnAddDoubleMessage_Click(object sender, EventArgs e)
        {
            btnShowMessage.Click += btnShow2Message_Click;
        }
    }
}
