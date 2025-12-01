using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LEDSBOLADOS
{
    public partial class Form1 : Form
    {
       
        private Leds controleLeds;

        
        const int ENDERECO_PORTA = 888;

        public Form1()
        {
            InitializeComponent();
            controleLeds = new Leds();

            
            AtualizarInterface();
        }

        
        private void AtualizarInterface()
        {
            
            try
            {
                Paralela.EnviarSinal(ENDERECO_PORTA, controleLeds.GetEstadoAtual());
            }
            catch
            {
                
            }

           
            txtDadoDec.Text = controleLeds.GetEstadoAtual().ToString();

            
            bool status1 = controleLeds.GetStatusLed(1);
            btnLed1.Text = status1 ? "OFF" : "ON";            
            picLed1.Image = status1 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status2 = controleLeds.GetStatusLed(2);
            btnLed2.Text = status2 ? "OFF" : "ON";
            picLed2.Image = status2 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status3 = controleLeds.GetStatusLed(3);
            btnLed3.Text = status3 ? "OFF" : "ON";
            picLed3.Image = status3 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status4 = controleLeds.GetStatusLed(4);
            btnLed4.Text = status4 ? "OFF" : "ON";
            picLed4.Image = status4 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status5 = controleLeds.GetStatusLed(5);
            btnLed5.Text = status5 ? "OFF" : "ON";
            picLed5.Image = status5 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status6 = controleLeds.GetStatusLed(6);
            btnLed6.Text = status6 ? "OFF" : "ON";
            picLed6.Image = status6 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status7 = controleLeds.GetStatusLed(7);
            btnLed7.Text = status7 ? "OFF" : "ON";
            picLed7.Image = status7 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;


            bool status8 = controleLeds.GetStatusLed(8);
            btnLed8.Text = status8 ? "OFF" : "ON";
            picLed8.Image = status8 ? Properties.Resources.lamp_acesa : Properties.Resources.lamp_apagada;
        }

        

        private void btnLed1_Click(object sender, EventArgs e)
        {
            
            if (controleLeds.GetStatusLed(1))
            {
                
                controleLeds.Apagar(1);
            }
            else
            {
                
                controleLeds.Acender(1);
            }
            
            AtualizarInterface();
        }

        private void btnLed2_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(2))
                controleLeds.Apagar(2);
            else
                controleLeds.Acender(2);

            AtualizarInterface();
        }

        private void btnLed3_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(3)) controleLeds.Apagar(3);
            else controleLeds.Acender(3);
            AtualizarInterface();
        }

        private void btnLed4_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(4)) controleLeds.Apagar(4);
            else controleLeds.Acender(4);
            AtualizarInterface();
        }

        private void btnLed5_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(5)) controleLeds.Apagar(5);
            else controleLeds.Acender(5);
            AtualizarInterface();
        }

        private void btnLed6_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(6)) controleLeds.Apagar(6);
            else controleLeds.Acender(6);
            AtualizarInterface();
        }

        private void btnLed7_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(7)) controleLeds.Apagar(7);
            else controleLeds.Acender(7);
            AtualizarInterface();
        }

        private void btnLed8_Click(object sender, EventArgs e)
        {
            if (controleLeds.GetStatusLed(8)) controleLeds.Apagar(8);
            else controleLeds.Acender(8);
            AtualizarInterface();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
