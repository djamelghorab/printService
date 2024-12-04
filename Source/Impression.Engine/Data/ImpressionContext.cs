using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.EvotingConfig.Register;
using Impression.Business.EvotingPrint;
using Impression.Business.VotingCard;
using Impression.Generated.IndexRecordXml;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Impression.Engine.Data;

public class ImpressionContext
{
    public Dictionary<string, Generated.CommunesXml.Commune> Communes { get; set; }

    public CarteVoteConfig CarteVoteConfig { get; set; }

    public IndexRecord IndexRecord { get; set; }

    public CodeIndex CodeIndex { get; set; }


    private readonly ConcurrentDictionary<int, ContestBo> _contests = new();

    private const int _contestKey = 0;

    public void AddOrUpdateContest(ContestBo contestToAdd, Func<ContestBo, ContestBo> update)
    {
        _contests.AddOrUpdate(
            _contestKey,
            contestToAdd,
            (_, s) =>
            {
                return update(s);
            });
    }

    public ContestBo Contest
    {
        get
        {
            _contests.TryGetValue(_contestKey, out var scrutin);
            return scrutin;
        }
    }

    public ConcurrentDictionary<string, bool> EvotingConfigFilesRead { get; private set; } = new();

    public ConcurrentDictionary<string, bool> EvotingConfigFilesReadyToProcess { get; private set; } = new();

    public ConcurrentBag<VoterBo> Voters { get; private set; } = new();

    public int EvotingConfigFileCounter = 0;
}
