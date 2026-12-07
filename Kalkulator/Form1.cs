namespace Kalkulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbTarcza.SelectedIndex = 0;
            cmbRodzajZegara.SelectedIndex = 0;
            cmbMotyw.SelectedIndex = 0;
        }

        decimal liczba1 = 0;
        string dzialanie = "";

        private void btn7_Click(object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;

            if (txtWynik.Text == "0")
            {
                txtWynik.Text = przycisk.Text;
            }
            else
            {
                txtWynik.Text += przycisk.Text;
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtWynik.Text = "0";
            liczba1 = 0;
            dzialanie = "";
        }

        private void btnPrzecinek_Click(object sender, EventArgs e)
        {
            if (!txtWynik.Text.Contains(","))
            {
                txtWynik.Text += ",";
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;

            liczba1 = decimal.Parse(txtWynik.Text,
                System.Globalization.CultureInfo.GetCultureInfo("pl-PL"));

            dzialanie = przycisk.Text;

            txtWynik.Text = "0";
        }

        private void btnRownaSie_Click(object sender, EventArgs e)
        {
            if (dzialanie == "")
                return;

            decimal liczba2 = decimal.Parse(txtWynik.Text,
                System.Globalization.CultureInfo.GetCultureInfo("pl-PL"));

            decimal wynik = 0;

            if (dzialanie == "+")
            {
                wynik = liczba1 + liczba2;
            }
            else if (dzialanie == "-")
            {
                wynik = liczba1 - liczba2;
            }
            else if (dzialanie == "*")
            {
                wynik = liczba1 * liczba2;
            }
            else if (dzialanie == "/")
            {
                if (liczba2 == 0)
                {
                    MessageBox.Show("Nie można dzielić przez zero!");
                    return;
                }

                wynik = liczba1 / liczba2;
            }

            txtWynik.Text = wynik.ToString(
                System.Globalization.CultureInfo.GetCultureInfo("pl-PL"));

            dzialanie = "";
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9')
            {
                Button? przycisk = Controls["btn" + e.KeyChar] as Button;

                if (przycisk != null)
                    przycisk.PerformClick();
            }
            else if (e.KeyChar == '+')
                btnDodaj.PerformClick();

            else if (e.KeyChar == '-')
                btnOdejmij.PerformClick();

            else if (e.KeyChar == '*')
                btnPomnoz.PerformClick();

            else if (e.KeyChar == '/')
                btnPodziel.PerformClick();

            else if (e.KeyChar == ',' || e.KeyChar == '.')
                btnPrzecinek.PerformClick();

            else if (e.KeyChar == '=' || e.KeyChar == '\r')
                btnRownaSie.PerformClick();

            else if (e.KeyChar == 'c' || e.KeyChar == 'C')
                btnC.PerformClick();

            else
                return;

            e.Handled = true;
        }

        private void timerZegar_Tick(object sender, EventArgs e)
        {
            lblZegar.Text = DateTime.Now.ToString("HH:mm:ss");

            pictureBoxZegar.Invalidate();
        }

        private void cmbTarcza_SelectedIndexChanged(object sender, EventArgs e)
        {
            string plik = "";

            if (cmbTarcza.Text == "Klasyczna")
                plik = "prosty.png";
            else if (cmbTarcza.Text == "Nowoczesna")
                plik = "czarny.png";
            else
            {
                OpenFileDialog okno = new OpenFileDialog();
                okno.Filter = "Obrazy|*.png;*.jpg;*.bmp";

                if (okno.ShowDialog() == DialogResult.OK)
                    pictureBoxZegar.Image = Image.FromFile(okno.FileName);

                return;
            }

            pictureBoxZegar.Image = Image.FromFile(
                Path.Combine(Application.StartupPath, "Tarcze", plik));
        }

        private void pictureBoxZegar_Paint(object sender, PaintEventArgs e)
        {
            DateTime czas = DateTime.Now;

            int x = pictureBoxZegar.Width / 2;
            int y = pictureBoxZegar.Height / 2;

            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Wskazowka(e.Graphics, x, y, (czas.Hour % 12 + czas.Minute / 60.0) * 30, 55, Color.Blue, 5);
            Wskazowka(e.Graphics, x, y, (czas.Minute + czas.Second / 60.0) * 6, 80, Color.Blue, 3);
            Wskazowka(e.Graphics, x, y, czas.Second * 6, 100, Color.Red, 2);
        }


        private void Wskazowka(Graphics g, int x, int y,
            double kat, int dlugosc, Color kolor, int grubosc)
        {
            double rad = (kat - 90) * Math.PI / 180;

            using Pen pisak = new Pen(kolor, grubosc);

            g.DrawLine(pisak, x, y,
                x + (int)(Math.Cos(rad) * dlugosc),
                y + (int)(Math.Sin(rad) * dlugosc));
        }

        private void cmbRodzajZegara_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRodzajZegara.Text == "Cyfrowy")
            {
                lblZegar.Visible = true;
                pictureBoxZegar.Visible = false;
                cmbTarcza.Visible = false;
                lblWygladTarczy.Visible = false;
            }
            else
            {
                lblZegar.Visible = false;
                pictureBoxZegar.Visible = true;
                cmbTarcza.Visible = true;
                lblWygladTarczy.Visible = true;
            }

        }

        private void cmbMotyw_SelectedIndexChanged(object sender, EventArgs e)
        {
            Color tlo = Color.FromArgb(230, 238, 232);
            Color przyciski = Color.FromArgb(183, 209, 192);

            if (cmbMotyw.Text == "Lawendowy")
            {
                tlo = Color.FromArgb(240, 235, 248);
                przyciski = Color.FromArgb(215, 199, 236);
            }
            else if (cmbMotyw.Text == "Brzoskwiniowy")
            {
                tlo = Color.FromArgb(255, 240, 229);
                przyciski = Color.FromArgb(244, 207, 187);
            }

            this.BackColor = tlo;

            foreach (Control element in Controls)
            {
                if (element is Button przycisk)
                {
                    przycisk.BackColor = przyciski;
                    przycisk.FlatStyle = FlatStyle.Flat;
                }
            }

            txtWynik.BackColor = Color.White;
        }
    }
}
