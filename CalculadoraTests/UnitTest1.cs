using System;
using Xunit;
using Calculadora;

namespace CalculadoraTests
{
    public class UnitTest1
    {
        public CalculadoraService InitializeCalculadora()
        {
            string data = "02/02/2026";
            CalculadoraService calc = new CalculadoraService("02/02/2026");

            return calc;
        }

        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(4, 5, 9)]
        public void TestSum(int v1, int v2, int result)
        {
            CalculadoraService calc = InitializeCalculadora();

            int resultCalc = calc.Sum(v1, v2);

            Assert.Equal(result, resultCalc);
        }

        [Theory]
        [InlineData(1, 2, 2)]
        [InlineData(4, 5, 20)]
        public void TestMultiply(int v1, int v2, int result)
        {
            CalculadoraService calc = InitializeCalculadora();

            int resultCalc = calc.Multiply(v1, v2);

            Assert.Equal(result, resultCalc);
        }

        [Theory]
        [InlineData(6, 2, 3)]
        [InlineData(5, 5, 1)]
        public void TestDivide(int v1, int v2, int result)
        {
            CalculadoraService calc = InitializeCalculadora();

            int resultCalc = calc.Divide(v1, v2);

            Assert.Equal(result, resultCalc);
        }

        [Theory]
        [InlineData(6, 2, 4)]
        [InlineData(5, 5, 0)]
        public void TestSubtract(int v1, int v2, int result)
        {
            CalculadoraService calc = InitializeCalculadora();

            int resultCalc = calc.Subtract(v1, v2);

            Assert.Equal(result, resultCalc);
        }

        [Fact]
        public void TestDivisionByZero()
        {
            CalculadoraService calc = InitializeCalculadora();

            Assert.Throws<DivideByZeroException>(
                () => calc.Divide(3, 0)
            );
        }

        [Fact]
        public void TestHistory()
        {
            CalculadoraService calc = InitializeCalculadora();

            calc.Sum(1, 4);
            calc.Sum(1, 3);
            calc.Sum(4, 7);
            calc.Sum(7, 3);

            var lista = calc.History(); 

            Assert.NotEmpty(lista);
            Assert.Equal(3, lista.Count);
        }

    }
}
