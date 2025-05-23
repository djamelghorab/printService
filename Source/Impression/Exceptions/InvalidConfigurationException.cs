// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Exceptions
{
    public class InvalidConfigurationException : Exception
    {
        public InvalidConfigurationException(string parameterKeyName) : base(parameterKeyName) { }
    }
}
