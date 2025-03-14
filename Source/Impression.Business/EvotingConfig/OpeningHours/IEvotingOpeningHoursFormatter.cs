// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public interface IEvotingOpeningHoursFormatter
{
    string Format(string text, DateTime dateTimeFrom, DateTime dateTimeTo);
}