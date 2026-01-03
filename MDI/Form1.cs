namespace MDI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 child = new Form4();
            child.MdiParent = this; 
            child.Show();
        }
    }
}
