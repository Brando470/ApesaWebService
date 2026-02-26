using ApesaPruebaBrandonNieto_WebService.Interfaces;

namespace ApesaPruebaBrandonNieto_WebService.Services
{
    public class CalculadorService : ICalculadorService
    {
        public int Suma(int numero1, int numero2)
        {
            return numero1 + numero2;
        }
    }
}
