using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Save_the_eggs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            RestartGame();          // damit das Spiel direkt gestartet wird. weil von hier wird die App gestartet 
             

        }
        // Vareabeln
        bool goLeft, goRicht, goUp; // damit wird geprüft, ob der Spieler nach rechts oder links sich bewegt
        int speed = 8;
        int score = 0;
        int missed = 0;
        
        // Random für X- und Y-Werte also Kordinationen
        Random randX = new Random();
        Random randY = new Random();
        // Neues Picturbox fügen, Plätschern the ages (das Ei geht kaputt (pic fügen)) this will added dynamically
        PictureBox Eiiskaputt = new PictureBox();

        private void Keyisdown(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Left)     // wenn das Keypfeil Links gedrückt wird, dann bool of goleft ist change to true.
            {
                goLeft = true;
            }
            if (e.KeyCode == Keys.Right)    // hier wird auch das Gleiche, allerdings für Rechts, also Keypfeil Rechts
            {
                goRicht = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                goUp = true;
            }
        }

        private void KeyisUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) // wenn der Keypfeil wiederfrei wird nicht mehr gedrückt wird der Wert
                                        // von boll goLeft wirder auf false gesetzt.
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right) // hier das gegenteil  von Pfeilrichtung wieder
            {
                goRicht = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                goUp = false;
            }
        }

        private void MainGameTimer_Tick(object sender, EventArgs e)
        {
           // Ergebnise werden gezeigt.
            lblsaved.Text = "Saved: " + score;
            lblmissed.Text = "Missed: " + missed;

            if (goLeft == true && player.Left > 0) // und Player niach Links großer ist  als 0 px. 
            {
                player.Left -= 12;                                       // player-Position knach Linkt mit 12 pixel geändert verändert.
                player.Image = Properties.Resources.chicken_normal2;   // Damit der Player-Position von Mitte anfängt
                                                                      // damit der Pic von Player nach richtung auch ändert  
                                                                     //und dadurch anderes Pic hingefügt. desen Name ist chicken_normall
            }
            if (goRicht == true && player.Left + player.Width < this.ClientSize.Width) // und Playernach Links und Playerbreite ist kleiner als Formbreite
                                                                                      // das heißt, der Speiler befindet sich innerhalb der Spielfeld.
            {
                player.Left += 12;      // Player-Poition wird wieder züruck
                player.Image = Properties.Resources.chicken_normal; // damit der Player richtung nach rechts zeigt
            }
            // geschwindigkeit nach Rechts oder Links ändern bei Speed = 12
            if (speed== 12 && goLeft == true && player.Left > 0)
            {
                player.Left -= 13;
            }
            if (speed== 12 && goRicht == true && player.Left + player.Width < this.ClientSize.Width)
            {
                player.Left += 13;
            }
            // Spieler springen
            if (goUp == true && player.Top>0)
            {
                player.Top -= 10;
            }
            if (goUp == false && player.Top + player.Height < this.ClientSize.Height)
            {
                player.Top += 10;
            }

            foreach(Control X in this.Controls)
            {
                if (X is PictureBox && (string)X.Tag == "Eggs")
                {
                    // Ei fallen runter
                    X.Top += speed;

                    // Wenn die Eier der Boden von Form ereichen
                    EigehtKAputt(X);

                    if (X.Bounds.IntersectsWith(player.Bounds))         // Wenn beide Pic miteinander treffen oder zusammenstoßen
                    {
                        X.Top = randY.Next(80, 300) * -1;              // dann soll das Ei-Position wiederzurücksetzten
                        X.Left = randX.Next(5, this.ClientSize.Width - X.Width); // und position zu ändern
                        score++;                                                // jetzt soll er eins zu Scor fügen.
                    }
                }

                // Speed ändern um ds Spiel schwer zu machen
                if (score > 10)
                {
                    GoldEggTimer.Start();
                    speed = 10;
                }
                if (score > 20)
                {
                    speed = 12;
                   
                }               
                // SpielEnde
                if (missed > 7)
                {
                    gameTimer.Stop();
                    GoldEggTimer.Stop();
                    this.Controls.Remove(Eiiskaputt);
                    DialogResult result = MessageBox.Show("Game is over!" + Environment.NewLine + "We've lost good Eggs!" + "\r\nClick ok to retry");
                    if(result == DialogResult.OK)
                    {
                        RestartGame();  // Enviroment.NewLine = neue Zeile dadurch ersellt. (gneu wie bei \r\n)
                    }
                    else
                    {
                        gameTimer.Stop();
                        GoldEggTimer.Stop();
                    }
                }
            }
        }

        private void EigehtKAputt(Control X)
        {
            if (X.Top + X.Height > this.ClientSize.Height) // Wenn die Eistrecke von open bis unten großer als Formlänge ist
            {
                Eiiskaputt.Image = Properties.Resources.splash;  // das Foto von kaputten Ei gefügt.
                Eiiskaputt.Location = X.Location;               // das Foto splash, soll in der gelcihen Position gezeigt, wo der Ei Boden erreicht.                   
                Eiiskaputt.Height = 60;
                Eiiskaputt.Width = 60;
                Eiiskaputt.BackColor = System.Drawing.Color.Transparent; // oder mit Color.Transparent
                                                                         //Eiiskaputt.BackColor = Color.Transparent;
                this.Controls.Add(Eiiskaputt);                        // jetzt wird das Foto zu Form gefügt

                X.Top = randY.Next(80, 300) * -1;                        // wieder runterfallen muss
                X.Left = randX.Next(5, this.ClientSize.Width - X.Width); // position ändern
                missed++;                                                // soll 1 zu Missed Ei fügen, da es den boden erreicht hat.
                player.Image = Properties.Resources.chicken_hurt; // dadurch sol ein Foto hingefügt, dass Chicken rot zeigt. 
            }
        }



        // dies Funktion wird zuständig für start und restart the game sein.
        private void RestartGame()
        {
            // ein Control erstellt und heißt X   für  jeder Ei-Pic in Form  
            // geht in allen Tools auf Form und in if Satz, sagen wird X ist picturbox   
            foreach (Control X in this.Controls)
            {
                if (X is PictureBox && (string)X.Tag == "Eggs")    // wird nach eggs gesucht und die Tag Eggs nur haben, kein pic von Spieler
                                              // String: damit wir es an tag bestimmen können was für pic ist X (weil Ei Pic haben Tag: "Eggs)
                {
                   X.Top = randY.Next(80, 300)*-1;                     // wenn die Position von Ei  in Y_richtung ist 80 dann wird Mal * -1 ,
                  // Random der Zahl ist poistiv und zwischen 80 bis 300, dadurch wird das Ei unterschiedlich runtergefallen von Position her
                                                                     // also -80 ist die neue Position, so wird das Ei nochmal runtergfallen.


                  X.Left = randX.Next(5, this.ClientSize.Width - X.Width);  // wird das Ei Position in X-Richtung von links nach rechts geändert                                                                           
                                                       // Random Wert ist min. 5 und soll max bis Form große nur gehen und immer -X (Ei-Position)
                    
                }
            
                // Player Position
                player.Left = this.ClientSize.Width / 2;                     // Damit der Player-Position von Mitte anfängt
                player.Image = Properties.Resources.chicken_normal;       // damit der Pic von Player nach richtung Rechts wieder wird 
                 
                // Werte zurücksetzten
                score = 0;
                missed = 0;
                speed = 8;
                goLeft = false;
                goRicht = false;
                goUp = false;
                gameTimer.Start();
                if (X is PictureBox && (string)X.Tag == "GoldEgg")
                {
                    X.Top = randY.Next(80, 300) * -1;
                    X.Left = randX.Next(5, this.ClientSize.Width - X.Width);
                }

            }

        }
        private void GoldEggTimer_Tick(object sender, EventArgs e)
        {

            foreach (Control X in this.Controls)
            {
                if (X is PictureBox && (string)X.Tag == "GoldEgg" )
                {
                    X.Top += speed;

                    //if (X.Top + X.Height > this.ClientSize.Height)
                    //{
                    //    X.Top = randY.Next(80, 300) * -1;
                    //    X.Left = randX.Next(5, this.ClientSize.Width - X.Width);

                    //}
                    EigehtKAputt(X);
                    if (player.Bounds.IntersectsWith(X.Bounds) && (string)X.Tag == "GoldEgg")
                    {
                        X.Top = randY.Next(80, 300) * -1;
                        X.Left = randX.Next(5, this.ClientSize.Width - X.Width);
                        score += 5;
                    }
                   
                }
            }   
            
            
        }
    }
}
