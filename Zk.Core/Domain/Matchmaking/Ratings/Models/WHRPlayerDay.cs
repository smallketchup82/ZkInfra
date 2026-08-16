using System;
using System.Collections.Generic;
using Zk.Core.Domain.Matchmaking;

namespace Zk.Core.Domain.Matchmaking.Ratings.Models;

public sealed class WHRPlayerDay
{
    private readonly List<WHRGame> _wonGames = new();
    private readonly List<WHRGame> _lostGames = new();

    public int Day { get; }
    public WHRPlayer WHRPlayer { get; }
    public bool IsFirstDay { get; set; } = false;

    public float TotalWeight { get; set; }
    public float Weight { get; set; }
    public int TotalGames { get; set; }

    public IReadOnlyList<WHRGame> WonGames => _wonGames;
    public IReadOnlyList<WHRGame> LostGames => _lostGames;

    public float R { get; set; }
    public float NaturalRatingVariance { get; set; }

    private const int Terms = 4;

    public WHRPlayerDay(WHRPlayer player, int day)
    {
        WHRPlayer = player;
        Day = day;
    }

    public float GetEloStdev() =>
        (float)Math.Sqrt(NaturalRatingVariance / MatchmakingConsts.ELO_TO_NATURAL_RATING_MULTIPLIER_SQUARED);

    public void SetGamma(float gamma) => R = (float)Math.Log(gamma);
    public float GetGamma() => (float)Math.Exp(R);
    public float GetNaturalRating() => R;
    public void SetElo(float elo) => R = elo * ((float)Math.Log(10) / 400.0f);
    public float GetElo() => (R * 400.0f) / ((float)Math.Log(10));

    public void UpdateGameTerms(Span<float> buffer)
    {
        int i = GetWonStartIndex() * Terms;

        foreach (var game in _wonGames)
        {
            buffer[i++] = game.GetAlliesAdjustedGamma(WHRPlayer);
            buffer[i++] = game.GetOpponentsAdjustedGamma(WHRPlayer);
            buffer[i++] = game.GetMyAdjustedGamma(WHRPlayer);
            buffer[i++] = game.GetPlayerWeight(WHRPlayer);
        }

        foreach (var game in _lostGames)
        {
            buffer[i++] = game.GetAlliesAdjustedGamma(WHRPlayer);
            buffer[i++] = game.GetOpponentsAdjustedGamma(WHRPlayer);
            buffer[i++] = game.GetMyAdjustedGamma(WHRPlayer);
            buffer[i++] = game.GetPlayerWeight(WHRPlayer);
        }

        if (IsFirstDay)
        {
            buffer[i++] = 1f;
            buffer[i++] = 1f;
            buffer[i++] = GetGamma();
            buffer[i++] = 1f;
        }
    }

    public float GetLogLikelihoodSecondDerivative(ReadOnlySpan<float> termsBuffer)
    {
        float sum = 0.0f;
        int startIndex = GetWonStartIndex() * Terms;
        int endIndex = GetLostEndIndex() * Terms;

        for (int i = startIndex; i < endIndex; i += Terms)
        {
            float ally = termsBuffer[i];
            float other = termsBuffer[i + 1];
            float my = termsBuffer[i + 2];
            float weight = termsBuffer[i + 3];

            sum -= (weight * ally * weight * other * my) / MathF.Pow(ally * my + other, 2);
        }
        return sum;
    }

    public float GetLogLikelihoodFirstDerivative(ReadOnlySpan<float> termsBuffer)
    {
        float tally = 0.0f;
        int wonEnd = GetWonEndIndex() * Terms;
        int startIndex = GetWonStartIndex() * Terms;
        int lostEnd = GetLostEndIndex() * Terms;

        for (int i = startIndex + 3; i < wonEnd; i += Terms)
        {
            tally += termsBuffer[i];
        }

        for (int i = startIndex; i < lostEnd; i += Terms)
        {
            float ally = termsBuffer[i];
            float other = termsBuffer[i + 1];
            float my = termsBuffer[i + 2];
            float weight = termsBuffer[i + 3];

            tally -= (weight * ally * my) / (ally * my + other);
        }
        return tally;
    }

    public void AddWHRGame(WHRGame game)
    {
        float weight = game.GetPlayerWeight(WHRPlayer);
        TotalWeight += weight;
        Weight += weight;
        TotalGames++;

        if (game.WinnerPlayers.Contains(WHRPlayer))
        {
            _wonGames.Add(game);
        }
        else if (game.IsLoser(WHRPlayer))
        {
            _lostGames.Add(game);
        }
    }

    public void RemoveWHRGame(WHRGame game)
    {
        _wonGames.Remove(game);
        _lostGames.Remove(game);
    }

    public void UpdateByOneDimensionalNewton()
    {
        float first = GetLogLikelihoodFirstDerivative(default);
        float second = GetLogLikelihoodSecondDerivative(default);
        R -= (first / second);
    }

    private int GetWonStartIndex() => (TotalGames - _wonGames.Count - _lostGames.Count - (IsFirstDay ? 2 : 0));
    private int GetLostEndIndex() => TotalGames;
    private int GetWonEndIndex() => (TotalGames - _lostGames.Count - (IsFirstDay ? 1 : 0));
}