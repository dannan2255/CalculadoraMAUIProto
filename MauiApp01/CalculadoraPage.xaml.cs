using System.Globalization;

namespace MauiApp01
{
    public partial class CalculadoraPage : ContentPage
    {
        private double _acumulado;
        private string _operacion = "";
        private bool _nuevaEntrada = true;

        public CalculadoraPage()
        {
            InitializeComponent();
        }

        private void OnNumeroClicked(object? sender, EventArgs e)
        {
            var boton = (Button)sender!;

            if (_nuevaEntrada)
            {
                lblPantalla.Text = boton.Text;
                _nuevaEntrada = false;
            }
            else
            {
                lblPantalla.Text += boton.Text;
            }
        }

        private void OnPuntoClicked(object? sender, EventArgs e)
        {
            if (_nuevaEntrada)
            {
                lblPantalla.Text = "0.";
                _nuevaEntrada = false;
            }
            else if (!lblPantalla.Text.Contains('.'))
            {
                lblPantalla.Text += ".";
            }
        }

        private void OnOperadorClicked(object? sender, EventArgs e)
        {
            var boton = (Button)sender!;

            _acumulado = LeerPantalla();
            _operacion = boton.Text ?? "";
            _nuevaEntrada = true;
        }

        private void OnIgualClicked(object? sender, EventArgs e)
        {
            if (_operacion == "")
                return;

            double segundoNumero = LeerPantalla();

            if (_operacion == "/" && segundoNumero == 0)
            {
                lblPantalla.Text = "Error";
                _operacion = "";
                _nuevaEntrada = true;
                return;
            }

            double resultado = Calcular(_acumulado, segundoNumero, _operacion);
            lblPantalla.Text = resultado.ToString("0.##########", CultureInfo.InvariantCulture);

            _operacion = "";
            _nuevaEntrada = true;
        }

        private void OnLimpiarClicked(object? sender, EventArgs e)
        {
            _acumulado = 0;
            _operacion = "";
            _nuevaEntrada = true;
            lblPantalla.Text = "0";
        }

        private void OnBorrarClicked(object? sender, EventArgs e)
        {
            if (_nuevaEntrada)
                return;

            string texto = lblPantalla.Text.Substring(0, lblPantalla.Text.Length - 1);
            if (texto == "" || texto == "-")
                texto = "0";

            lblPantalla.Text = texto;
            _nuevaEntrada = (texto == "0");
        }

        private double Calcular(double a, double b, string operacion)
        {
            switch (operacion)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/": return a / b;
                default: return b;
            }
        }

        private double LeerPantalla()
        {
            return double.TryParse(lblPantalla.Text, NumberStyles.Any,
                                   CultureInfo.InvariantCulture, out double valor)
                ? valor
                : 0;
        }
    }
}