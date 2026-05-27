using Sasd.LanguageLearning.Application.Abstractions;
using Sasd.LanguageLearning.Domain.Enums;
using Sasd.LanguageLearning.Domain.Models;

namespace Sasd.LanguageLearning.Application.Services;

/// <summary>
/// Coordinates review state updates.
/// </summary>
public sealed class ReviewSchedulerService
{
    private readonly IReviewStateRepository _reviewStates;
    private readonly IClock _clock;

    /// <summary>
    /// Creates the scheduler service.
    /// </summary>
    public ReviewSchedulerService(IReviewStateRepository reviewStates, IClock clock)
    {
        _reviewStates = reviewStates;
        _clock = clock;
    }

    /// <summary>
    /// Returns all currently due review states.
    /// </summary>
    public Task<IReadOnlyList<ReviewState>> ListDueAsync(CancellationToken cancellationToken = default)
    {
        return _reviewStates.ListDueAsync(_clock.UtcNow, cancellationToken);
    }

    /// <summary>
    /// Applies a review rating and stores the changed state.
    /// </summary>
    public async Task<ReviewState> ApplyRatingAsync(Guid reviewStateId, ReviewRating rating, CancellationToken cancellationToken = default)
    {
        var state = await _reviewStates.GetByIdAsync(reviewStateId, cancellationToken)
            ?? throw new InvalidOperationException("The review state does not exist.");

        state.ApplyReview(rating, _clock.UtcNow);
        await _reviewStates.UpdateAsync(state, cancellationToken);
        return state;
    }
}
