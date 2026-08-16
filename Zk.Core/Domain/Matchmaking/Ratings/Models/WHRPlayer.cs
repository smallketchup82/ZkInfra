using System.Buffers;
using Zk.Core.Domain.Identity;
using Zk.Core.Enums;
using Zk.Core.Domain.Matchmaking;

namespace Zk.Core.Domain.Matchmaking.Ratings.Models;

public sealed class WHRPlayer
{
    public AccountId Id { get; private set; }
    public RatingCategory Category { get; private set; }

    private readonly List<WHRPlayerDay> _days = new();
    public IReadOnlyList<WHRPlayerDay> Days => _days;

    public float AverageElo { get; private set; } = float.NaN;
    public float AverageEloVariance { get; private set; } = float.NaN;
    public bool IsOnLadder { get; private set; }

    private readonly List<float> _sigma2 = new();
    private const float MaxRatingChange = 5f;

    public Guid ResourceId { get; private set; } = Guid.Empty;

    public WHRPlayer(AccountId id, RatingCategory category = RatingCategory.Casual)
    {
        Id = id;
        Category = category;
    }

    public WHRPlayer(Guid resourceId)
    {
        Id = new AccountId(Guid.Empty); // Controlled non-player marker
        ResourceId = resourceId;
        Category = RatingCategory.Casual;
    }

    public void RunOneNewtonIteration(bool updateCovariance, int currentDay)
    {
        if (_days.Count == 1)
        {
            int size = (_days[0].TotalGames + (_days[0].IsFirstDay ? 1 : 0)) * 4;
            float[] pool = ArrayPool<float>.Shared.Rent(size);
            try
            {
                Span<float> span = pool.AsSpan(0, size);
                _days[0].UpdateGameTerms(span);

                float first = _days[0].GetLogLikelihoodFirstDerivative(span);
                float second = _days[0].GetLogLikelihoodSecondDerivative(span);
                _days[0].R -= (first / second);
            }
            finally
            {
                ArrayPool<float>.Shared.Return(pool);
            }
            if (updateCovariance) UpdateRatingVariance(default, currentDay);
            return;
        }

        if (_days.Count > 1)
        {
            int n = _days.Count;
            int requiredLength = n * 12;
            float[] pooledArray = ArrayPool<float>.Shared.Rent(requiredLength);

            try
            {
                Span<float> workspace = pooledArray.AsSpan(0, requiredLength);

                var w = new NewtonWorkspace
                {
                    HessianDiag = workspace.Slice(0, n),
                    HessianSubDiag = workspace.Slice(n, n),
                    Gradient = workspace.Slice(2 * n, n),
                    LuLowerSubDiag = workspace.Slice(3 * n, n),
                    LuUpperDiag = workspace.Slice(4 * n, n),
                    LuUpperSuperDiag = workspace.Slice(5 * n, n),
                    CovDiag = workspace.Slice(6 * n, n),
                    CovSubDiag = workspace.Slice(7 * n, n),
                    HelperY = workspace.Slice(8 * n, n),
                    HelperX = workspace.Slice(9 * n, n),
                    HelperAp = workspace.Slice(10 * n, n),
                    HelperDp = workspace.Slice(11 * n, n)
                };

                UpdateByNDimNewton(ref w, n);

                if (updateCovariance)
                {
                    UpdateCovariance(ref w, n);
                    UpdateRatingVariance(w.CovDiag, currentDay);
                }
            }
            finally
            {
                ArrayPool<float>.Shared.Return(pooledArray);
            }
        }
    }

    private void UpdateSigma2()
    {
        if (_sigma2.Count > 0)
        {
            _sigma2[^1] = Math.Abs(_days[_sigma2.Count].Day - _days[_sigma2.Count - 1].Day) * MatchmakingConsts.NaturalRatingVariancePerDay(_days[_sigma2.Count - 1].TotalWeight) +
                          MatchmakingConsts.NATURAL_RATING_VARIANCE_PER_GAME * (_days[_sigma2.Count].TotalWeight - _days[_sigma2.Count - 1].TotalWeight);
        }

        for (int i = _sigma2.Count; i < _days.Count - 1; i++)
        {
            _sigma2.Add(Math.Abs(_days[i + 1].Day - _days[i].Day) * MatchmakingConsts.NaturalRatingVariancePerDay(_days[i].TotalWeight) +
                        MatchmakingConsts.NATURAL_RATING_VARIANCE_PER_GAME * (_days[i + 1].TotalWeight - _days[i].TotalWeight));
        }
    }

