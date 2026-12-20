using Calculator.Core;

namespace Calculator.Core.Tests;

public class ExpressionHistoryTests
{
	[Fact]
	public void Browsing_preserves_the_unsubmitted_draft_and_stops_at_each_end()
	{
		var history = new ExpressionHistory();
		Assert.Null(history.Previous("draft"));
		history.Record("2 + 2");
		history.Record("x * 3");
		Assert.Equal("x * 3", history.Previous("unfinished + "));
		Assert.Equal("2 + 2", history.Previous("x * 3"));
		Assert.Null(history.Previous("2 + 2"));
		Assert.Equal("x * 3", history.Next());
		Assert.Equal("unfinished + ", history.Next());
		Assert.Null(history.Next());
	}

	[Fact]
	public void Submitting_an_edited_entry_restarts_browsing_at_the_newest_entry()
	{
		var history = new ExpressionHistory();
		history.Record("1");
		history.Previous("");
		history.Record("10");
		history.Record("10");
		history.Record("  ");
		Assert.Equal("10", history.Previous(""));
		Assert.Equal("1", history.Previous("10"));
		Assert.Null(history.Previous("1"));
	}
}
