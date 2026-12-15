
namespace CoreFoundation {
	/// <summary>Enumerates the results of a comparison.</summary>
	[Native]
	public enum CFComparisonResult : long {
		/// <summary>The first value is less than the second value.</summary>
		LessThan = -1,
		/// <summary>The values are equal.</summary>
		EqualTo = 0,
		/// <summary>The first value is greater than the second value.</summary>
		GreaterThan = 1,
	}
}
