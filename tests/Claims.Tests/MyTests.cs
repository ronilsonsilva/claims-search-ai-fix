namespace Claims.Tests;

// T3: write your tests here.
public class MyTests
{
    [Fact]
    public void Search_FindsPartialTextCaseInsensitively()
    {
        var ids = new ClaimsRepository(Db.CreateSeeded()).Search(1, "DENTAL").Select(c => c.Id).OrderBy(id => id);
        Assert.Equal(new long[] { 101, 103 }, ids);
    }

    [Fact]
    public void Search_PreservesApostrophes()
    {
        var claims = new ClaimsRepository(Db.CreateSeeded()).Search(1, "O'Brien");
        Assert.Equal(new long[] { 102 }, claims.Select(c => c.Id));
    }

    [Fact]
    public void Search_TreatsLikeWildcardsAsLiteralText()
    {
        var claims = new ClaimsRepository(Db.CreateSeeded()).Search(1, "100%");
        Assert.Equal(new long[] { 104 }, claims.Select(c => c.Id));
        Assert.Empty(new ClaimsRepository(Db.CreateSeeded()).Search(1, "100_"));
    }

    [Fact]
    public void Search_RejectsUnsupportedSortColumn()
    {
        var repo = new ClaimsRepository(Db.CreateSeeded());
        Assert.Throws<ArgumentException>(() => repo.Search(1, "City Pharmacy", "amount, id"));
    }
}
