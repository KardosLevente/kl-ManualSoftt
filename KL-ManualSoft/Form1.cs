using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KL_ManualSoft
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void axAcroPDF1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == "tv")
            {
                axAcroPDF1.LoadFile("Samsung tv.pdf");
                pictureBox1.Image = Image.FromFile("Samsung tv.png");
            }
            else if (comboBox1.SelectedItem == "Samsung képkeret")
            {
                axAcroPDF1.LoadFile("Samsung képkeret.pdf");
                pictureBox1.Image = Image.FromFile("Samsung képkeret.png");
            }
            else if (comboBox1.SelectedItem == "Samsung fülhallgató")
            {
                axAcroPDF1.LoadFile("Samsung fülhallgató.pdf");
                pictureBox1.Image = Image.FromFile("Samsung fülhallgató.png");
            }
            else if (comboBox1.SelectedItem == "Samsung klíma")
            {
                axAcroPDF1.LoadFile("Samsung klíma.pdf");
                pictureBox1.Image = Image.FromFile("Samsung klíma.png");
            }
            else if (comboBox1.SelectedItem == "Samsung projektor")
            {
                axAcroPDF1.LoadFile("Samsung projektor.pdf");
                pictureBox1.Image = Image.FromFile("Samsung projektor.png");
            }
            else if (comboBox1.SelectedItem == "Samsung soundbar")
            {
                axAcroPDF1.LoadFile("Samsung soundbar.pdf");
                pictureBox1.Image = Image.FromFile("Samsung soundbar.png");
            }
            else if (comboBox1.SelectedItem == "Samsung mosógép")
            {
                axAcroPDF1.LoadFile("Samsung mosogep.pdf");
                pictureBox1.Image = Image.FromFile("Samsung mosógép.png");
            }
            else if (comboBox1.SelectedItem == "Samsung monitor")
            {
                axAcroPDF1.LoadFile("Samsung monitor.pdf");
                pictureBox1.Image = Image.FromFile("Samsung monitor.png");
            }
            else if (comboBox1.SelectedItem == "Samsung hűtő")
            {
                axAcroPDF1.LoadFile("Samsung hűtő.pdf");
                pictureBox1.Image = Image.FromFile("Samsung hűtő.png");
            }
            else if (comboBox1.SelectedItem == "Samsung telefon")
            {
                axAcroPDF1.LoadFile("Samsung telefon.pdf");
                pictureBox1.Image = Image.FromFile("Samsung telefon.png");
            }
        }
    }
}
