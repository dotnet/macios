// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Threading.Tasks;

using Network;

namespace MonoTouchFixtures.Network {

	[TestFixture]
	[Preserve (AllMembers = true)]
	public class NWFramerTest {
		[TestCase (true)]
		[TestCase (false)]
		public void ParseOutputAdvancesCursor (bool hasMessage)
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			var output = new TaskCompletionSource<(bool HasMessage, bool Complete, bool FirstParsed, byte [] First, bool SecondParsed, byte [] Second)> (TaskCreationOptions.RunContinuationsAsynchronously);
			var cancelled = new TaskCompletionSource<bool> (TaskCreationOptions.RunContinuationsAsynchronously);
			using var definition = NWProtocolDefinition.CreateFramerDefinition ("ParseOutput", NWFramerCreateFlags.Default, framer => {
				framer.InputHandler = _ => 0;
				framer.OutputHandler = (outputFramer, message, length, isComplete) => {
					if (length != 6) {
						output.TrySetException (new InvalidOperationException ($"Unexpected output length: {length}"));
						return;
					}

					byte [] first = [];
					byte [] second = [];
					var firstParsed = outputFramer.ParseOutput (3, 3, new byte [3], (buffer, _) => first = buffer.ToArray ());
					var secondParsed = outputFramer.ParseOutput (3, 3, new byte [3], (buffer, _) => second = buffer.ToArray ());
					output.TrySetResult ((message is not null, isComplete, firstParsed, first, secondParsed, second));
				};
				return NWFramerStartResult.Ready;
			});
			using var options = NWFramer.CreateOptions<NWProtocolOptions> (definition);
			using var parameters = NWParameters.CreateUdp ();
			using (var stack = parameters.ProtocolStack)
				stack.PrependApplicationProtocol (options);
			using var context = hasMessage ? new NWContentContext ("ParseOutput") : null;
			if (context is not null) {
				using var message = NWFramerMessage.Create (definition);
				context.SetMetadata (message);
			}
			using var endpoint = NWEndpoint.Create ("127.0.0.1", "9");
			using var connection = new NWConnection (endpoint, parameters);
			connection.SetQueue (DispatchQueue.DefaultGlobalQueue);
			connection.SetStateChangeHandler ((state, error) => {
				if (state == NWConnectionState.Ready) {
					connection.Send (new byte [] { 1, 2, 3, 4, 5, 6 }, context ?? NWContentContext.DefaultMessage, true, sendError => {
						if (sendError is not null)
							output.TrySetException (new InvalidOperationException ($"Send failed: {sendError}"));
					});
				} else if (state == NWConnectionState.Cancelled) {
					cancelled.TrySetResult (true);
				} else if (state == NWConnectionState.Failed) {
					output.TrySetException (new InvalidOperationException ($"Connection failed: {error}"));
				}
			});
			connection.Start ();

			try {
				Assert.That (output.Task.Wait (TimeSpan.FromSeconds (10)), Is.True, "Output timed out");
				var result = output.Task.Result;
				Assert.That (result.HasMessage, Is.EqualTo (hasMessage), "Message");
				Assert.That (result.Complete, Is.True, "Complete");
				Assert.That (result.FirstParsed, Is.True, "First parse");
				Assert.That (result.First, Is.EqualTo (new byte [] { 1, 2, 3 }), "First bytes");
				Assert.That (result.SecondParsed, Is.True, "Second parse");
				Assert.That (result.Second, Is.EqualTo (new byte [] { 4, 5, 6 }), "Second bytes");
			} finally {
				connection.Cancel ();
				var didCancel = cancelled.Task.Wait (TimeSpan.FromSeconds (5));
				if (!didCancel) {
					connection.ForceCancel ();
					didCancel = cancelled.Task.Wait (TimeSpan.FromSeconds (5));
				}
				Assert.That (didCancel, Is.True, "Cancellation timed out");
			}
		}
	}
}
