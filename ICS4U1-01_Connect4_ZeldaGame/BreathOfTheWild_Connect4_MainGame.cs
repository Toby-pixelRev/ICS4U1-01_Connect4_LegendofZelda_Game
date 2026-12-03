using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace ICS4U1_01_Connect4_ZeldaGame
{
    public partial class BreathOfTheWild_Connect4_MainGame : Form
    {
        //SoundPlayer SuperMarioOdyssey_MainMusic = new SoundPlayer(Properties.Resources.Lake_Lamode_1__Lake_Kingdom____Super_Mario_Odyssey_Soundtrack);
        //SoundPlayer Ultimate_Winner_Music = new SoundPlayer(Properties.Resources.YOU_GOT_A_MOON__2);
        //SoundPlayer CatsGame_Music = new SoundPlayer(Properties.Resources.super_mario_world_death_player_down_sfx_7091636224390970818);
        //SoundPlayer Switch_Turns_Music = new SoundPlayer(Properties.Resources.Mario_Coin_Sound___Sound_Effect_HD);
        int[,] connect4board =
        {
            {0,0,0,0,0,0}, //column 1 indexes (0,0) to (0,6)
            {0,0,0,0,0,0}, //column 2 indexes (1,0) to (1,6)
            {0,0,0,0,0,0}, //column 3 indexes (2,0) to (2,6)
            {0,0,0,0,0,0}, //column 4 indexes (3,0) to (3,6)
            {0,0,0,0,0,0}, //column 5 indexes (4,0) to (4,6)
            {0,0,0,0,0,0}, //column 5 indexes (5,0) to (5,6)
            {0,0,0,0,0,0}, //column 5 indexes (6,0) to (6,6)
        };
        string turn = "player1";
        int clicks = 0;
        public BreathOfTheWild_Connect4_MainGame()
        {
            InitializeComponent();
        }

        private void Connect4Spot_Enter(object sender, EventArgs e)
        {
            PictureBox HoverOverConnect4Spot = (PictureBox)sender; //whatever connect 4 spot the user decides to hover over
            switch (turn)
            {
                case "player1":
                    HoverOverConnect4Spot.BackColor = Color.Crimson;
                    break;
                case "player2":
                    HoverOverConnect4Spot.BackColor = Color.AliceBlue;
                    break;
            }
        }
        private void FindConnect4Winner()
        {
            //FIND THE WINNER OF THE ZELDA CONNECT 4 GAME

            //finding the winner of the connect 4 vertically
            string vstring = "";
            for (int columnspot = 0; columnspot < 7; columnspot++)
            {
                for (int rspot = 0; rspot < 6; rspot++)
                {
                    vstring = vstring + connect4board[columnspot, rspot];
                }
                vstring = vstring + "--";
            }

            //finding the winner of the connect 4 horizontally
            string hstring = "";
            for (int rspot = 0; rspot < 6; rspot++)
            {
                for (int columnspot = 0; columnspot < 7; columnspot++)
                {
                    hstring = hstring + connect4board[columnspot,rspot];
                }
                hstring = hstring + "--";
            }

            //If Player 1 Wins The Game {vertical,horizontal,diagonal}
            switch (vstring + "-" + hstring)
            {
                case "1111":
                    DialogResult dialogResult = MessageBox.Show("Player 1 wins the game!!! Congratulations!!!");
                    break;
            }

            //If Player 2 Wins The game {vertical,horizontal,diagonal}
            switch (vstring + "-" + hstring)
            {
                case "2222":
                    DialogResult dialogResult = MessageBox.Show("Player 2 wins the game!!! Congratulations!!!");
                    break;
            }


            //diagonals
            string [] diagonal = new string[12];
            diagonal[0] = connect4board[0,3].ToString() + connect4board[1,2] + connect4board[2,1] + connect4board[3,0];
            diagonal[1] = connect4board[0,4].ToString() + connect4board[1,3] + connect4board[2,2] +connect4board[3,1] + connect4board[4,0];
            diagonal[2] = connect4board[0,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[3] = connect4board[6,3].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[4] = connect4board[6,4].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[5] = connect4board[6,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[6] = connect4board[1,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[7] = connect4board[2,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[8] = connect4board[3,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[9] = connect4board[5,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[10] = connect4board[4,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            diagonal[11] = connect4board[3,5].ToString() + connect4board[1,2] + connect4board[2,1] +connect4board[3,0];
            foreach (string line in diagonal)
            {

                if(line.Contains("1111"))
                {

                }
            }
        }
        private void Connect4Spot_Leave(object sender, EventArgs e)
        {
            PictureBox HoverOverConnect4Spot = (PictureBox)sender; //whatever connect 4 spot the user decides to leave
            HoverOverConnect4Spot.BackColor = Color.DarkGray;
        }

        private void Connect4_Places6_Click(object sender, EventArgs e)
        {
            PictureBox ClickOnConnect4Spot = (PictureBox)sender; //whatever connect 4 spot the user decides to click
            char[] spot_name = ClickOnConnect4Spot.Name.ToCharArray(); //break the name of the connect 4 spot spot into an array

            //get the integer from the tic tac toe spot name

            int num_in_spot_name = int.Parse(spot_name[2].ToString()); //gets element 2 and 3 (the spot in the array)
            int dropspot = blankCheck(num_in_spot_name);
            int rowspot = dropspot - 1;
            if (rowspot > (-1))
            {
                switch (turn)
                {
                    case "player1":
                        this.Controls["s" + num_in_spot_name + rowspot].BackColor = Color.Crimson;
                        connect4board[num_in_spot_name, rowspot] = 1;
                        turn = "player2";
                        DialogResult dialogResult = MessageBox.Show("Alright, it's Player 2's turn now.");
                        break;
                    case "player2":
                        this.Controls["s" + num_in_spot_name + rowspot].BackColor = Color.AliceBlue;
                        connect4board[num_in_spot_name, rowspot] = 2;
                        turn = "player1";
                        MessageBox.Show("Alright, it's Player 1's turn now.");
                        break;
                }
                //FindConnect4Winner();

                if (clicks == 42)
                {
                    DialogResult dialogResult = MessageBox.Show("Oh- Oh wow- Um... It's a tie I- Uh- RESTART THE DANG GAME, PRONTO!!!! WHAT'S TAKING SO LONG, DID YOU GUYS NOT LEARN FROM THE SUPER MARIO ODYSSEY TIC TAC TOE GAME??? HURRY THE HECK UP AND RESTART. THE. DANG. FRICKIN'. GAME!!!!!");
                    Application.Restart();
                }
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show("Sorry this column is filled. Please try a different column this time around.");
            }
        }

        private int blankCheck (int column)
        {
            //goes through the multi-dimensional array, counting blanks, so it knows where to put the connect 4 token.
            int blanks = 0;
            for(int i = 0; i < 6; i++)
            {
                if(connect4board[column,i] == 0)
                {
                    //increases number of blanks spaces
                    blanks++;
                }
            }
            return blanks;
        }

        private void BreathOfTheWild_Connect4_MainGame_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FindConnect4Winner();
        }
    }
}
