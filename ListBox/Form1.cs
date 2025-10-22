using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listboxanimales.Items.Add("Perro");
            listboxanimales.Items.Add("Gato");
            listboxanimales.Items.Add("Loro");
            listboxanimales.Items.Add("conejo");
            listboxanimales.Items.Add("raton");
        }

        private void listboxanimales_SelectedIndexChanged(object sender, EventArgs e)
        {
            string animal = listboxanimales.SelectedItem.ToString();
            switch (animal)
            {
                case "Perro":
                    pictureBoxanimales.Image = Image.FromFile("C:\\Users\\MiniLab-ing03\\source\\repos\\ListBox\\ListBox\\elperro.jpg");
                    break;
                case "Gato":
                    pictureBoxanimales.Image = Image.FromFile("C:\\Users\\MiniLab-ing03\\source\\repos\\ListBox\\ListBox\\gato.jpg");
                    break;
                case "Loro":
                    pictureBoxanimales.Image = Image.FromFile("C:\\Users\\MiniLab-ing03\\source\\repos\\ListBox\\ListBox\\loro.jpg");
                    break;
                case "conejo":
                    pictureBoxanimales.Image = Image.FromFile("C:\\Users\\MiniLab-ing03\\source\\repos\\ListBox\\ListBox\\elconejo.jpg");
                    break;
                case "raton":
                    pictureBoxanimales.Image = Image.FromFile("C:\\Users\\MiniLab-ing03\\source\\repos\\ListBox\\ListBox\\raton.jpg");
                    break;
            }
        }
    }
}
