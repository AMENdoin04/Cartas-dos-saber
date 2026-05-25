using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Cartas_dos_saber
{
    public partial class Form1 : Form
    {

        int tempo = 60, acertos = 0;
        List<Carta> cartas = new List<Carta>();
        Random rnd = new Random();

        PictureBox primeiraCarta = null;
        PictureBox segundaCarta = null;

        Image fundoCarta = Properties.Resources.carta;
        bool bloqueado = false;

        static List<Ranking> ranking = new List<Ranking>();

        public Form1()
        {
            InitializeComponent();

            pictureBox6.Click += Carta_Click;
            pictureBox7.Click += Carta_Click;
            pictureBox8.Click += Carta_Click;
            pictureBox9.Click += Carta_Click;
            pictureBox10.Click += Carta_Click;
            pictureBox11.Click += Carta_Click;
            pictureBox12.Click += Carta_Click;
            pictureBox13.Click += Carta_Click;
            pictureBox14.Click += Carta_Click;
            pictureBox14.Click += Carta_Click;
            pictureBox15.Click += Carta_Click;
            pictureBox16.Click += Carta_Click;
            pictureBox17.Click += Carta_Click;
            pictureBox18.Click += Carta_Click;
            pictureBox19.Click += Carta_Click;
            pictureBox20.Click += Carta_Click;
            pictureBox21.Click += Carta_Click;

            pictureBox6.Enabled = false;
            pictureBox7.Enabled = false;
            pictureBox8.Enabled = false;
            pictureBox9.Enabled = false;
            pictureBox10.Enabled = false;
            pictureBox11.Enabled = false;
            pictureBox12.Enabled = false;
            pictureBox13.Enabled = false;
            pictureBox14.Enabled = false;
            pictureBox15.Enabled = false;
            pictureBox16.Enabled = false;
            pictureBox17.Enabled = false;
            pictureBox18.Enabled = false;
            pictureBox19.Enabled = false;
            pictureBox20.Enabled = false;
            pictureBox21.Enabled = false;

            button1.Visible = false;

            pictureBox6.Image = fundoCarta;
            pictureBox7.Image = fundoCarta;
            pictureBox8.Image = fundoCarta;
            pictureBox9.Image = fundoCarta;
            pictureBox10.Image = fundoCarta;
            pictureBox11.Image = fundoCarta;
            pictureBox12.Image = fundoCarta;
            pictureBox13.Image = fundoCarta;
            pictureBox14.Image = fundoCarta;
            pictureBox15.Image = fundoCarta;
            pictureBox16.Image = fundoCarta;
            pictureBox17.Image = fundoCarta;
            pictureBox18.Image = fundoCarta;
            pictureBox19.Image = fundoCarta;
            pictureBox20.Image = fundoCarta;
            pictureBox21.Image = fundoCarta;

            cartas.Add(new Carta { Nome = "p1", Imagem = Properties.Resources.p1 });
            cartas.Add(new Carta { Nome = "p1", Imagem = Properties.Resources.p1 });

            cartas.Add(new Carta { Nome = "p2", Imagem = Properties.Resources.p2 });
            cartas.Add(new Carta { Nome = "p2", Imagem = Properties.Resources.p2 });

            cartas.Add(new Carta { Nome = "p3", Imagem = Properties.Resources.p3 });
            cartas.Add(new Carta { Nome = "p3", Imagem = Properties.Resources.p3 });

            cartas.Add(new Carta { Nome = "p4", Imagem = Properties.Resources.p4 });
            cartas.Add(new Carta { Nome = "p4", Imagem = Properties.Resources.p4 });

            cartas.Add(new Carta { Nome = "p5", Imagem = Properties.Resources.p5 });
            cartas.Add(new Carta { Nome = "p5", Imagem = Properties.Resources.p5 });

            cartas.Add(new Carta { Nome = "p6", Imagem = Properties.Resources.p6 });
            cartas.Add(new Carta { Nome = "p6", Imagem = Properties.Resources.p6 });

            cartas.Add(new Carta { Nome = "p7", Imagem = Properties.Resources.p7 });
            cartas.Add(new Carta { Nome = "p7", Imagem = Properties.Resources.p7 });

            cartas.Add(new Carta { Nome = "p8", Imagem = Properties.Resources.p8 });
            cartas.Add(new Carta { Nome = "p8", Imagem = Properties.Resources.p8 });

            cartas = cartas.OrderBy(x => rnd.Next()).ToList();
            pictureBox6.Tag = cartas[0];
            pictureBox7.Tag = cartas[1];
            pictureBox8.Tag = cartas[2];
            pictureBox9.Tag = cartas[3];
            pictureBox10.Tag = cartas[4];
            pictureBox11.Tag = cartas[5];
            pictureBox12.Tag = cartas[6];
            pictureBox13.Tag = cartas[7];
            pictureBox14.Tag = cartas[8];
            pictureBox15.Tag = cartas[9];
            pictureBox16.Tag = cartas[10];
            pictureBox17.Tag = cartas[11];
            pictureBox18.Tag = cartas[12];
            pictureBox19.Tag = cartas[13];
            pictureBox20.Tag = cartas[14];
            pictureBox21.Tag = cartas[15];

            textBox3.Text = "0";
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void MostrarRanking()
        {
            string mensagem = "===== RANKING =====\n\n";

            foreach (Ranking r in ranking.OrderByDescending(x => x.Acertos))
            {
                mensagem +=
                    "Nome: " + r.Nome +
                    "\nSala: " + r.Sala +
                    "\nAcertos: " + r.Acertos +
                    "\n\n";
            }

            MessageBox.Show(mensagem);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox21_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox22_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reiniciar(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox6.Enabled = true;
            pictureBox7.Enabled = true;
            pictureBox8.Enabled = true;
            pictureBox9.Enabled = true;
            pictureBox10.Enabled = true;
            pictureBox11.Enabled = true;
            pictureBox12.Enabled = true;
            pictureBox13.Enabled = true;
            pictureBox14.Enabled = true;
            pictureBox15.Enabled = true;
            pictureBox16.Enabled = true;
            pictureBox17.Enabled = true;
            pictureBox18.Enabled = true;
            pictureBox19.Enabled = true;
            pictureBox20.Enabled = true;
            pictureBox21.Enabled = true;

            timer1.Start();

            button1.Visible = true;
            button3.Visible = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tempo--;

            label5.Text = tempo.ToString();

            if (tempo <= 0)
            {
                timer1.Stop();

                MessageBox.Show("Tempo esgotado!");

                ranking.Add(new Ranking
                {
                    Nome = textBox1.Text,
                    Sala = textBox2.Text,
                    Acertos = acertos
                });

                MostrarRanking();
                Reiniciar(sender, e);
            }
        }

        private void Reiniciar(object sender, EventArgs e)
        {
            timer1.Stop();
            textBox1.Text = "";
            textBox2.Text = "";
            acertos = 0;
            tempo = 60;

            pictureBox6.Enabled = false;
            pictureBox7.Enabled = false;
            pictureBox8.Enabled = false;
            pictureBox9.Enabled = false;
            pictureBox10.Enabled = false;
            pictureBox11.Enabled = false;
            pictureBox12.Enabled = false;
            pictureBox13.Enabled = false;
            pictureBox14.Enabled = false;
            pictureBox15.Enabled = false;
            pictureBox16.Enabled = false;
            pictureBox17.Enabled = false;
            pictureBox18.Enabled = false;
            pictureBox19.Enabled = false;
            pictureBox20.Enabled = false;
            pictureBox21.Enabled = false;

            button1.Visible = false;

            pictureBox6.Image = fundoCarta;
            pictureBox7.Image = fundoCarta;
            pictureBox8.Image = fundoCarta;
            pictureBox9.Image = fundoCarta;
            pictureBox10.Image = fundoCarta;
            pictureBox11.Image = fundoCarta;
            pictureBox12.Image = fundoCarta;
            pictureBox13.Image = fundoCarta;
            pictureBox14.Image = fundoCarta;
            pictureBox15.Image = fundoCarta;
            pictureBox16.Image = fundoCarta;
            pictureBox17.Image = fundoCarta;
            pictureBox18.Image = fundoCarta;
            pictureBox19.Image = fundoCarta;
            pictureBox20.Image = fundoCarta;
            pictureBox21.Image = fundoCarta;

            cartas = cartas.OrderBy(x => rnd.Next()).ToList();
            pictureBox6.Tag = cartas[0];
            pictureBox7.Tag = cartas[1];
            pictureBox8.Tag = cartas[2];
            pictureBox9.Tag = cartas[3];
            pictureBox10.Tag = cartas[4];
            pictureBox11.Tag = cartas[5];
            pictureBox12.Tag = cartas[6];
            pictureBox13.Tag = cartas[7];
            pictureBox14.Tag = cartas[8];
            pictureBox15.Tag = cartas[9];
            pictureBox16.Tag = cartas[10];
            pictureBox17.Tag = cartas[11];
            pictureBox18.Tag = cartas[12];
            pictureBox19.Tag = cartas[13];
            pictureBox20.Tag = cartas[14];
            pictureBox21.Tag = cartas[15];

            textBox3.Text = "0";

            button1.Visible = false;
            button3.Visible = true;
        }


        private async void Carta_Click(object sender, EventArgs e)
        {
            if (bloqueado)
                return;

            PictureBox carta = (PictureBox)sender;

            if (carta == primeiraCarta)
                return;
            if (carta.Enabled == false)
                return;

            Carta dados = (Carta)carta.Tag;

            carta.Image = dados.Imagem;

            if (primeiraCarta == null)
            {
                primeiraCarta = carta;
                return;
            }

            segundaCarta = carta;

            Carta carta1 = (Carta)primeiraCarta.Tag;
            Carta carta2 = (Carta)segundaCarta.Tag;

            bloqueado = true;

            if (carta1.Nome == carta2.Nome)
            {
                primeiraCarta.Enabled = false;
                segundaCarta.Enabled = false;

                primeiraCarta = null;
                segundaCarta = null;

                acertos++;
                textBox3.Text = acertos.ToString();

                if (acertos == 8)
                {

                    ranking.Add(new Ranking
                    {
                        Nome = textBox1.Text,
                        Sala = textBox2.Text,
                        Acertos = acertos
                    });

                    MostrarRanking();
                    Reiniciar(sender, e);
                }
            }
            else
            {
                // espera 1 segundo
                await Task.Delay(1000);

                // vira novamente
                primeiraCarta.Image = fundoCarta;
                segundaCarta.Image = fundoCarta;

                primeiraCarta = null;
                segundaCarta = null;
            }

            // libera os cliques novamente
            bloqueado = false;
        }
    }
    class Carta
    {
        public string Nome { get; set; }
        public Image Imagem { get; set; }
    }
    class Ranking
    {
        public string Nome { get; set; }
        public string Sala { get; set; }
        public int Acertos { get; set; }
    }
}
