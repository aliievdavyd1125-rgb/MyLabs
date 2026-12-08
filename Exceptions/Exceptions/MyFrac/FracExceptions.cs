using System;

namespace Exceptions.MyFrac
{
    public class FracException : Exception
    {
        public FracException(string message) : base(message) { }
    }

    public class InvalidFracValueException : FracException
    {
        public InvalidFracValueException(string message) : base(message) { }
    }

    public class EmptyNumException : InvalidFracValueException
    {
        public EmptyNumException(string message) : base(message) { }
    }

    public class DenomDivideByZeroException : InvalidFracValueException
    {

        public DenomDivideByZeroException(string message)
            : base(message) { }
      
    }

    public class FracOverflowException : FracException
    {
        public FracOverflowException(string message) : base(message) { }
    }
}
