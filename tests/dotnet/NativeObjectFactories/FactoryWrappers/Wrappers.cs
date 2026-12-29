// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using ObjCRuntime;

namespace FactoryWrappers {
	public sealed class DirectWrapper : INativeObject, ICreatableNativeObject<DirectWrapper> {
		public NativeHandle Handle { get; }
		public bool Owns { get; }
		private DirectWrapper (NativeHandle handle, bool owns, int marker)
		{
			Handle = handle;
			Owns = owns;
		}
		static DirectWrapper ICreatableNativeObject<DirectWrapper>.Create (NativeHandle handle, bool owns)
			=> new DirectWrapper (handle, owns, 1);
	}

	public sealed class ClosedSelfWrapper<T> : INativeObject, ICreatableNativeObject<ClosedSelfWrapper<int>> {
		public NativeHandle Handle { get; }
		public bool Owns { get; }
		private ClosedSelfWrapper (NativeHandle handle, bool owns, int marker)
		{
			Handle = handle;
			Owns = owns;
		}
		static ClosedSelfWrapper<int> ICreatableNativeObject<ClosedSelfWrapper<int>>.Create (NativeHandle handle, bool owns)
			=> new ClosedSelfWrapper<int> (handle, owns, 1);
	}

	public abstract class FactoryBase<T> : INativeObject, ICreatableNativeObject<T> where T : FactoryBase<T>, new () {
		public NativeHandle Handle { get; private set; }
		public bool Owns { get; private set; }
		static T ICreatableNativeObject<T>.Create (NativeHandle handle, bool owns)
		{
			var value = new T ();
			value.Handle = handle;
			value.Owns = owns;
			return value;
		}
	}
}
