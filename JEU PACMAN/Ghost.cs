using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JEU_PACMAN
{
    internal class Ghost
    {
        int speed = 6;  // Vitesse de jeu
        int xSpeed = 4;
        int ySpeed = 4;
        int maxHeight = 450;  // Longueur maximale
        int maxWitdh = 550;  // Largeur maximal
        int minHeight = 76;  // Longueur minimale
        int minWidth = 76;  // Largeur minimale
        int change;

        // Objet random
        Random random = new Random();
        string[] directions = { "left", "right", "up", "down", "seek" }; // Direction des fantomes dans le jeu

        string direction = "left";
        public PictureBox image = new PictureBox();

        // Constructeur
        public Ghost(Form game, Image img, int x, int y)
        {
            image.Image = img;
            image.SizeMode = PictureBoxSizeMode.StretchImage;
            image.Width = 50;
            image.Height = 50;
            image.Left = x; 
            image.Top = y;

            game.Controls.Add(image);

        }

        // Les methodes
        public void GhostMovement(PictureBox pacman)
        {
            if (change > 0)
            {
                change--;
            } 
            else
            {
                change = random.Next(50, 80);
                direction = directions[random.Next(directions.Length)];
            }

            // Choix de la direction
            switch(direction)
            {
                case "left":
                    image.Left -= speed;
                    break;
                case "right":
                    image.Left += speed;
                    break;
                case "up":
                    image.Top -= speed;
                    break;
                case "down":
                    image.Top += speed;
                    break;
                case "seek":
                    if (image.Left > pacman.Left)
                    {
                        image.Left -= xSpeed;
                    }
                    if (image.Left < pacman.Left)
                    {
                        image.Left += xSpeed;
                    }
                    if (image.Top > pacman.Top)
                    {
                        image.Top -= ySpeed;
                    }
                    if (image.Top < pacman.Top)
                    {
                        image.Top += ySpeed;
                    }
                    break;
            }

            if (image.Left < minWidth)
            {
                direction = "right";
            }
            if (image.Left + image.Width > maxWitdh)
            {
                direction = "left";
            }
            if (image.Top < minHeight)
            {
                direction = "down";
            }
            if (image.Top + image.Height > maxHeight)
            {
                direction = "up";
            }
        }

        // Autres methodes
        public void ChangeDirection()
        {
            direction = directions[random.Next(direction.Length)];
        }
    }
}
