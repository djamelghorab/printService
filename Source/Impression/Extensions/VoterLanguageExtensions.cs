using Impression.Enums;

namespace Impression.Extensions
{
    public static class VoterLanguageExtensions
    {
        public static string ToIsoString(this VoterLanguage voterLanguage)
        {
            return voterLanguage switch
            {
                VoterLanguage.German => "de",
                VoterLanguage.French => "fr",
                VoterLanguage.Italian => "it",
                VoterLanguage.Romansh => "rm",
                _ => null,
            };
        }

    }
}
