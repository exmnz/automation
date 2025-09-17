using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            

            //mdinin rengini ayarlamak için
            foreach (Control control in this.Controls)
            {
                // #2
                MdiClient client = control as MdiClient;
                if (!(client == null))
                {
                    // #3
                    client.BackColor = Color.White;
                    // 4#
                    break;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ürünler butonu tıklayınca form açılır
            ShowUserControl(new Urunler());
        }

        //çıkış
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        //peşin satış butona tıklandığında
        private void button2_Click(object sender, EventArgs e)
        {
            ShowUserControl(new PesinSatis());
        }
        private void ShowUserControl(UserControl userControl)
        {
            // Önce mevcut UserControl'ü temizle
           
            panel1.Controls.Clear();

            // Yeni UserControl'ü ekle
            userControl.Dock = DockStyle.Fill;
            panel1.Controls.Add(userControl);
        }

        //plu aktrılacak
        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            this.Hide();
            loginForm.Show();
        }
    }
}
