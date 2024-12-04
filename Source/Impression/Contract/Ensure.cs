using Impression.Enums;
using System;

namespace Impression.Contract;

public static class Ensure
{
    public static void Fail(ErrorEnum errorCode)
    {
        throw new Exception(errorCode.ToString());
    }

    public static void IsNotNull(object notnull, ErrorEnum errorCode)
    {
        if (notnull == null)
        {
            Fail(errorCode);
        }
    }

    public static void IsNull(object shallBeNull, ErrorEnum errorCode)
    {
        if (shallBeNull != null)
        {
            Fail(errorCode);
        }
    }

    public static void IsNotNullOrEmpty(string notnull, ErrorEnum errorCode)
    {
        if (string.IsNullOrEmpty(notnull))
        {
            Fail(errorCode);
        }
    }

    public static void IsTrue(bool shouldBeTrue, ErrorEnum errorCode)
    {
        if (!shouldBeTrue)
        {
            Fail(errorCode);
        }
    }
}
