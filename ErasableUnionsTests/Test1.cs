using ErasableUnions;

namespace ErasableUnionsTests;

[TestClass]
public sealed class Test1
{
	[TestMethod]
	public void TestMethod1()
	{
		Union<int, double, string> union;

		union = 123;
		Assert.AreEqual("Integer: 123", TestSwitch(union));
		Assert.AreEqual(typeof(int), union.GetType());

		union = 456.789;
		Assert.AreEqual("Real: 456.789", TestSwitch(union));
		Assert.AreEqual(typeof(double), union.GetType());

		union = "ABC";
		Assert.AreEqual("Text: ABC", TestSwitch(union));
		Assert.AreEqual(typeof(string), union.GetType());
	}

	private static string TestSwitch(Union<int, double, string> union) =>
		union switch
		{
			int i => $"Integer: {i}",
			double d => $"Real: {d}",
			string s => $"Text: {s}",
		};
}
