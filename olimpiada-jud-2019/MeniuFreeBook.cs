using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace olimpiada_jud_2019
{
    public partial class MeniuFreeBook : Form
    {
        List<Utilizator> utilizatori;
        List<Carte> carti;
        List<Imprumut> imprumuturi;
        List<Imprumut> impUser;
        Utilizator utilizator;
        int cartiImp = 0;
        private bool seReincarca = false;

        public MeniuFreeBook(Utilizator utilizator, List<Utilizator> utilizatori, List<Carte> carti, List<Imprumut> imprumuturi)
        {
            InitializeComponent();

            this.utilizatori = utilizatori;
            this.carti = carti;
            this.imprumuturi = imprumuturi;
            this.utilizator = utilizator;
            impUser = imprumuturi.Where(x => x.email == utilizator.email).ToList();
        }

        private void MeniuFreeBook_Load(object sender, EventArgs e)
        {
            lblEmail.Text = "Email utilizator: " + utilizator.email;
            IncarcaColoaneImprumutate();
            IncarcaColoaneDisponibile();
            IncarcaColoaneStatistici();

            ReincarcaTablelImprumutate();
            ReincarcaTabelDisponibile();
            ReincarcaTabelStatistici();
        }

        public void IncarcaColoaneImprumutate()
        {
            dgvImprumut.Columns.Clear();
            dgvImprumut.Columns.Add("index", "Index");
            dgvImprumut.Columns.Add("titlu", "Titlu");
            dgvImprumut.Columns.Add("autor", "Autor");
            dgvImprumut.Columns.Add("dataImp", "Data imprumut");
            dgvImprumut.Columns.Add("dataDisp", "Data disponibilitate");

            dgvImprumut.Columns["titlu"].FillWeight = 300;
            foreach(DataGridViewColumn col in dgvImprumut.Columns)
            {
                col.ReadOnly = true;
            }
        }

        public void IncarcaColoaneDisponibile()
        {
            dgvDisponibile.Columns.Clear();
            int aux = dgvDisponibile.Columns.Add("titlu", "Titlu");
            dgvDisponibile.Columns[aux].Width = 200;
            aux = dgvDisponibile.Columns.Add("autor", "Autor");
            dgvDisponibile.Columns[aux].Width = 230;
            aux = dgvDisponibile.Columns.Add("gen", "Gen");
            dgvDisponibile.Columns[aux].Width = 200;

            DataGridViewButtonColumn col = new DataGridViewButtonColumn();
            col.HeaderText = "Imprumuta carte";
            col.Name = "button";
            col.FlatStyle = FlatStyle.Popup;
            dgvDisponibile.Columns.Add(col);

            foreach (DataGridViewColumn c in dgvDisponibile.Columns)
            {
                c.ReadOnly = true;
            }
        }

        public void IncarcaColoaneStatistici()
        {

        }

        public void ReincarcaTablelImprumutate()
        {
            seReincarca = true;
            dgvImprumut.Rows.Clear();
            int rand = 0;
            cartiImp = 0;
            impUser = imprumuturi.Where(x => x.email == utilizator.email).ToList();
            foreach (Imprumut imp in impUser)
            {
                DateTime dataImp = DateTime.Parse(imp.data_imprumut).AddDays(30);

                Carte carte = carti.FirstOrDefault(x => Guid.Equals(x.id_carte, imp.id_carte));
                rand = dgvImprumut.Rows.Add(rand + 1, carte.titlu, carte.autor, imp.data_imprumut, dataImp.ToString("MM/dd/yyyy"));
                
                if(DateTime.Compare(dataImp, DateTime.Today) <= 0)
                {
                    dgvImprumut.Rows[rand].DefaultCellStyle.BackColor = Color.Red;
                }
                else
                {
                    cartiImp++;
                    dgvImprumut.Rows[rand].DefaultCellStyle.BackColor = Color.Green;
                }
            }

            lblImprumuturi.Text = "Disponibilitate imprumuturi: " + cartiImp + "/3";
            prgImprumuturi.Maximum = 3;
            prgImprumuturi.Minimum = 0;
            prgImprumuturi.Value = cartiImp;
            seReincarca = false;
        }

        public void ReincarcaTabelDisponibile()
        {
            seReincarca = true;
            dgvDisponibile.Rows.Clear();
            List<Carte> car = carti.Where(x => impUser.FirstOrDefault(i => i.id_carte == x.id_carte) == null).ToList();
            
            foreach (Carte c in car) 
            {
                int rand = dgvDisponibile.Rows.Add(c.titlu, c.autor, c.gen);    
            }

            seReincarca = false;
        }

        public void ReincarcaTabelStatistici()
        {
            seReincarca = true;

            seReincarca = false;
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MeniuFreeBook_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        private void tabImprumutate_Enter(object sender, EventArgs e)
        {
            if (!seReincarca)
            {
                ReincarcaTablelImprumutate();
            }
        }

        private void dgvDisponibile_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                if(cartiImp >= 3)
                {
                    MessageBox.Show("Puteti imprumuta maxim 3 carti!", "Atentionare!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor == Color.Green)
                {
                    MessageBox.Show("Ati imprumutat deja aceasta carte!", "Atentionare!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.Green;
                imprumuturi.Add(new Imprumut(imprumuturi.Count, carti
                    .First(x => x.titlu == senderGrid.Rows[e.RowIndex].Cells[0].Value.ToString()).id_carte,
                    utilizator.email, DateTime.Now.ToString("MM/dd/yyyy")));
                MessageBox.Show("Carte imprumutata cu succes!", "Confirmare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cartiImp++;
            }
        }

        public void dgvImprumut_CellDoubleClick(object sender, DataGridViewCellEventArgs e) 
        {
            var senderGrid = (DataGridView)sender;

            if (e.RowIndex >= 0 && senderGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor == Color.Green)
            {
                AfiseazaCarte afiseaza = new AfiseazaCarte(carti
                        .First(x => x.titlu == senderGrid.Rows[e.RowIndex].Cells[1].Value.ToString()).id_carte);
                Hide();
                afiseaza.Show();
            }
            else if(e.RowIndex >= 0 && senderGrid.Rows[e.RowIndex].DefaultCellStyle.BackColor == Color.Red)
            {
                MessageBox.Show("Perioada imprumutului expirata!", "Avertizare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
