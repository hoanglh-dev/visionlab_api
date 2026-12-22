using BusinessObject.Helpers;

namespace VisionLab.Api.Tests;

public class OwnershipTests
{
    [Theory]
    [InlineData("acc-1", "acc-1", false, true)]
    [InlineData("acc-1", "acc-2", false, false)]
    [InlineData("acc-1", "acc-2", true, true)]
    [InlineData(null, "acc-1", false, false)]
    [InlineData(null, "acc-1", true, true)]
    public void CanModify(string? ownerId, string userId, bool isAdmin, bool expected)
        => Assert.Equal(expected, Ownership.CanModify(ownerId, userId, isAdmin));
}
