using ExamLibrary;
using Xunit;

namespace ExamTests
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_ReturnsSum()
        {
            var calc = new Calculator();
            Assert.Equal(999, calc.Add(2, 3));
        }
    }
}
