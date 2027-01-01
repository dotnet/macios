// Copyright 2011 Xamarin Inc. All rights reserved

#if !MONOMAC

using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using CoreGraphics;
using UIKit;

namespace MonoTouchFixtures.UIKit {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class TableViewTest {

		[Test]
		public void InitWithFrame ()
		{
			var frame = new CGRect (10, 10, 100, 100);
			using (UITableView tv = new UITableView (frame)) {
				Assert.That (tv.Frame, Is.EqualTo (frame), "Frame");
			}
		}

		// https://github.com/dotnet/macios/issues/28005
		[Test]
		public void WeakDataSourceRetention ()
		{
			const int count = 10;
			var tableViews = new List<UITableView> ();
			var nativelyAssigned = new List<WeakReference> ();
			var managedAssigned = new List<WeakReference> ();
			var nativelyReplaced = new List<WeakReference> ();

			try {
				// Use a pool to make sure no source is kept alive by being autoreleased.
				using (var pool = new NSAutoreleasePool ()) {
					for (var i = 0; i < count; i++) {
						nativelyAssigned.Add (AssignDataSource (tableViews, true));
						managedAssigned.Add (AssignDataSource (tableViews, false));
						nativelyReplaced.Add (AssignDataSource (tableViews, false));
						AssignDataSourceNatively (tableViews [tableViews.Count - 1], new DataSource ());
					}
				}

				for (var i = 0; i < 5; i++) {
					GC.Collect ();
					GC.WaitForPendingFinalizers ();
					NSRunLoop.Main.RunUntil (NSDate.FromTimeIntervalSinceNow (0.05));
				}

				// Something on the stack might keep an object alive, so don't require every object to be collected.
				Assert.That (nativelyAssigned.Count (v => v.IsAlive), Is.LessThan (count), "Reading the property must not keep the value alive");
				Assert.That (managedAssigned.Count (v => v.IsAlive), Is.EqualTo (count), "Setting the property must keep the value alive");
				Assert.That (nativelyReplaced.Count (v => v.IsAlive), Is.LessThan (count), "Reading the property must release a value native code no longer uses");
			} finally {
				foreach (var tableView in tableViews)
					tableView.Dispose ();
			}
		}

		[MethodImpl (MethodImplOptions.NoInlining)]
		static WeakReference AssignDataSource (List<UITableView> tableViews, bool natively)
		{
			var tableView = new UITableView ();
			tableViews.Add (tableView);
			var source = new DataSource ();
			if (natively) {
				AssignDataSourceNatively (tableView, source);
			} else {
				tableView.WeakDataSource = source;
				Assert.That (tableView.WeakDataSource, Is.SameAs (source), "WeakDataSource");
			}
			return new WeakReference (source);
		}

		[MethodImpl (MethodImplOptions.NoInlining)]
		static void AssignDataSourceNatively (UITableView tableView, DataSource source)
		{
			using var key = new NSString ("dataSource");
			tableView.SetValueForKey (source, key);
			Assert.That (tableView.WeakDataSource, Is.SameAs (source), "WeakDataSource set natively");
		}

		class DataSource : UITableViewDataSource {
			public override nint RowsInSection (UITableView tableView, nint section) => 0;
			public override UITableViewCell GetCell (UITableView tableView, NSIndexPath indexPath) => new UITableViewCell ();
		}
	}
}

#endif // !MONOMAC
