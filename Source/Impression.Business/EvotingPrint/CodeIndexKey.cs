namespace Impression.Business.EvotingPrint;

public static class CodeIndexKey
{
    private static readonly string _template = "{0}::{1}::{2}::{3}";

    public static string Create(
        string contestIdentification,
        string electionOrVoteIdentification,
        string listOrQuestionIdentification,
        string optionIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionOrVoteIdentification,
            string.IsNullOrEmpty(listOrQuestionIdentification) ? "EMPTY" : listOrQuestionIdentification,
            optionIdentification);

        return key;
    }

    public static string CreateList(
        string contestIdentification,
        string electionIdentification,
        string listIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            "EMPTY",
            listIdentification);

        return key;
    }

    public static string CreateCandidateList(
        string contestIdentification,
        string electionIdentification,
        string listIdentification,
        string candidateListIdentification,
        int iChoiceCode)
    {
        string optionIdentification = string.Format("{0}::option{1}",
            candidateListIdentification,
            iChoiceCode);

        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            listIdentification,
            optionIdentification);

        return key;
    }

    public static string CreateCandidateCentered(
        string contestIdentification,
        string electionIdentification,
        string candidateIdentification,
        int iChoiceCode)
    {
        string optionIdentification = string.Format("{0}::option{1}",
            candidateIdentification,
            iChoiceCode);

        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            "EMPTY",
            optionIdentification);

        return key;
    }

    public static string CreatePartialCandidateList(
        string contestIdentification,
        string electionIdentification,
        string listIdentification,
        string candidateListIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            listIdentification,
            candidateListIdentification);

        return key;
    }

    public static string CreatePartialCandidateCentered(
        string contestIdentification,
        string electionIdentification,
        string candidateIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            "EMPTY",
            candidateIdentification);

        return key;
    }

    public static string CreatePartialCandidateBlancCentered(
        string contestIdentification,
        string electionIdentification,
        string listIdentification,
        string candidateIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            listIdentification,
            candidateIdentification);

        return key;
    }

    public static string CreateCandidate(
        string partialKey,
        int iChoiceCode)
    {
        string key = string.Format("{0}::option{1}",
            partialKey,
            iChoiceCode);

        return key;
    }

    public static string CreateWriteIns(
        string contestIdentification,
        string electionIdentification,
        string writeInCandidateIdentification)
    {
        string key = string.Format("{0}::{1}::{2}::{3}",
            contestIdentification,
            electionIdentification,
            "Write-Ins",
            writeInCandidateIdentification);

        return key;
    }
}
