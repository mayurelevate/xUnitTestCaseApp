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
    }
}
