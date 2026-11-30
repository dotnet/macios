//
// Resource Bundling Tests
//
// Authors:
//	Sebastien Pouliot  <sebastien@xamarin.com>
//
// Copyright 2013 Xamarin Inc. All rights reserved.
//

using System.IO;
using System.Linq;

namespace BundledResources {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class ResourcesTest {

		[Test]
		public void Bundled ()
		{
			// files are extracted (by MonoDevelop) so we can see them in the file system
			// that's true for simulator or devices and whatever the linker settings are
			var dir = NSBundle.MainBundle.ResourcePath!;
			Assert.That (File.Exists (Path.Combine (dir, "basn3p08.png")), Is.True, "file-basn3p08.png");
			Assert.That (File.Exists (Path.Combine (dir, "basn3p08_with_loc.png")), Is.True, "file-basn3p08_with_loc.png");
			Assert.That (File.Exists (Path.Combine (dir, "xamvideotest.mp4")), Is.True, "xamvideotest.mp4");

			// resources are removed by the linker or an extra step (e.g. "link sdk" or "don't link") but that
			// extra step is done only on device (to keep the simulator builds as fast as possible)
			// Note: Also we need to remove the shared-dotnet.plist file from the list of resources if present
			// since normally it has been embedded in the app bundle manifest (and not as a resource)
			// unless we are running under the context of (bundle original resources).
			var resources = typeof (ResourcesTest).Assembly.GetManifestResourceNames ()
				.Where (r => !r.Contains ("shared-dotnet.plist"))
				.ToArray ();

#if __MACOS__ || __MACCATALYST__
			var isSimulator = false;
#else
			var isSimulator = Runtime.Arch != Arch.DEVICE;
#endif

			// In a hot-reload-compatible build, resource stripping is skipped for reloadable
			// (non-linked) user assemblies, because stripping would re-serialize the assembly and
			// break Hot Reload. So the bundled resources remain embedded unless this assembly was
			// linked (in which case it's re-saved regardless, and stripping still applies).
			AppContext.TryGetSwitch ("ObjCRuntime.Runtime.HotReloadCompatible", out var hotReloadCompatible);
			var hasResources = isSimulator || TestRuntime.IsNativeAOT || (hotReloadCompatible && !TestRuntime.IsLinkAll);
			if (!hasResources) {
				Assert.That (resources.Length, Is.EqualTo (0), "No resources");
			} else {
				var expectedResources = new string [] {
					"basn3p08.png",
					"basn3p08__with__loc.png",
					"xamvideotest.mp4",
				};
#if __MACOS__
				const string prefix = "__xammac";
#else
				const string prefix = "__monotouch";
#endif
				var oldPrefixed = expectedResources.Select (v => $"{prefix}_content_{v}").ToArray ();
				var newPrefixed = expectedResources.Select (v => $"{prefix}_item_BundleResource_{v}").ToArray ();
				Assert.That (resources, Is.EquivalentTo (oldPrefixed).Or.EquivalentTo (newPrefixed), "Resources");
			}
		}
	}
}
