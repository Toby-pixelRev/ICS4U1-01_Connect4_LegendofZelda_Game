using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ICS4U1_01_Connect4_ZeldaGame
{
    public partial class BreathOfTheWild_Connect4_Intro : Form
    {
        public BreathOfTheWild_Connect4_Intro()
        {
            InitializeComponent();
        }


        private void StartGame_Button_Click(object sender, EventArgs e)
        {
            BreathOfTheWild_Connect4_MainGame F4 = new BreathOfTheWild_Connect4_MainGame();
            F4.Show();
            this.Hide();
        }

        private void HowToPlay_Button_Click(object sender, EventArgs e)
        {
            BreathOfTheWild_Connect4_HowToPlay F3 = new BreathOfTheWild_Connect4_HowToPlay();
            F3.Show();
            this.Hide();
        }

        private void Controls_Button_Click(object sender, EventArgs e)
        {
            BreathOfTheWild_Connect4_Controls F2 = new BreathOfTheWild_Connect4_Controls();
            F2.Show();
            this.Hide();
        }
    }
}
