// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.VotingCard;

public class DynamicDataMatrixCode
{
    public bool IsOutGoingMailDynamic { get; set; }
    public bool IsReturnMailDynamic { get; set; }
    public bool IsSwissAbroad { get; set; }
    public string ISOCountryCode { get; private set; }
    public string GroupUnit { get; private set; }
    public string OutgoingSenderInvoiceReferenceNumber { get; set; }
    public string ReturnSenderInvoiceReferenceNumber { get; set; }
    public string ReturnInstructions { get; private set; }
    public string VotingCardId { get; set; }

    public DynamicDataMatrixCode()
    {
        ISOCountryCode = "756"; //Post CH Ltd
        GroupUnit = "80"; // Domestic Letter
        ReturnInstructions = "000"; //Phase 1: static value
    }
}
