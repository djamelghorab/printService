using System;

namespace Impression.Exceptions
{
    public class EnsureException : Exception
    {
        public EnsureException(string message) : base(message) { }
    }
}
