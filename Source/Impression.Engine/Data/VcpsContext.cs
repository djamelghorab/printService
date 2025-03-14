// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.EvotingPrint;
using Impression.Business.VotingCard;
using Impression.Generated.IndexRecordXml;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Impression.Engine.Data;

public class VcpsContext
{
    public Dictionary<string, Generated.MunicipalitiesXml.Municipality> Municipalities { get; set; }

    public VotingCardConfig VotingCardConfig { get; set; }

    public IndexRecord IndexRecord { get; set; }

    public CodeIndex CodeIndex { get; set; }


    private readonly ConcurrentDictionary<int, ContestBo> _contests = new();

    private const int _contestKey = 0;

    public void AddOrUpdateContest(ContestBo contestToAdd, Func<ContestBo, ContestBo> update)
    {
        _contests.AddOrUpdate(
            _contestKey,
            contestToAdd,
            (_, contest) =>
            {
                return update(contest);
            });
    }

    public ContestBo Contest
    {
        get
        {
            _contests.TryGetValue(_contestKey, out var contest);
            return contest;
        }
    }

    public ConcurrentDictionary<string, bool> EvotingConfigFilesRead { get; private set; } = new();

    public ConcurrentDictionary<string, bool> EvotingConfigFilesReadyToProcess { get; private set; } = new();

    public ConcurrentBag<VoterBo> Voters { get; private set; } = [];

    public int EvotingConfigFileCounter { get; set; } = 0;
}
