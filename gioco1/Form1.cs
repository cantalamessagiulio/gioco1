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
        int casella1 = 0;
        int casella2 = 0;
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

            int[] casellax2 = new int[] {247,292,337,382,427,472,517,562,607,652,697,742,742,742,742,742,742,742,742,697,652,607,562,517,472,427,382,337,292,247};
            int[] casellay2 = new int[] {387,387,387,387,387,387,387,387,387,387,387,387,302,257,212,167,122,77,77,77,77,77,77,77,77,77,77,77,77};
            
            lbl_risultato.Text = Convert.ToString(risultato);
            int passo = 45 * risultato;
            int nuovaX;
            int nuovaY;
            ;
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
                casella2 = casella2 + risultato;
                nuovaX = casellax2[casella2];
                nuovaY = casellay2[casella2];
                pct_cavaliere2.Left = nuovaX;
                pct_cavaliere2.Top = nuovaY;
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
