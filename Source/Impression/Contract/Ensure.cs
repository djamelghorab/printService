// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Exceptions;
using System.Linq;

namespace Impression.Contract;

public static class Ensure
{
    public static void Fail(Error errorCode)
    {
        throw new EnsureException(errorCode.ToString());
    }

    public static void IsNotNull(object checkedObject, Error errorCode)
    {
        if (checkedObject == null)
        {
            Fail(errorCode);
        }
    }

    public static void IsNull(object checkedObject, Error errorCode)
    {
        if (checkedObject != null)
        {
            Fail(errorCode);
        }
    }

    public static void IsNotNullNorEmpty(string checkedString, Error errorCode)
    {
        if (string.IsNullOrEmpty(checkedString))
        {
            Fail(errorCode);
        }
    }

    public static void IsTrue(bool checkedBool, Error errorCode)
    {
        if (!checkedBool)
        {
            Fail(errorCode);
        }
    }

    public static void IsNumericAndOfCorrectLength(string input, int length, Error errorCode)
    {
        if (string.IsNullOrEmpty(input) || input.Length != length || input.Any(c => !char.IsDigit(c)))
        {
            Fail(errorCode);
        }
    }

    public static void IsAlphanumericAndOfEnoughLength(string input, int length, Error errorCode)
    {
        if (string.IsNullOrEmpty(input) || input.Length < length || input.Any(c => !char.IsLetterOrDigit(c)))
        {
            Fail(errorCode);
        }
    }
}