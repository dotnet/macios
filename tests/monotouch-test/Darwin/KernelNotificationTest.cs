#if __MACOS__
using System.Diagnostics;

using Darwin;

namespace apitest {
	[TestFixture]
	[Preserve (AllMembers = true)]
	public class KernelNotificationTest {
		KernelEvent [] CreateEvents (Process process)
		{
			return new KernelEvent [] {
				new KernelEvent {
					Ident = (IntPtr) process.Id,
					Filter = EventFilter.Proc,
					Flags = EventFlags.Add,
					FilterFlags = FilterFlags.ProcExit,
				}
			};
		}

		[Test]
		public void KEvent ()
		{
			var sleep_duration = "0.05";
			// (KernelEvent[], KernelEvent[])
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					Assert.That (kqueue.KEvent (events, events), Is.GreaterThan (0), "kevent");
				}
			}

			// (KernelEvent[], KernelEvent[], TimeSpan?)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					Assert.That (kqueue.KEvent (events, events, TimeSpan.FromSeconds (5)), Is.EqualTo (1), "kevent");
				}
			}

			// (KernelEvent[], KernelEvent[], TimeSpan?)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					Assert.That (kqueue.KEvent (events, events, null), Is.EqualTo (1), "kevent");
				}
			}

			// (KernelEvent[], int, KernelEvent[], int, TimeSpec?)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					TimeSpec ts = new TimeSpec {
						Seconds = 5,
					};
					Assert.That (kqueue.KEvent (events, events.Length, events, events.Length, ts), Is.EqualTo (1), "kevent");
				}
			}

			// (KernelEvent[], int, KernelEvent[], int, TimeSpec?)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					Assert.That (kqueue.KEvent (events, events.Length, events, events.Length, null), Is.EqualTo (1), "kevent");
				}
			}

			// (KernelEvent[], int, KernelEvent[], int, ref TimeSpec)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					TimeSpec ts = new TimeSpec {
						Seconds = 5,
					};
					Assert.That (kqueue.KEvent (events, events.Length, events, events.Length, ts), Is.GreaterThan (0), "kevent");
				}
			}

			// (KernelEvent[], KernelEvent[], ref TimeSpec)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					Assert.That (kqueue.KEvent (events, events, TimeSpan.FromSeconds (5)), Is.GreaterThan (0), "kevent");
				}
			}

			// (KernelEvent[], int, KernelEvent[], int)
			using (var sleep = Process.Start ("/bin/sleep", sleep_duration)) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					Assert.That (kqueue.KEvent (events, events.Length, events, events.Length), Is.GreaterThan (0), "kevent");
				}
			}
		}

		[Test]
		public void KEventExceptions ()
		{
			using (var sleep = Process.Start ("/bin/sleep", "0")) {
				using (var kqueue = new KernelQueue ()) {
					var events = CreateEvents (sleep);
					var empty = new KernelEvent [0];

					Assert.Throws<ArgumentNullException> (() => kqueue.KEvent (null, events, null), "a1");
					Assert.Throws<ArgumentNullException> (() => kqueue.KEvent (events, null, null), "a2");
					Assert.Throws<ArgumentNullException> (() => kqueue.KEvent (null, null, null), "a3");
					var emptyEventList = Assert.Throws<ArgumentOutOfRangeException> (() => kqueue.KEvent (events, empty, null), "a4");
					Assert.That (emptyEventList.ParamName, Is.EqualTo ("eventList"), "a4 ParamName");
					Assert.That (emptyEventList.Message, Does.StartWith ("eventList must contain at least one element"), "a4 Message");
					var emptyChangeList = Assert.Throws<ArgumentOutOfRangeException> (() => kqueue.KEvent (empty, events, null), "a5");
					Assert.That (emptyChangeList.ParamName, Is.EqualTo ("changeList"), "a5 ParamName");
					Assert.That (emptyChangeList.Message, Does.StartWith ("changeList must contain at least one element"), "a5 Message");

					Assert.Throws<ArgumentNullException> (() => kqueue.KEvent (null, 1, events, 1, null), "b1");
					Assert.Throws<ArgumentNullException> (() => kqueue.KEvent (events, 1, null, 1, null), "b2");
					Assert.Throws<ArgumentNullException> (() => kqueue.KEvent (null, 1, null, 1, null), "b3");
					emptyEventList = Assert.Throws<ArgumentOutOfRangeException> (() => kqueue.KEvent (events, 1, empty, 1, null), "b4");
					Assert.That (emptyEventList.ParamName, Is.EqualTo ("eventList"), "b4 ParamName");
					Assert.That (emptyEventList.Message, Does.StartWith ("eventList must contain at least one element"), "b4 Message");
					emptyChangeList = Assert.Throws<ArgumentOutOfRangeException> (() => kqueue.KEvent (empty, 1, events, 1, null), "b5");
					Assert.That (emptyChangeList.ParamName, Is.EqualTo ("changeList"), "b5 ParamName");
					Assert.That (emptyChangeList.Message, Does.StartWith ("changeList must contain at least one element"), "b5 Message");
					Assert.That (Assert.Throws<ArgumentOutOfRangeException> (() => kqueue.KEvent (events, 1, events, 2, null)).ParamName, Is.EqualTo ("nEvents"), "b6");
					Assert.That (Assert.Throws<ArgumentOutOfRangeException> (() => kqueue.KEvent (events, 2, events, 1, null)).ParamName, Is.EqualTo ("nChanges"), "b7");
				}
			}
		}
	}
}
#endif // __MACOS__
