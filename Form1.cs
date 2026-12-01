namespace Triângulos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtClassificacaoLados.Text = "Classificação Triângulo Lados";
            txtClassificacaoAngulos.Text = "Classificação Triângulo Angulos";

            imgClassificacaoLados.Image = Properties.Resources.equilatero;
            imgClassificacaoAngulos.Image = Properties.Resources.equilatero;

            foreach (Control control in this.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
            }
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            double a = double.Parse(inputNumber1.Text);
            double b = double.Parse(inputNumber2.Text);
            double c = double.Parse(inputNumber3.Text);

            // Verifica se forma um triângulo
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                txtClassificacaoLados.Text = "Não é um triângulo";
                txtClassificacaoAngulos.Text = "Não é um triângulo";

                imgClassificacaoLados.Image = Properties.Resources.equilatero;
                imgClassificacaoAngulos.Image = Properties.Resources.equilatero;

                return;
            }

            // Classificação quanto aos lados
            if (a == b && b == c)
            {
                txtClassificacaoLados.Text = "Classificação: Equilátero";
                imgClassificacaoLados.Image = Properties.Resources.equilatero;
            }
            else if (a == b || a == c || b == c)
            {
                txtClassificacaoLados.Text = "Classificação: Isósceles";
                imgClassificacaoLados.Image = Properties.Resources.isosceles__1_;
            }
            else
            {
                txtClassificacaoLados.Text = "Classificação: Escaleno";
                imgClassificacaoLados.Image = Properties.Resources.escaleno;
            }

            // Classificação quanto aos ângulos
            double maior = Math.Max(a, Math.Max(b, c));
            double somaQuadrados = a * a + b * b + c * c - maior * maior;
            double maiorQuadrado = maior * maior;

            if (somaQuadrados == maiorQuadrado)
            {
                txtClassificacaoAngulos.Text = "Triângulo Retângulo";
                imgClassificacaoAngulos.Image = Properties.Resources.retangulo;
            }
            else if (somaQuadrados > maiorQuadrado)
            {
                txtClassificacaoAngulos.Text = "Triângulo Acutângulo";
                imgClassificacaoAngulos.Image = Properties.Resources.acutangulo;
            }
            else
            {
                txtClassificacaoAngulos.Text = "Triângulo Obtusângulo";
                imgClassificacaoAngulos.Image = Properties.Resources.obtusangulo;
            }
        }
    }
}
