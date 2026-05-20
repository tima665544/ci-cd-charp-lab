namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_ReturnsCorrectSum()
        {
           Calculator calc = new Calculator();
            int result = calc.Add(6, 5);
            Assert.Equal(11, result);
        }
    }
}
