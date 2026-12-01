 using Xunit;

namespace Calculations.Test
{
    public class CalculatorTest
    {
        [Fact]
        public void TestAdd()
        {
            //Arrange
            Calculator obj = new Calculator();

            //Act
            int sum = obj.Add(5, 5);

            //Assert
            Assert.Equal(sum, 10);
        }

        [Fact]
        public void AddTwo_Decimal_numbers_returnSumWithTwoPlaces()
        {
            //Arrange
            Calculator obj = new Calculator();

            //Act
            // m indicates or denotes that the number is a decimal number.
            var response =  obj.sumDecimalNumber(1.5m, 1.2m);

            //Assert
            Assert.Equal(2.7m,response,1);
        }
    }
}
