using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Cola
{
    public partial class Form1 : Form
    {
        int tiempo;
        Queue<String> cola = new Queue<String>();
        Queue<DateTime> fechas = new Queue<DateTime>();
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
            tiempo = int.Parse(nudTiempo.Value.ToString());
            timer1.Interval = tiempo * 1000;
            timer1.Tick -= timer1_Tick;
            timer1.Tick += timer1_Tick;
            timer1.Start();
            timer2.Interval = tiempo * 1000;
            timer2.Tick -= timer2_Tick;
            timer2.Tick += timer2_Tick;
            timer2.Start();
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
                timer2.Stop();
                MessageBox.Show("Sin Clientes.");
            }
            nudTiempo.Value = tiempo;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                nudTiempo.Value -= 1;
            }
            catch (Exception)
            {
                return;
            }
        }

        public String MostrarFechas()
        {
            string msn = "";
            foreach (DateTime fecha in fechas)
            {
                msn += fecha.ToString("dd/MM/yyyy") + " | ";
            }
            return msn;
        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            fechas.Enqueue(dtpFechaNac.Value);
            lblCola2.Text = MostrarFechas();
        }
    }
}
