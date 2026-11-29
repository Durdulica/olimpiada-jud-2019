using System.Windows.Forms;

namespace olimpiada_jud_2019
{
    public partial class AfiseazaCarte : Form
    {
        int id_carte;
        public AfiseazaCarte(int id_carte)
        {
            InitializeComponent();
            this.id_carte = id_carte;
        }

        private void AfiseazaCarte_Load(object sender, System.EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) 
            {
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void AfiseazaCarte_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }        
    }
}
