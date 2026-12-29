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

            int[] casellax2 = new int[] {247,292,337,382,427,472,517,562,607,652,697,742,742,742,742,742,742,742,742,697,652,607,562,517,472,427,382,337,292,247,247,247,247,247,247,292,337,382,427,472,517,562,607,607,607,607};
            int[] casellay2 = new int[] {387,387,387,387,387,387,387,387,387,387,387,387,342,297,252,207,162,117,72,72,72,72,72,72,72,72,72,72,72,117,162,207,252,297,297,297,297,297,297,297,297,297,297,252,207,162};
            int[] casellax1 = new int[] {263,308,353,398,443,488,533,578,623,668,713,758,758,758,758,758,758,758,758,713,668,623,578,533,488,443,398,353,308,263,263,263,263,263,263,308,353,398,443,488,533,578,623,623,623,623};
            int[] casellay1 = new int[] {403,403,403,403,403,403,403,403,403,403,403,403,358,313,268,223,178,133,88,88,88,88,88,88,88,88,88,88,88,133,178,223,268,313,313,313,313,313,313,313,313,313,313,268,223,178};
            lbl_risultato.Text = Convert.ToString(risultato);
            int nuovaX;
            int nuovaY;
            ;
            if(turno==1)
            {
                casella1 = casella1 + risultato;
                if (casella1 < 47)
                {
                    nuovaX = casellax1[casella1];
                    nuovaY = casellay1[casella1];
                }
                else
                {
                    casella1 = 46;
                    nuovaX = casellax1[casella1];
                    nuovaY = casellay1[casella1];
                }

                pct_cavaliere1.Left = nuovaX;
                pct_cavaliere1.Top = nuovaY;
            }
            else if(turno==2)
            {
                casella2 = casella2 + risultato;
                if (casella2 < 47)
                {
                    nuovaX = casellax2[casella2];
                    nuovaY = casellay2[casella2];
                }
                else
                {
                    casella2 = 46;
                    nuovaX = casellax2[casella2];
                    nuovaY = casellay2[casella2];
                }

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
