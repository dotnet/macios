// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

#nullable enable

using System.Collections.Generic;

using NaturalLanguage;

namespace MonoTouchFixtures.NaturalLanguage {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NLModelTest {
		sealed class TestModel : NLModel {
			public bool ReuseTokenHypotheses { get; init; }

			public TestModel () : base (NSObjectFlag.Empty)
			{
			}

			static NSDictionary<NSString, NSNumber> CreateHypotheses (double positive, double negative)
			{
				using var positiveLabel = new NSString ("positive");
				using var negativeLabel = new NSString ("negative");
				using var positiveScore = NSNumber.FromDouble (positive);
				using var negativeScore = NSNumber.FromDouble (negative);
				return NSDictionary<NSString, NSNumber>.FromObjectsAndKeys ([positiveScore, negativeScore], [positiveLabel, negativeLabel]);
			}

			public override NSDictionary<NSString, NSNumber> GetNativePredictedLabelHypotheses (string text, nuint maximumCount)
			{
				return CreateHypotheses (0.75, 0.25);
			}

			public override NSDictionary<NSString, NSNumber> [] GetNativePredictedLabelHypotheses (string [] tokens, nuint maximumCount)
			{
				if (ReuseTokenHypotheses) {
					var hypotheses = CreateHypotheses (0.75, 0.25);
					return [hypotheses, hypotheses];
				}
				return [CreateHypotheses (0.75, 0.25), CreateHypotheses (0.125, 0.875)];
			}
		}

		[Test]
		public void GetPredictedLabelProbabilities ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			using var model = new TestModel ();
			Assert.That (model.GetPredictedLabelProbabilities ("good", 2), Is.EqualTo (new Dictionary<string, double> {
				{ "positive", 0.75 },
				{ "negative", 0.25 },
			}));
		}

		[Test]
		public void GetPredictedLabelProbabilities_Tokens ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			using var model = new TestModel ();
			Assert.That (model.GetPredictedLabelProbabilities (["good", "bad"], 2), Is.EqualTo (new [] {
				new Dictionary<string, double> { { "positive", 0.75 }, { "negative", 0.25 } },
				new Dictionary<string, double> { { "positive", 0.125 }, { "negative", 0.875 } },
			}));
		}

		[Test]
		public void GetPredictedLabelProbabilities_SharedTokenHypotheses ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			using var model = new TestModel { ReuseTokenHypotheses = true };
			var expected = new Dictionary<string, double> { { "positive", 0.75 }, { "negative", 0.25 } };
			Assert.That (model.GetPredictedLabelProbabilities (["good", "fine"], 2), Is.EqualTo (new [] { expected, expected }));
		}
	}
}
