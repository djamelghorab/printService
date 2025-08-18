// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Business.EvotingPrint;

public static class CodeIndexKey
{
    private static readonly string EmptyKey = "EMPTY";
    private static readonly string _template = "{0}::{1}::{2}::{3}";

    public static string CreateAnswerCodeIdentifierKey(
        string contestIdentification,
        string voteIdentification,
        string questionIdentification,
        string answerIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            voteIdentification,
            string.IsNullOrEmpty(questionIdentification) ? EmptyKey : questionIdentification,
            answerIdentification);

        return key;
    }

    public static string CreateListCodeIdentifierKey(
        string contestIdentification,
        string electionIdentification,
        string listIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            EmptyKey,
            listIdentification);

        return key;
    }

    public static string CreateCandidateCodeIdentifierKey(
        string contestIdentification,
        string electionIdentification,
        string listIdentification,
        string candidateListIdentification,
        int choiceReturnCodeIndex)
    {
        string optionIdentification = string.Format("{0}::option{1}",
            candidateListIdentification,
            choiceReturnCodeIndex);

        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            listIdentification,
            optionIdentification);

        return key;
    }

    public static string CreateCandidateCenteredCodeIdentifierKey(
        string contestIdentification,
        string electionIdentification,
        string candidateIdentification,
        int choiceReturnCode)
    {
        string optionIdentification = string.Format("{0}::option{1}",
            candidateIdentification,
            choiceReturnCode);

        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            EmptyKey,
            optionIdentification);

        return key;
    }

    public static string CreateCandidateCenteredCodeIdentifierKey(
        string contestIdentification,
        string electionIdentification,
        string candidateIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            EmptyKey,
            candidateIdentification);

        return key;
    }

    public static string CreatePartyCenteredCodeIdentifierKey(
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

    public static string CreatePartyCenteredEmptyCodeIdentifierKey(
    string contestIdentification,
    string electionIdentification,
    string emptyListIdentification,
    string emptyPositionIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            emptyListIdentification,
            emptyPositionIdentification);

        return key;
    }

    public static string CreateCandidateCandidateCenteredEmptyListCodeIdentifierKey(
        string contestIdentification,
        string electionIdentification,
        string emptyListIdentification,
        string emptyPositionIdentification)
    {
        string key = string.Format(
            _template,
            contestIdentification,
            electionIdentification,
            emptyListIdentification,
            emptyPositionIdentification);

        return key;
    }

    public static string CreateCandidateCodeOptionId(
        string codeIdentifierKey,
        int codeIdentifierKeyNumber)
    {
        string key = string.Format("{0}::option{1}",
            codeIdentifierKey,
            codeIdentifierKeyNumber);

        return key;
    }

    public static string CreateWriteInsCodeIdentifierKey(
        string contestIdentification,
        string electionIdentification,
        string writeInPositionIdentification)
    {
        string key = string.Format("{0}::{1}::{2}::{3}",
            contestIdentification,
            electionIdentification,
            "Write-Ins",
            writeInPositionIdentification);

        return key;
    }
}
