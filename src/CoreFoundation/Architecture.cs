#nullable enable

using CoreFoundation;

namespace CoreFoundation {
	/// <summary>To be added.</summary>
	///     <remarks>To be added.</remarks>
	public partial class CFBundle : ICreatableNativeObject<CFBundle> {

		// from machine.h
		// #define CPU_ARCH_ABI64       0x01000000
		// #define CPU_TYPE_X86        ((cpu_type_t) 7)
		// #define CPU_TYPE_X86_64     (CPU_TYPE_X86 | CPU_ARCH_ABI64)
		// #define CPU_TYPE_ARM        ((cpu_type_t) 12)
		// #define CPU_TYPE_ARM64      (CPU_TYPE_ARM | CPU_ARCH_ABI64)
		// #define CPU_TYPE_POWERPC    ((cpu_type_t) 18)
		// #define CPU_TYPE_POWERPC64  (CPU_TYPE_POWERPC | CPU_ARCH_ABI64)
		/// <summary>CPU architectures (Mach-O CPU types) that a bundle's executable can contain.</summary>
		/// <remarks>The values match the <c>cpu_type_t</c> constants in <c>mach/machine.h</c>.</remarks>
		public enum Architecture {
			/// <summary>32-bit Intel x86 (<c>CPU_TYPE_X86</c>).</summary>
			I386 = 0x00000007,
			/// <summary>64-bit Intel x86-64 (<c>CPU_TYPE_X86_64</c>).</summary>
			X86_64 = 0x01000007,
			/// <summary>32-bit ARM (<c>CPU_TYPE_ARM</c>).</summary>
			ARM = 0x0000000c,
			/// <summary>64-bit ARM (<c>CPU_TYPE_ARM64</c>).</summary>
			ARM64 = 0x01000000 | ARM,
			/// <summary>32-bit PowerPC (<c>CPU_TYPE_POWERPC</c>).</summary>
			PPC = 0x00000012,
			/// <summary>64-bit PowerPC (<c>CPU_TYPE_POWERPC64</c>).</summary>
			PPC64 = 0x01000000 | PPC,
		}
	}
}
