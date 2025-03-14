// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Exceptions
{
    public class EnsureException : Exception
    {
        public EnsureException(string message) : base(message) { }
    }
}
