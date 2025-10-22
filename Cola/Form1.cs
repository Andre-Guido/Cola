using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cola
{
    public partial class Form1 : Form
    {
        Queue <String> cola = new Queue<String>();
        public Form1()
        {
            InitializeComponent();
        }
        private void Agregar()
        {
            cola.Enqueue(tbCliente.Text);
        }
        public String Mostrar()
        {
            string msn = "";
            foreach (String cliente in cola)
            {
                msn += cliente + " | ";
            }
            return msn;
        }

        private void tbCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Agregar();
                tbCliente.Clear();
                tbCliente.Focus();
                lblClientes.Text = Mostrar();
            }
        }

        private void btnSacar_Click(object sender, EventArgs e)
        {
            timer1.Interval = int.Parse (nudTiempo.Value.ToString()) * 1000;
            timer1.Tick -= timer1_Tick;
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (cola.Count > 0)
            {
                cola.Dequeue();
                lblClientes.Text = Mostrar();
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Sin Clientes.");
            }
        }
    }
}
