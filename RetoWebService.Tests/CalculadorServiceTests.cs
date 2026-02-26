using ApesaPruebaBrandonNieto_WebService.Services;
using System;

using Xunit;

public class CalculadorServiceTests
{
    private readonly CalculadorService _service;

    public CalculadorServiceTests()
    {
        _service = new CalculadorService();
    }

    [Fact]
    public void suma_numeros_positivos()
    {
        
        int a = 5;
        int b = 3;

        
        int resultado = _service.Suma(a, b);

        
        Assert.Equal(8, resultado);
    }

    [Fact]
    public void suma_numeros_negativos()
    {
        int resultado = _service.Suma(-2, 3);
        Assert.Equal(1, resultado);
    }

    [Fact]
    public void suma_ceros()
    {
        int resultado = _service.Suma(0, 5);
        Assert.Equal(5, resultado);
    }
}