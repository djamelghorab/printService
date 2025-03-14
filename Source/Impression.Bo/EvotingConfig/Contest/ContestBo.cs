// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Bo.EvotingConfig.Contest
{
    public class ContestBo
    {
        public string ContestIdentification { get; set; }
        public DateTime Date { get; set; }
        public AuthorizationBo[] Authorizations { get; set; }
        public QuestionBo[] Questions { get; set; }
        public ElectionBo[] Elections { get; set; }
    }
}