    private void UpdateByNDimNewton(ref NewtonWorkspace w, int n)
    {
        UpdateSigma2();

        int maxTerms = 0;
        foreach (var day in _days)
        {
            int size = (day.TotalGames + (day.IsFirstDay ? 1 : 0)) * 4;
            if (size > maxTerms) maxTerms = size;
        }
        float[] termsPool = ArrayPool<float>.Shared.Rent(maxTerms);

        try
        {
            Span<float> termsSpan = termsPool.AsSpan();

            if (n > 1)
            {
                for (int i = 1; i < n - 1; i++)
                {
                    int size = (_days[i].TotalGames + (_days[i].IsFirstDay ? 1 : 0)) * 4;
                    var slice = termsSpan.Slice(0, size);
                    _days[i].UpdateGameTerms(slice);
                    w.HessianDiag[i] = _days[i].GetLogLikelihoodSecondDerivative(slice) - 1.0f / _sigma2[i - 1] - 1.0f / _sigma2[i] - 0.001f;
                    w.Gradient[i] = _days[i].GetLogLikelihoodFirstDerivative(slice) - (_days[i].R - _days[i - 1].R) / _sigma2[i - 1] - (_days[i].R - _days[i + 1].R) / _sigma2[i];
                }

                int size0 = (_days[0].TotalGames + (_days[0].IsFirstDay ? 1 : 0)) * 4;
                var slice0 = termsSpan.Slice(0, size0);
                _days[0].UpdateGameTerms(slice0);
                w.HessianDiag[0] = _days[0].GetLogLikelihoodSecondDerivative(slice0) - 1.0f / _sigma2[0] - 0.001f;
                w.Gradient[0] = _days[0].GetLogLikelihoodFirstDerivative(slice0) - (_days[0].R - _days[1].R) / _sigma2[0];

                int sizeN = (_days[n - 1].TotalGames + (_days[n - 1].IsFirstDay ? 1 : 0)) * 4;
                var sliceN = termsSpan.Slice(0, sizeN);
                _days[n - 1].UpdateGameTerms(sliceN);
                w.HessianDiag[n - 1] = _days[n - 1].GetLogLikelihoodSecondDerivative(sliceN) - 1.0f / _sigma2[n - 2] - 0.001f;
                w.Gradient[n - 1] = _days[n - 1].GetLogLikelihoodFirstDerivative(sliceN) - (_days[n - 1].R - _days[n - 2].R) / _sigma2[n - 2];

                for (int i = 0; i < n - 1; i++)
                    w.HessianSubDiag[i] = 1.0f / _sigma2[i];
            }
        }
        finally
        {
            ArrayPool<float>.Shared.Return(termsPool);
        }

        w.LuUpperDiag[0] = w.HessianDiag[0];
        w.LuUpperSuperDiag[0] = w.HessianSubDiag[0];

        for (int i = 1; i < n; i++)
        {
            w.LuLowerSubDiag[i] = w.HessianSubDiag[i - 1] / w.LuUpperDiag[i - 1];
            w.LuUpperDiag[i] = w.HessianDiag[i] - w.LuLowerSubDiag[i] * w.LuUpperSuperDiag[i - 1];
            w.LuUpperSuperDiag[i] = w.HessianSubDiag[i];
        }

        w.HelperY[0] = w.Gradient[0];
        for (int i = 1; i < n; i++)
            w.HelperY[i] = w.Gradient[i] - w.LuLowerSubDiag[i] * w.HelperY[i - 1];

        w.HelperX[n - 1] = w.HelperY[n - 1] / w.LuUpperDiag[n - 1];
        for (int i = n - 2; i >= 0; i--)
            w.HelperX[i] = (w.HelperY[i] - w.LuUpperSuperDiag[i] * w.HelperX[i + 1]) / w.LuUpperDiag[i];

        for (int i = 0; i < n; i++)
        {
            if (float.IsNaN(w.HelperX[i]))
                throw new ArithmeticException($"WHR Algorithm generated a NaN rating change for player {Id.Value}. Matrix likely diverged.");

            _days[i].R -= Math.Max(-MaxRatingChange, Math.Min(MaxRatingChange, w.HelperX[i]));
        }
    }

    private void UpdateCovariance(ref NewtonWorkspace w, int n)
    {
        w.HelperDp[n - 1] = w.HessianDiag[n - 1];
        Span<float> bp = w.HelperX;
        Span<float> v = w.HelperY;

        bp[n - 1] = n >= 2 ? w.HessianSubDiag[n - 2] : 0;

        for (int i = n - 2; i >= 0; i--)
        {
            w.HelperAp[i] = w.HessianDiag[i] / w.HelperDp[i + 1];
            w.HelperDp[i] = w.HessianDiag[i] - w.HelperAp[i] * bp[i + 1];
            bp[i] = i > 0 ? w.HessianSubDiag[i - 1] : 0;
        }

        for (int i = 0; i < n - 1; i++)
            v[i] = w.HelperDp[i + 1] / (w.LuUpperSuperDiag[i] * bp[i + 1] - w.LuUpperDiag[i] * w.HelperDp[i + 1]);

        v[n - 1] = -1 / w.LuUpperDiag[n - 1];

        for (int i = 0; i < n; i++)
        {
            w.CovDiag[i] = v[i];
            if (i < n - 1)
            {
                w.CovSubDiag[i] = -1 * w.LuLowerSubDiag[i] * v[i];
            }
        }
    }

