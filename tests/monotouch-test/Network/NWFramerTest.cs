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

		[Test]
		public void ParseOutputWithoutData ()
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			var parsed = new TaskCompletionSource<(int Length, nuint MessageLength)> (TaskCreationOptions.RunContinuationsAsynchronously);
			var cancelled = new TaskCompletionSource<bool> (TaskCreationOptions.RunContinuationsAsynchronously);
			using var definition = NWProtocolDefinition.CreateFramerDefinition ("EmptyParseOutput", NWFramerCreateFlags.Default, framer => {
				framer.InputHandler = inputFramer => 0;
				framer.OutputHandler = (outputFramer, message, messageLength, isComplete) => {
					var length = -1;
					outputFramer.ParseOutput (1, 1, Memory<byte>.Empty, (buffer, isComplete) => {
						length = buffer.Length;
					});
					parsed.TrySetResult ((length, messageLength));
				};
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
				if (state == NWConnectionState.Ready)
					connection.Send (new byte [0], NWContentContext.DefaultMessage, true, sendError => { });
				else if (state == NWConnectionState.Cancelled)
					cancelled.TrySetResult (true);
				else if (state == NWConnectionState.Failed)
					parsed.TrySetException (new InvalidOperationException ($"Connection failed: {error}"));
			});
			connection.Start ();

			try {
				Assert.That (parsed.Task.Wait (TimeSpan.FromSeconds (10)), Is.True, "Parse timed out");
				Assert.That (parsed.Task.Result.MessageLength, Is.EqualTo ((nuint) 0), "Message length");
				Assert.That (parsed.Task.Result.Length, Is.EqualTo (0), "Empty buffer");
			} finally {
				connection.Cancel ();
				Assert.That (cancelled.Task.Wait (TimeSpan.FromSeconds (5)), Is.True, "Cancellation timed out");
			}
		}

		[TestCase (true)]
		[TestCase (false)]
		public void OutputHandler (bool hasMessage)
		{
			TestRuntime.AssertXcodeVersion (11, 0);

			var output = new TaskCompletionSource<(NWFramerMessage? Message, nuint Length, bool Complete)> (TaskCreationOptions.RunContinuationsAsynchronously);
			var sendCompleted = new TaskCompletionSource<bool> (TaskCreationOptions.RunContinuationsAsynchronously);
			var cancelled = new TaskCompletionSource<bool> (TaskCreationOptions.RunContinuationsAsynchronously);
			using var definition = NWProtocolDefinition.CreateFramerDefinition ("OutputHandler", NWFramerCreateFlags.Default, framer => {
				framer.InputHandler = inputFramer => 0;
				framer.OutputHandler = (outputFramer, message, length, isComplete) => {
					output.TrySetResult ((message, length, isComplete));
				};
				// The framer is borrowed, so disposing our wrapper must not release the native framer.
				framer.Dispose ();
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
				if (state == NWConnectionState.Ready) {
					if (hasMessage) {
						using var message = NWFramerMessage.Create (definition);
						using var context = new NWContentContext ("OutputHandler");
						context.SetMetadata (message);
						connection.Send (new byte [] { 1, 2, 3 }, context, true, sendError => {
							if (sendError is null)
								sendCompleted.TrySetResult (true);
							else
								sendCompleted.TrySetException (new InvalidOperationException ($"Send failed: {sendError}"));
						});
					} else {
						connection.Send (new byte [] { 1, 2, 3 }, NWContentContext.DefaultMessage, true, sendError => {
							if (sendError is null)
								sendCompleted.TrySetResult (true);
							else
								sendCompleted.TrySetException (new InvalidOperationException ($"Send failed: {sendError}"));
						});
					}
				} else if (state == NWConnectionState.Cancelled)
					cancelled.TrySetResult (true);
				else if (state == NWConnectionState.Failed) {
					output.TrySetException (new InvalidOperationException ($"Connection failed: {error}"));
					sendCompleted.TrySetException (new InvalidOperationException ($"Connection failed: {error}"));
				}
			});
			connection.Start ();

			try {
				Assert.That (output.Task.Wait (TimeSpan.FromSeconds (10)), Is.True, "Output timed out");
				Assert.That (sendCompleted.Task.Wait (TimeSpan.FromSeconds (10)), Is.True, "Send timed out");
				using var outputMessage = output.Task.Result.Message;
				Assert.That (outputMessage is not null, Is.EqualTo (hasMessage), "Message");
				if (outputMessage is not null)
					Assert.That (outputMessage.IsFramerMessage, Is.True, "Framer message");
				Assert.That (output.Task.Result.Length, Is.EqualTo ((nuint) 3), "Length");
				Assert.That (output.Task.Result.Complete, Is.True, "Complete");
			} finally {
				connection.Cancel ();
				Assert.That (cancelled.Task.Wait (TimeSpan.FromSeconds (5)), Is.True, "Cancellation timed out");
			}
		}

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
