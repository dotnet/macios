// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Threading.Tasks;

using Network;

namespace MonoTouchFixtures.Network {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NWFramerTest {
		[Test]
		public void ParseInputWithoutData ()
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			var parsed = new TaskCompletionSource<(bool Success, int Length, bool Complete)> (TaskCreationOptions.RunContinuationsAsynchronously);
			var cancelled = new TaskCompletionSource<bool> (TaskCreationOptions.RunContinuationsAsynchronously);
			using var definition = NWProtocolDefinition.CreateFramerDefinition ("EmptyParseInput", NWFramerCreateFlags.Default, framer => {
				var length = -1;
				var complete = true;
				var success = framer.ParseInput (1, 1, Memory<byte>.Empty, (buffer, isComplete) => {
					length = buffer.Length;
					complete = isComplete;
					return 0;
				});
				parsed.TrySetResult ((success, length, complete));
				framer.PassThroughInput ();
				framer.PassThroughOutput ();
				return NWFramerStartResult.Ready;
			});
			using var options = NWFramer.CreateOptions<NWProtocolOptions> (definition);
			using var parameters = NWParameters.CreateUdp ();
			using (var stack = parameters.ProtocolStack)
				stack.PrependApplicationProtocol (options);
			using var endpoint = NWEndpoint.Create ("127.0.0.1", "9");
			using var connection = new NWConnection (endpoint, parameters);
			connection.SetQueue (DispatchQueue.DefaultGlobalQueue);
			connection.SetStateChangeHandler ((state, error) => {
				if (state == NWConnectionState.Cancelled)
					cancelled.TrySetResult (true);
				else if (state == NWConnectionState.Failed)
					parsed.TrySetException (new InvalidOperationException ($"Connection failed: {error}"));
			});
			connection.Start ();

			try {
				Assert.That (parsed.Task.Wait (TimeSpan.FromSeconds (10)), Is.True, "Parse timed out");
				Assert.That (parsed.Task.Result.Success, Is.False, "Not enough input");
				Assert.That (parsed.Task.Result.Length, Is.EqualTo (0), "Empty buffer");
				Assert.That (parsed.Task.Result.Complete, Is.False, "Input is not complete");
			} finally {
				connection.Cancel ();
				Assert.That (cancelled.Task.Wait (TimeSpan.FromSeconds (5)), Is.True, "Cancellation timed out");
			}
		}
	}
}
