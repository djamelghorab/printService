// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Exceptions;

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
}
