using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace movimientos_picturebox
{
    public partial class Form1 : Form
    {
        private int velocidad = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    pbJugador.Left -= velocidad;
                    break;
                case Keys.Right:
                    pbJugador.Left += velocidad;
                    break;
                case Keys.Up:
                    pbJugador.Top -= velocidad;
                    break;
                case Keys.Down:
                    pbJugador.Top += velocidad;
                    break;
            }
            
            pbJugador.Left = Math.Max(0, Math.Min(this.ClientSize.Width - pbJugador.Width, pbJugador.Left));
            pbJugador.Top = Math.Max(0, Math.Min(this.ClientSize.Height - pbJugador.Height, pbJugador.Top));

        }
    }
}
