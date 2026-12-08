using System;
using System.Collections.Generic;
using ValidationCheck;
using Xunit;

namespace ValidationCheck.Tests
{
    public class FracTests
    {
        [Fact]
        public void Add_OneThirdPlusOneSixth_IsOneHalf()
        {
            Assert.Equal("1/2", new MyFrac(1, 3).Add(new MyFrac(1, 6)).ToString());
        }

        [Fact]
        public void Subtract_Works()
        {
            Assert.Equal("1/6", new MyFrac(1, 3).Subtract(new MyFrac(1, 6)).ToString());
        }

        [Fact]
        public void Multiply_Works()
        {
            Assert.Equal("1/18", new MyFrac(1, 3).Multiply(new MyFrac(1, 6)).ToString());
        }

        [Fact]
        public void Divide_Works()
        {
            Assert.Equal("2/1", new MyFrac(1, 3).Divide(new MyFrac(1, 6)).ToString());
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => new MyFrac(1, 3).Divide(new MyFrac(0, 5)));
        }

        [Fact]
        public void Constructor_ZeroDenominator_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => new MyFrac(1, 0));
        }

        [Fact]
        public void Constructor_NegativeDenominator_IsNormalized()
        {
            Assert.Equal("-7/8", new MyFrac(7, -8).ToString());
        }

        [Fact]
        public void Sort_OrdersFractions()
        {
            List<MyFrac> list = new List<MyFrac> { new MyFrac(1, 2), new MyFrac(-3, 4), new MyFrac(1, 3) };
            list.Sort();
            Assert.Equal("-3/4", list[0].ToString());
            Assert.Equal("1/3", list[1].ToString());
            Assert.Equal("1/2", list[2].ToString());
        }
    }
}
