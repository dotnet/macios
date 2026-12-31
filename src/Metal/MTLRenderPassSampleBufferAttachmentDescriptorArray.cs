
#nullable enable

namespace Metal {

	public partial class MTLRenderPassSampleBufferAttachmentDescriptorArray {

		/// <summary>Gets or sets the sample buffer attachment descriptor at the specified index.</summary>
		/// <value>The sample buffer attachment descriptor at the specified index.</value>
		/// <param name="i">The index of the sample buffer attachment descriptor to get or set.</param>
		/// <remarks>Setting a descriptor stores a copy of it in the array.</remarks>
		public MTLRenderPassSampleBufferAttachmentDescriptor this [nuint i] {
			get => GetObject (i);
			set => SetObject (value, i);
		}
	}

}
