using ApriumResearch.TidyResult;
using Tradelens.Social.Domain.Posts;

namespace Tradelens.Social.Infrastructure;

public static class DbContextSeed
{
    /// <summary>
    /// Very quick seeding data for development purposes
    /// </summary>
    /// <param name="dbContext"></param>
    public static async Task SeedPostsAsync(SocialDbContext dbContext)
    {
        if (!dbContext.Posts.Any())
        {
            IList<Result<Post>> posts = [
                Post.Create(
                    parentPostId: null,
                    cashtags:
                    [
                        new Cashtag("SOFI"), new Cashtag("HOOD"), new Cashtag("UPST"), new Cashtag("COIN"),
                        new Cashtag("PYPL"), new Cashtag("AFRM")
                    ],
                    content:
                    "Quite bullish on financial services and lending thanks to increasing demand for personal and business loans.",
                    sentiment: new Sentiment("Bullish")
                )
            ];

            await dbContext.AddRangeAsync(posts);

            await dbContext.SaveChangesAsync();
        }
    }
}