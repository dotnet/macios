//
// API for the Metal framework
//
// Authors:
//   Miguel de Icaza
//
// Copyrigh 2014, Xamarin Inc.
//

using System.ComponentModel;

#nullable enable

namespace Metal {

	public partial class MTLRenderPipelineColorAttachmentDescriptorArray {
		/// <summary>Gets or sets the color attachment descriptor at the specified index.</summary>
		/// <value>The color attachment descriptor at the specified index.</value>
		/// <param name="idx">The index of the color attachment descriptor to get or set.</param>
		/// <remarks>Setting a descriptor stores a copy of it in the array.</remarks>
		public MTLRenderPipelineColorAttachmentDescriptor this [nint idx] {
			get {
				return ObjectAtIndexedSubscript ((nuint) idx);
			}
			set {
				SetObject (value, (nuint) idx);
			}
		}
	}

	public partial class MTLRenderPassColorAttachmentDescriptorArray {
		/// <summary>Gets or sets the color attachment descriptor at the specified index.</summary>
		/// <value>The color attachment descriptor at the specified index.</value>
		/// <param name="idx">The index of the color attachment descriptor to get or set.</param>
		/// <remarks>Setting a descriptor stores a copy of it in the array.</remarks>
		public MTLRenderPassColorAttachmentDescriptor this [nint idx] {
			get {
				return ObjectAtIndexedSubscript ((nuint) idx);
			}
			set {
				SetObject (value, (nuint) idx);
			}
		}
	}

	public partial class MTLVertexAttributeDescriptorArray {
		/// <summary>Gets or sets the vertex attribute descriptor at the specified index.</summary>
		/// <value>The vertex attribute descriptor at the specified index.</value>
		/// <param name="idx">The index of the vertex attribute descriptor to get or set.</param>
		public MTLVertexAttributeDescriptor this [nint idx] {
			get {
				return ObjectAtIndexedSubscript ((nuint) idx);
			}
			set {
				SetObject (value, (nuint) idx);
			}
		}
	}
	public partial class MTLVertexBufferLayoutDescriptorArray {
		/// <summary>Gets or sets the vertex buffer layout descriptor at the specified index.</summary>
		/// <value>The vertex buffer layout descriptor at the specified index.</value>
		/// <param name="idx">The index of the vertex buffer layout descriptor to get or set.</param>
		public MTLVertexBufferLayoutDescriptor this [nint idx] {
			get {
				return ObjectAtIndexedSubscript ((nuint) idx);
			}
			set {
				SetObject (value, (nuint) idx);
			}
		}
	}
	public partial class MTLBufferLayoutDescriptorArray {
		/// <summary>Gets or sets the buffer layout descriptor at the specified index.</summary>
		/// <value>The buffer layout descriptor at the specified index.</value>
		/// <param name="idx">The index of the buffer layout descriptor to get or set.</param>
		public MTLBufferLayoutDescriptor this [nuint idx] {
			get {
				return ObjectAtIndexedSubscript (idx);
			}
			set {
				SetObject (value, idx);
			}
		}
	}
	public partial class MTLAttributeDescriptorArray {
		/// <summary>Gets or sets the attribute descriptor at the specified index.</summary>
		/// <value>The attribute descriptor at the specified index.</value>
		/// <param name="idx">The index of the attribute descriptor to get or set.</param>
		public MTLAttributeDescriptor this [nuint idx] {
			get {
				return ObjectAtIndexedSubscript (idx);
			}
			set {
				SetObject (value, idx);
			}
		}
	}

	public partial class MTLPipelineBufferDescriptorArray {
		/// <summary>Gets or sets the pipeline buffer descriptor at the specified index.</summary>
		/// <value>The buffer descriptor at the specified index.</value>
		/// <param name="index">The index of the buffer descriptor to get or set.</param>
		public MTLPipelineBufferDescriptor this [nuint index] {
			get {
				return GetObject (index);
			}
			set {
				SetObject (value, index);
			}
		}
	}

#if IOS
	public partial class MTLTileRenderPipelineColorAttachmentDescriptorArray {
		/// <summary>Gets or sets the tile color attachment descriptor at the specified index.</summary>
		/// <value>The tile color attachment descriptor at the specified index.</value>
		/// <param name="index">The index of the tile color attachment descriptor to get or set.</param>
		/// <remarks>Setting a descriptor stores a copy of it in the array.</remarks>
		public MTLTileRenderPipelineColorAttachmentDescriptor this [nuint index] {
			get {
				return GetObject (index);
			}
			set {
				SetObject (value, index);
			}
		}
	}
#endif
}
