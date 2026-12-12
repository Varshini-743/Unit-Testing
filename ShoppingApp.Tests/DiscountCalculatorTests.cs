
using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        // Test 1: Standard Discount
        [Fact]
        public void CalculateFinalPrice_ValidDiscount_Returns900()
        {
            // Arrange
            DiscountCalculator calculator = new DiscountCalculator();

            // Act
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            // Assert
            Assert.Equal(900, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void CalculateFinalPrice_ZeroDiscount_ReturnsOriginalPrice()
        {
            // Arrange
            DiscountCalculator calculator = new DiscountCalculator();

            // Act
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            // Assert
            Assert.Equal(1000, result);
        }

        // Test 3: Invalid Discount Exception
        [Fact]
        public void CalculateFinalPrice_InvalidDiscount_ThrowsArgumentException()
        {
            // Arrange
            DiscountCalculator calculator = new DiscountCalculator();

            // Act and Assert
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }
    }
}