    private void UpdateRatingVariance(Span<float> covarianceDiagonal, int currentDay)
    {
        if (_days.Count > 0)
        {
            if (!covarianceDiagonal.IsEmpty)
            {
                for (int i = 0; i < _days.Count; i++)
                    _days[i].NaturalRatingVariance = covarianceDiagonal[i];
            }

            UpdateLadderRatings(currentDay);
        }
    }

    public void UpdateLadderRatings(int currentDay)
    {
        float avgEloCalc = 0;
        float weightSum = 0;
        float varSum = 0;

        int minAveDay = currentDay - MatchmakingConsts.LadderAverageDays;
        int minActiveDay = currentDay - MatchmakingConsts.LadderActivityDays;

        if (Category != RatingCategory.MatchMaking)
        {
            minAveDay = minActiveDay;
        }

        IsOnLadder = false;

        for (int i = 0; i < _days.Count; i++)
        {
            if (_days[i].Weight > 0 && _days[i].Day >= minAveDay)
            {
                IsOnLadder = true;
            }

            if (_days[i].Day >= minAveDay)
            {
                weightSum += _days[i].Weight;
                varSum += _days[i].Weight * _days[i].GetEloStdev() * _days[i].GetEloStdev();
                avgEloCalc += _days[i].GetElo() * _days[i].Weight;
            }
        }

        if (weightSum > 0)
        {
            AverageElo = avgEloCalc / weightSum;
            AverageEloVariance = varSum / weightSum;
        }
    }

    public void AddWHRGame(WHRGame game)
    {
        if (_days.Count == 0 || _days[^1].Day != game.Day)
        {
            var newDay = new WHRPlayerDay(this, game.Day);
            if (_days.Count == 0)
            {
                newDay.IsFirstDay = true;
                newDay.TotalGames = 2;
                newDay.SetGamma(1);
                newDay.NaturalRatingVariance = 10;
            }
            else
            {
                newDay.TotalWeight = _days[^1].TotalWeight;
                newDay.TotalGames = _days[^1].TotalGames;
                newDay.SetGamma(_days[^1].GetGamma());
                newDay.NaturalRatingVariance = _days[^1].NaturalRatingVariance + (float)Math.Sqrt(game.Day - _days[^1].Day) * MatchmakingConsts.NaturalRatingVariancePerDay(_days[^1].TotalWeight);
            }
            _days.Add(newDay);
        }

        if (game.IsLoser(this))
            game.LoserDays[this] = _days[^1];
        else
            game.WinnerDays[this] = _days[^1];

        _days[^1].AddWHRGame(game);
    }

    public void PreviewWHRGame(WHRGame game)
    {
        WHRPlayerDay d;
        int insertAfterDay = FindDayBefore(game.Day);

        if (_days.Count == 0 || _days[insertAfterDay].Day != game.Day)
        {
            var newDay = new WHRPlayerDay(this, game.Day);
            if (_days.Count == 0)
            {
                newDay.IsFirstDay = true;
                newDay.SetGamma(1);
            }
            else
            {
                newDay.SetGamma(_days[insertAfterDay].GetGamma());
            }
            d = newDay;
        }
        else
        {
            d = _days[insertAfterDay];
        }

        if (game.IsLoser(this))
            game.LoserDays[this] = d;
        else
            game.WinnerDays[this] = d;
    }

    public void RemoveWHRGame(WHRGame game)
    {
        int dayIndex = FindDayBefore(game.Day);
        var day = _days[dayIndex];

        if (day.Day != game.Day || !(day.WonGames.Contains(game) || day.LostGames.Contains(game)))
        {
            throw new InvalidOperationException($"Cannot remove game {game.Id}: Event not found in historical timeline for player {Id.Value}.");
        }

        day.RemoveWHRGame(game);

        if (!day.IsFirstDay && day.WonGames.Count + day.LostGames.Count == 0)
            _days.RemoveAt(dayIndex);
    }

    private int FindDayBefore(int date)
    {
        int min = 0;
        int max = _days.Count;

        while (max - min > 1)
        {
            int mid = (max + min) >> 1;
            if (_days[mid].Day <= date)
                min = mid;
            else
                max = mid;
        }
        return min;
    }

    private ref struct NewtonWorkspace
    {
        public Span<float> HessianDiag, HessianSubDiag, Gradient, LuLowerSubDiag, LuUpperDiag, LuUpperSuperDiag, CovDiag, CovSubDiag, HelperY, HelperX, HelperAp, HelperDp;
    }
}