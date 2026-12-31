namespace PdfKit;

[SupportedOSPlatform ("maccatalyst")]
[SupportedOSPlatform ("tvos18.2")]
[SupportedOSPlatform ("ios")]
[SupportedOSPlatform ("macos")]
partial class PdfViewAnnotationHitEventArgs : NSNotificationEventArgs {
	// This property needs a manual binding, because it's not using a constant string value,
	// it's using a literal string value (as per Apple's documentation).
	/// <summary>Gets the annotation that the user clicked or tapped.</summary>
	/// <value>The annotation that the user clicked or tapped, or <see langword="null" /> if the notification doesn't include one.</value>
	[BindingImpl (BindingImplOptions.GeneratedCode | BindingImplOptions.Optimizable)]
	public PdfKit.PdfAnnotation? AnnotationHit {
		get {
			var userinfo = Notification.UserInfo;
			if (userinfo is null)
				return null;

			using var key = new TransientCFString ("PDFAnnotationHit");
			var value = userinfo.LowlevelObjectForKey (key);
			return Runtime.GetNSObject<PdfKit.PdfAnnotation> (value);
		}
	}
}
