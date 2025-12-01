using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LEDSBOLADOS
{
    internal class Leds
    {
        
        private byte _estadoLeds;

        
        public Leds()
        {
            this._estadoLeds = 0;
        }

        
        public Leds(byte estadoInicial)
        {
            this._estadoLeds = estadoInicial;
        }

        
        public byte GetEstadoAtual()
        {
            return this._estadoLeds;
        }

        
        public bool GetStatusLed(int numeroLed)
        {
            
            int mascaraChecagem = (int)Math.Pow(2, numeroLed - 1);

            
            int resultado = (int)this._estadoLeds & mascaraChecagem;

            return (resultado > 0);
        }

        
        public void Acender(int numeroLed)
        {
            int mascaraAcender = (int)Math.Pow(2, numeroLed - 1);

            this._estadoLeds = (byte)((int)this._estadoLeds | mascaraAcender);
        }

        
        public void Apagar(int numeroLed)
        {
            
            int mascaraApagar = (int)(255 - Math.Pow(2, numeroLed - 1));

            
            this._estadoLeds = (byte)((int)this._estadoLeds & mascaraApagar);
        }
    }
}
