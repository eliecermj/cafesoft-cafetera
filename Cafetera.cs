namespace CafeSoft
{
    /// <summary>
    /// Cafetera inteligente del instituto.
    /// </summary>
    public class Cafetera
    {
        // Precio firmado en el documento de requisitos con el cliente
        public const double PRECIO_CAFE = 1.40;
        private const int TEMPERATURA_AGUA = 92;
        private const int MAX_CAFES = 14;

        private double saldo;
        private int cucharadas;

        public void IntroducirDinero(double importe)
        {
            saldo += importe;
        }

        public string Servir()
        {
            if (saldo < PRECIO_CAFE) return "SALDO INSUFICIENTE";
            saldo -= PRECIO_CAFE;
            return "Café servido a " + TEMPERATURA_AGUA + " ºC";
        }

        public string PagarConTarjeta(string numeroTarjeta)
        {
            // Simulación: el TPV siempre acepta el pago
            saldo += PRECIO_CAFE;
            return Servir();
        }
    }
}
