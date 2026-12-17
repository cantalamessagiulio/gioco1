using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rnd = new Random();
        int turno = 1;
        
        private void btn_dice_Click(object sender, EventArgs e)
        {
            int risultato = rnd.Next(1, 7);

            switch (risultato)
            {
                case 1:
                    pct_dice.Image = Properties.Resources.dice1;

                    break;

                case 2:
                    pct_dice.Image = Properties.Resources.dice2;

                    break;

                case 3:
                    pct_dice.Image = Properties.Resources.dice3;

                    break;

                case 4:
                    pct_dice.Image = Properties.Resources.dice4;

                    break;

                case 5:
                    pct_dice.Image = Properties.Resources.dice5;

                    break;

                case 6:
                    pct_dice.Image = Properties.Resources.dice6;

                    break;
            }
            lbl_risultato.Text = Convert.ToString(risultato);
            int passo = 45 * risultato;
            int nuovaX;
            int nuovaY;
            if(turno==1)
            {
                 nuovaY = pct_cavaliere.Top;
                 nuovaX = pct_cavaliere.Left + passo;
                if (nuovaX + pct_cavaliere.Width <= 754)
                {
                    pct_cavaliere.Left = nuovaX;
                
                }
                else
                {
                    pct_cavaliere.Left = 754;
                    nuovaY = nuovaY - passo;
                    pct_cavaliere.Top = nuovaY;
                }
            }
            else if(turno==2)
            {
                nuovaY = pct_cavaliere2.Top;
                 nuovaX = pct_cavaliere2.Left + passo;
                if (nuovaX + pct_cavaliere2.Width <= 742)
                {
                    pct_cavaliere2.Left = nuovaX;
                }
                else
                {
                    pct_cavaliere2.Left = 742;
                    nuovaY = nuovaY - passo;
                    pct_cavaliere2.Top = nuovaY;
                }

            }
         
        }

        private void btn_turno_Click(object sender, EventArgs e)
        {

            if (turno == 1)
            {
                turno = 2;
            }
            else
            {
                turno = 1;
            }
            lbl_turno.Text = "turno player " + Convert.ToString(turno);
        }

        

    }
    
}
