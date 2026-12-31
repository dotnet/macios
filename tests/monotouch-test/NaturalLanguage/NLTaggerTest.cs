//
// Unit tests for NLTagger
//
// Copyright 2018 Microsoft Corp. All rights reserved.
//

using NaturalLanguage;

namespace MonoTouchFixtures.NaturalLanguage {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NLTaggerTest {

		const string Text = "The ripe taste of cheese improves with age, but it can not get younger nor shouldn't it.";

		[SetUp]
		public void SetUp ()
		{
			TestRuntime.AssertXcodeVersion (10, 0);
		}

		[Test]
		public void GetTag ()
		{
			using (var tagger = new NLTagger (NLTagScheme.Lemma) { String = Text })
			using (var tag = tagger.GetTag (0, NLTokenUnit.Word, NLTagScheme.Lemma, out var range)) {
				Assert.That (tagger.DominantLanguage, Is.EqualTo (NLLanguage.English), "DominantLanguage");
				Assert.That (range.Location, Is.EqualTo ((nint) 0), "Location");
				Assert.That (range.Length, Is.EqualTo ((nint) 3), "Length");
				// rdar https://trello.com/c/3oN5kuYk
				if (tag is not null)
					Assert.That (tag.ToString (), Is.EqualTo ("the"), "First word");
			}
		}

		[Test]
		public void GetTags ()
		{
			using (var tagger = new NLTagger (NLTagScheme.LexicalClass, NLTagScheme.Lemma) { String = Text }) {
				Assert.That (tagger.DominantLanguage, Is.EqualTo (NLLanguage.English), "DominantLanguage");
				var tags = tagger.GetTags (new NSRange (0, Text.Length), NLTokenUnit.Word, NLTagScheme.Lemma, NLTaggerOptions.OmitWhitespace | NLTaggerOptions.OmitPunctuation, out var ranges);
				Assert.That (tags.Length, Is.EqualTo (ranges.Length), "Length");
				foreach (var tag in tags)
					Assert.That (tag, Is.Not.Null, tag.ToString ());
			}
		}

		[Test]
		public void GetModels ()
		{
			TestRuntime.AssertXcodeVersion (11, 0);
			using (var tagger = new NLTagger (NLTagScheme.LexicalClass) { String = Text }) {
				foreach (var scheme in Enum.GetValues<NLTagScheme> ()) {
					var constant = ((NLTagScheme) scheme).GetConstant ();
					if (constant is null)
						continue; // can vary by SDK version
					Assert.That (tagger.GetModels (constant), Is.Empty, constant.ToString ());
				}
			}
		}

		[Test]
		public void GetTagProbabilities ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			const NLTagScheme scheme = NLTagScheme.LexicalClass;
			var nativeScheme = scheme.GetConstant () ?? throw new InvalidOperationException ("Missing lexical class tag scheme.");
			using var tagger = new NLTagger (scheme) { String = Text };
			using var native = tagger.GetNativeTagHypotheses (0, NLTokenUnit.Word, nativeScheme, 5);
			var probabilities = tagger.GetTagProbabilities (0, NLTokenUnit.Word, scheme, 5);
			Assert.That (probabilities, Is.Not.Empty);
			Assert.That (probabilities.Count, Is.EqualTo ((int) native.Count));
			foreach (var key in native.Keys) {
				var tag = key.ToString ();
				Assert.That (probabilities.Keys, Does.Contain (tag));
				Assert.That (probabilities [tag], Is.EqualTo (native [key]?.DoubleValue), tag);
			}
		}

		[Test]
		public void GetTagProbabilities_Range ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			const NLTagScheme scheme = NLTagScheme.LexicalClass;
			using var tagger = new NLTagger (scheme) { String = Text };
			var expected = tagger.GetTagProbabilities (0, NLTokenUnit.Word, scheme, 5);
			var probabilities = tagger.GetTagProbabilities (0, NLTokenUnit.Word, scheme, 5, out var range);
			Assert.That (probabilities, Is.EqualTo (expected));
			Assert.That (range.Location, Is.EqualTo ((nint) 0), "Location");
			Assert.That (range.Length, Is.EqualTo ((nint) 3), "Length");
		}

		[Test]
		public void GetTagProbabilities_InvalidScheme ()
		{
			TestRuntime.AssertXcodeVersion (12, TestRuntime.MinorXcode12APIMismatch);
			using var tagger = new NLTagger (NLTagScheme.LexicalClass) { String = Text };
			var invalidScheme = (NLTagScheme) int.MaxValue;
			Assert.Throws<ArgumentOutOfRangeException> (() => tagger.GetTagProbabilities (0, NLTokenUnit.Word, invalidScheme, 5));
			Assert.Throws<ArgumentOutOfRangeException> (() => tagger.GetTagProbabilities (0, NLTokenUnit.Word, invalidScheme, 5, out _));
		}
	}
}
