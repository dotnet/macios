// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

#nullable enable

#if __MACOS__ && !COREBUILD
namespace Foundation {
	public partial class NSObject {
		static readonly ConditionalWeakTable<NSObject, Dictionary<string, BindingOperation>> bindingRegistrations = new ();

		[ThreadStatic]
		static BindingRegistrationState? pendingBindingRegistration;

		/// <summary>Binds a property to an observable and keeps both objects alive until the binding is removed.</summary>
		/// <param name="binding">The name of the binding on this object.</param>
		/// <param name="observable">The object to observe.</param>
		/// <param name="keyPath">The key path to observe on <paramref name="observable" />.</param>
		/// <param name="options">Options for the binding, or <see langword="null" /> for the defaults.</param>
		/// <returns>A registration that removes the binding when disposed.</returns>
		/// <remarks>
		///   <para>Keep the registration for as long as the binding is needed, and dispose it on the main thread before disposing either object.</para>
		///   <para>Removing or replacing this binding through the managed API invalidates the previous registration. Disposing an invalidated registration has no effect.</para>
		///   <para>If establishing the binding fails, its partial binding is removed before the exception is rethrown, unless a later operation has replaced it.</para>
		///   <para>An undisposed registration logs a warning and schedules unbinding on the main thread when collected. Both objects remain rooted until cleanup completes. Explicit disposal is required to break cycles where either object retains the registration.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[UnsupportedOSPlatform ("ios")]
		[UnsupportedOSPlatform ("tvos")]
		[UnsupportedOSPlatform ("maccatalyst")]
		public IDisposable BindWithLifetime (NSString binding, NSObject observable, string keyPath, NSDictionary? options = null)
		{
			AppKit.NSApplication.EnsureUIThread ();
			binding.GetNonNullHandle (nameof (binding));
			observable.GetNonNullHandle (nameof (observable));
			this.GetNonNullHandle ("this");
			ArgumentNullException.ThrowIfNull (keyPath);

			var state = new BindingRegistrationState (this, binding, observable);
			var registration = new BindingRegistration (state);
			var pending = pendingBindingRegistration;
			// A managed override may implement the binding without reaching the native entry point.
			state.Operation = BeginBindingOperation (binding, false);
			pendingBindingRegistration = state;
			try {
#if XAMCORE_5_0
				_Bind (binding, observable, keyPath, options);
#else
#pragma warning disable CS0618
				Bind (binding, observable, keyPath, options);
#pragma warning restore CS0618
#endif
				state.Operation?.Complete ();
				if (state.Operation is not null &&
					bindingRegistrations.TryGetValue (this, out var registrations) &&
					registrations.TryGetValue (state.Name, out var operation) && ReferenceEquals (operation, state.Operation)) {
					operation.State = state;
				} else {
					state.Release ();
				}
			} catch {
				// Cocoa may install a binding before raising an exception while evaluating its key path.
				var operation = state.Operation;
				if (operation is not null) {
					operation.State = state;
					FailBindingOperation (binding, operation);
					if (operation.Retired)
						state.Release ();
				}
				if (!state.IsActive)
					GC.SuppressFinalize (registration);
				throw;
			} finally {
				pendingBindingRegistration = pending;
			}
			return registration;
		}

		/// <summary>Binds a property using strongly typed options and keeps both objects alive until the binding is removed.</summary>
		/// <param name="binding">The name of the binding on this object.</param>
		/// <param name="observable">The object to observe.</param>
		/// <param name="keyPath">The key path to observe on <paramref name="observable" />.</param>
		/// <param name="options">Options for the binding, or <see langword="null" /> for the defaults.</param>
		/// <returns>A registration that removes the binding when disposed.</returns>
		/// <remarks>
		///   <para>Keep the registration for as long as the binding is needed, and dispose it on the main thread before disposing either object.</para>
		///   <para>The registration has the same lifetime and cleanup behavior as <see cref="BindWithLifetime(NSString, NSObject, string, NSDictionary)" />.</para>
		/// </remarks>
		[SupportedOSPlatform ("macos")]
		[UnsupportedOSPlatform ("ios")]
		[UnsupportedOSPlatform ("tvos")]
		[UnsupportedOSPlatform ("maccatalyst")]
		public IDisposable BindWithLifetime (NSString binding, NSObject observable, string keyPath, AppKit.NSBindingOptions? options)
		{
			return BindWithLifetime (binding, observable, keyPath, options.GetDictionary ());
		}

