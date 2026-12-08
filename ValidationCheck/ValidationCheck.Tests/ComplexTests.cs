using System;
using ValidationCheck;
using Xunit;

namespace ValidationCheck.Tests
{
    public class ComplexTests
    {
        [Fact]
        public void Add_Works()
        {
            Assert.Equal("2+9i", new MyComplex(1, 3).Add(new MyComplex(1, 6)).ToString());
        }

        [Fact]
        public void Subtract_Works()
        {
            Assert.Equal("0-3i", new MyComplex(1, 3).Subtract(new MyComplex(1, 6)).ToString());
        }

        [Fact]
        public void Multiply_Works()
        {
            Assert.Equal("-8+6i", new MyComplex(1, 3).Multiply(new MyComplex(1, 3)).ToString());
        }

        [Fact]
        public void Divide_Works()
        {
            // (1+3i)/(1+3i) = 1
            Assert.Equal("1+0i", new MyComplex(1, 3).Divide(new MyComplex(1, 3)).ToString());
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => new MyComplex(1, 3).Divide(new MyComplex(0, 0)));
        }
    }
}
