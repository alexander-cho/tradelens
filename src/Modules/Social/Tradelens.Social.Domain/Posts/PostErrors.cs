using ApriumResearch.TidyResult;

namespace Tradelens.Social.Domain.Posts;

public static class PostErrors
{
    public static Error EmptyContent =>
        new("Error.EmptyContent", "Post content cannot be empty");

    public static Error MaxCashtagsPerPostLimitExceeded =>
        new("Error.MaxCashtagsPerPostLimitExceeded", "Cannot have more than 5 cashtags");

    public static Error MinimumContentLengthNotMet =>
        new("Error.MinimumContentLengthNotMet", "Post must be at least 50 characters");

    public static Error CannotDeletePastTime =>
        new("Error.CannotDeletePastTime", "Cannot delete post more than 5 minutes after creating");
}