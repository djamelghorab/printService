// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Business.EvotingConfig.DateFormatter;

public interface IDateTimeFormatter
{
    string Format(string text, DateTime dateTime, string language);
}