		BindingOperation BeginBindingOperation (NSString binding, bool bindingOperation)
		{
			var name = binding.ToString ();
			var registrations = bindingRegistrations.GetOrCreateValue (this);
			registrations.TryGetValue (name, out var previous);
			var operation = new BindingOperation (previous);
			registrations [name] = operation;
			var pending = pendingBindingRegistration;
			if (bindingOperation && pending is not null && pending.Matches (this, name)) {
				// Claim only the first native call; any later rebind supersedes this registration.
				pending.Operation = operation;
				pendingBindingRegistration = null;
			}
			return operation;
		}

		void FailBindingOperation (NSString binding, BindingOperation operation)
		{
			var name = binding.ToString ();
			if (!bindingRegistrations.TryGetValue (this, out var registrations) ||
				!registrations.TryGetValue (name, out var current) || !ReferenceEquals (current, operation))
				return;
			Unbind (binding);
			operation.Complete ();
			operation.Retired = true;
			if (registrations.TryGetValue (name, out current) && ReferenceEquals (current, operation))
				registrations.Remove (name);
		}

		sealed class BindingOperation {
			// Failed cleanup must leave earlier endpoints rooted for a later successful unbind.
			BindingOperation? previous;
			public BindingRegistrationState? State;
			public bool Retired;

			public BindingOperation (BindingOperation? previous)
			{
				this.previous = previous;
			}

			public void Complete ()
			{
				if (previous is null)
					return;
				previous.Complete ();
				previous.Retired = true;
				previous.State?.Release ();
				previous = null;
			}
		}

		sealed class BindingRegistrationState {
			NSObject? receiver;
			NSObject? observable;
			GCHandle lifetime;

			public readonly string Name;
			public bool IsActive => Volatile.Read (ref receiver) is not null;
			public BindingOperation? Operation;

			public bool Matches (NSObject receiver, string name)
			{
				return ReferenceEquals (this.receiver, receiver) && Name == name;
			}

			public BindingRegistrationState (NSObject receiver, NSString binding, NSObject observable)
			{
				this.receiver = receiver;
				this.observable = observable;
				Name = binding.ToString ();
				// Root the endpoints independently of the finalizable token until main-thread cleanup finishes.
				lifetime = GCHandle.Alloc (this);
			}

			public void Unbind ()
			{
				if (!IsActive)
					return;
				AppKit.NSApplication.EnsureUIThread ();
				var receiver = this.receiver;
				var observable = this.observable;
				if (receiver is null)
					return;
				if (!bindingRegistrations.TryGetValue (receiver, out var registrations) ||
					!registrations.TryGetValue (Name, out var current) || !ReferenceEquals (current, Operation))
					return;

				using var binding = new NSString (Name);
				receiver.Unbind (binding);
				Operation?.Complete ();
				if (registrations.TryGetValue (Name, out current) && ReferenceEquals (current, Operation))
					registrations.Remove (Name);
				Release ();
				GC.KeepAlive (observable);
			}

			public void Release ()
			{
				Volatile.Write (ref receiver, null);
				observable = null;
				if (Operation is not null && ReferenceEquals (Operation.State, this))
					Operation.State = null;
				Operation = null;
				if (lifetime.IsAllocated)
					lifetime.Free ();
			}
		}

		sealed class BindingRegistration : IDisposable {
			readonly BindingRegistrationState state;

			public BindingRegistration (BindingRegistrationState state)
			{
				this.state = state;
			}

			~BindingRegistration ()
			{
				if (!state.IsActive)
					return;
				Runtime.NSLog ("Warning: binding registration object was not disposed manually with Dispose()");
				CoreFoundation.DispatchQueue.MainQueue.DispatchAsync (state.Unbind);
			}

			public void Dispose ()
			{
				state.Unbind ();
				GC.SuppressFinalize (this);
			}
		}
	}
}
#endif
