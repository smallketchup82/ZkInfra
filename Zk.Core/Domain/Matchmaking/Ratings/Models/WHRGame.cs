using System;
using System.Collections.Generic;

namespace Zk.Core.Domain.Matchmaking.Ratings.Models;

public sealed class WHRGame
{
    public int Id { get; }
    public int Day { get; }

    public IReadOnlyList<WHRPlayer> WinnerPlayers { get; }
    public IReadOnlyList<IReadOnlyList<WHRPlayer>> LoserTeams { get; }

    // Maps player to the day they were in during this game
    public Dictionary<WHRPlayer, WHRPlayerDay> WinnerDays { get; } = new();
    public Dictionary<WHRPlayer, WHRPlayerDay> LoserDays { get; } = new();

    // Map player to the team index (0, 1, 2, etc.) for loser teams
    private readonly Dictionary<WHRPlayer, int> _loserPlayerFinder = new();

    public WHRGame(IReadOnlyList<WHRPlayer> winners, IReadOnlyList<IReadOnlyList<WHRPlayer>> losers, int day, int id)
    {
        Id = id;
        Day = day;
        WinnerPlayers = winners;
        LoserTeams = losers;

        for (int i = 0; i < LoserTeams.Count; i++)
        {
            foreach (var player in LoserTeams[i])
            {
                _loserPlayerFinder[player] = i;
            }
        }
    }

    public float GetPlayerWeight(WHRPlayer player)
    {
        bool isLoser = _loserPlayerFinder.TryGetValue(player, out int teamIndex);
        int teamSize = isLoser ? LoserTeams[teamIndex].Count : WinnerPlayers.Count;
        return 1.0f / teamSize;
    }

    // --- Gamma Calculations (Math Preserved) ---

    private float GetNaturalRatingSum(IEnumerable<WHRPlayer> players, IDictionary<WHRPlayer, WHRPlayerDay> dayMap)
    {
        float sum = 0;
        foreach (var p in players)
        {
            if (dayMap.TryGetValue(p, out var pd))
            {
                sum += pd.R * GetPlayerWeight(p);
            }
        }
        return sum;
    }

    private float GetWinnerGamma() => MathF.Exp(GetNaturalRatingSum(WinnerPlayers, WinnerDays));

    private float GetLosersGamma()
    {
        float sum = 0;
        for (int i = 0; i < LoserTeams.Count; i++)
        {
            sum += MathF.Exp(GetNaturalRatingSum(LoserTeams[i], LoserDays));
        }
        return sum;
    }

    public float GetOpponentsAdjustedGamma(WHRPlayer player)
    {
        float totalGamma = GetWinnerGamma() + GetLosersGamma();
        float myTeamGamma = GetAlliesAdjustedGamma(player, false);
        float result = totalGamma - myTeamGamma;

        if (result <= 0 || float.IsInfinity(result) || float.IsNaN(result))
            throw new ArithmeticException($"WHR: Gamma out of bounds for player {player.Id.Value}. Result: {result}");

        return result;
    }

    public float GetAlliesAdjustedGamma(WHRPlayer player, bool excludeMe = true)
    {
        bool isLoser = _loserPlayerFinder.TryGetValue(player, out int teamIndex);

        float naturalRating;
        if (isLoser)
        {
            naturalRating = GetNaturalRatingSum(LoserTeams[teamIndex], LoserDays);
            if (excludeMe)
                naturalRating -= LoserDays[player].R * GetPlayerWeight(player);
        }
        else
        {
            naturalRating = GetNaturalRatingSum(WinnerPlayers, WinnerDays);
            if (excludeMe)
                naturalRating -= WinnerDays[player].R * GetPlayerWeight(player);
        }

        float result = MathF.Exp(naturalRating);

        if (result <= 0 || float.IsInfinity(result) || float.IsNaN(result))
             throw new ArithmeticException($"WHR: Ally Gamma out of bounds for player {player.Id.Value}.");

        return result;
    }

    public float GetMyAdjustedGamma(WHRPlayer player)
    {
        float myNaturalRating = (WinnerDays.ContainsKey(player) ? WinnerDays[player].R : LoserDays[player].R)
                                * GetPlayerWeight(player);

        float result = MathF.Exp(myNaturalRating);

        if (result <= 0 || float.IsInfinity(result) || float.IsNaN(result))
             throw new ArithmeticException($"WHR: Self Gamma out of bounds for player {player.Id.Value}.");

        return result;
    }

    public bool IsLoser(WHRPlayer player) => _loserPlayerFinder.ContainsKey(player);

    public float GetWinProbability()
    {
        if (LoserDays.Count == 0 || WinnerDays.Count == 0)
        {
            foreach(var team in LoserTeams) foreach(var p in team) p.PreviewWHRGame(this);
            foreach(var p in WinnerPlayers) p.PreviewWHRGame(this);
        }

        float w = GetWinnerGamma();
        float l = GetLosersGamma();
        return w / (l + w);
    }

    public override int GetHashCode() => Id.GetHashCode();

    public override bool Equals(object? obj) => obj is WHRGame game && game.Id == Id;
}