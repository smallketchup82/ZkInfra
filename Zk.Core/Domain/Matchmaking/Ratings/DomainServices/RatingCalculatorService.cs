using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Zk.Core.Domain.Identity;
using Zk.Core.Domain.Matchmaking.Ratings.Models;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Matchmaking.Ratings.DomainServices;

public class RatingCalculatorService
{
    // Partition player models by Category to decouple Casual and Matchmaking calculations
    private readonly ConcurrentDictionary<RatingCategory, ConcurrentDictionary<AccountId, WHRPlayer>> _playerModels = new();

    // Partition map models by MapPollCategory to decouple CasualTeams, Coop, and FFA map math
    private readonly ConcurrentDictionary<MapPollCategory, ConcurrentDictionary<Guid, WHRPlayer>> _mapModels = new();

    public RatingCalculatorService()
    {
        foreach (RatingCategory category in Enum.GetValues(typeof(RatingCategory)))
        {
            _playerModels[category] = new ConcurrentDictionary<AccountId, WHRPlayer>();
        }

        foreach (MapPollCategory category in Enum.GetValues(typeof(MapPollCategory)))
        {
            _mapModels[category] = new ConcurrentDictionary<Guid, WHRPlayer>();
        }
    }

    // --- Account Rating Hooks ---

    public WHRPlayer GetOrAddPlayer(AccountId accountId, RatingCategory category)
    {
        return _playerModels[category].GetOrAdd(accountId, id => new WHRPlayer(id, category));
    }

    public void AddGameAndRunCalculations(WHRGame game, RatingCategory category, int currentDay)
    {
        foreach (var player in game.WinnerPlayers)
        {
            player.RunOneNewtonIteration(true, currentDay);
        }
        foreach (var team in game.LoserTeams)
        {
            foreach (var player in team)
            {
                player.RunOneNewtonIteration(true, currentDay);
            }
        }
    }

    // --- Map Rating Integration (Ported from legacy MapRatings.cs) ---

    public WHRPlayer GetOrAddMapAsPlayer(Guid resourceId, MapPollCategory category)
    {
        // Maps use the same WHRPlayer mathematical engine, instantiated with their pure resource Guid
        return _mapModels[category].GetOrAdd(resourceId, id => new WHRPlayer(id));
    }

    public void ProcessMapPollBatch(Guid pollId, MapPollCategory category, List<WHRMapPollOptionDto> options)
    {
        if (options == null || options.Count == 0) return;

        // Order options by descending votes to find winners and losers out of the poll context
        var sortedOptions = options.OrderByDescending(x => x.Votes).ToList();
        int maxVotes = sortedOptions[0].Votes;

        var winners = sortedOptions.Where(x => x.Votes == maxVotes)
                                   .Select(x => GetOrAddMapAsPlayer(x.ResourceId, category))
                                   .ToList();

        var losers = sortedOptions.Where(x => x.Votes != maxVotes)
                                  .Select(x => (IReadOnlyList<WHRPlayer>)new List<WHRPlayer> { GetOrAddMapAsPlayer(x.ResourceId, category) })
                                  .ToList();

        // If there are losers to compare against, build an immutable math game matrix item
        if (losers.Count > 0 && winners.Count > 0)
        {
            // Map polls operate at a singular unified time checkpoint (Day 0) as historical time deltas don't apply to pure vote logs
            var mapGame = new WHRGame(winners, losers, 0, pollId.GetHashCode());

            // Hydrate records into the timeline matrices
            foreach (var winner in winners) winner.AddWHRGame(mapGame);
            foreach (var team in losers) foreach (var loser in team) loser.AddWHRGame(mapGame);
        }
    }

    public void RunMapNewtonIterations(MapPollCategory category, int iterationsCount)
    {
        var activeMaps = _mapModels[category].Values;

        for (int i = 0; i < iterationsCount - 1; i++)
        {
            foreach (var map in activeMaps) map.RunOneNewtonIteration(false, 0);
        }
        foreach (var map in activeMaps) map.RunOneNewtonIteration(true, 0);
    }
}

/// <summary>
/// Flat data-transfer structure used to feed raw repository tracking entities into the service mapping engine.
/// </summary>
public record WHRMapPollOptionDto(Guid ResourceId, int Votes);