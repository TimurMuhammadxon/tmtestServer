namespace OnlineTesting.Application.Common.Constants;

/// <summary>
/// Free trial granted automatically after registration (no subscription row needed).
/// Used both for access gating (SubscriptionChecker) and for the trial banner
/// (GetMySubscription) — keep them reading from this single source.
/// </summary>
public static class TrialPolicy
{
    public const int TrialDays = 3;
}
