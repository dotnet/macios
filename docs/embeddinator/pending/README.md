# Pending items

One file per open question, or per item that still needs a design. Each has the context, the
options and a recommendation, so it can be answered in a review comment.

Decisions:

* [swift-overlay-deployment-target.md](swift-overlay-deployment-target.md): keep the macOS 16-25 / iOS 19-25 to 26.0 rule for the Swift overlay?
* [release-default.md](release-default.md): Release as the default configuration.
* [const-pointers.md](const-pointers.md): `const` for pointer parameters (`byte*`).
* [android-naming.md](android-naming.md): agreeing on the names with .NET for Android.
* [exposed-api-selection.md](exposed-api-selection.md): which assemblies are exposed.

Not implemented yet:

* [xcode-build-integration.md](xcode-build-integration.md): Xcode build integration (phase 1b).
* [info-plist-keys.md](info-plist-keys.md): the `Info.plist` keys the app must declare.
* [struct-layout-asserts.md](struct-layout-asserts.md): `_Static_assert` checks for structs.
* [availability-attributes.md](availability-attributes.md): `API_AVAILABLE` in the header.
* [custom-headers.md](custom-headers.md): hand-written headers.
* [host-bundle-api.md](host-bundle-api.md): finding the framework's bundle.
* [string-helpers.md](string-helpers.md): helpers for strings and memory.
* [dynamic-native-references.md](dynamic-native-references.md): dynamic native references in `host-manifest.json`.
* [explicit-layout-structs.md](explicit-layout-structs.md): structs that C can't describe.
* [xcframework-signing.md](xcframework-signing.md): signing the xcframework.

Needs testing:

* [resources.md](resources.md): resources other than bundle resources.
* [kvo-subclassing-restricted.md](kvo-subclassing-restricted.md): KVO with `objc_subclassing_restricted`.

General SDK issues:

* [unused-system-frameworks.md](unused-system-frameworks.md): unused system frameworks are linked.

Later:

* [coreclr.md](coreclr.md): CoreCLR.
* [app-extension-projects.md](app-extension-projects.md): C# projects that are app extensions.
* [remote-builds.md](remote-builds.md): remote builds from Windows.
* [nativehost-alias.md](nativehost-alias.md): a neutral `NativeHost` property.
* [multiple-hosts.md](multiple-hosts.md): more than one .NET host in a process.
