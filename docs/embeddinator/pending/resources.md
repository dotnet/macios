# Resources other than bundle resources

## Context

Resources go through the normal app resource targets, with the framework as the bundle. Only
`BundleResource` items (and the privacy manifest) are tested. Asset catalogs, storyboards and
XIBs, Metal, SceneKit assets, texture atlases, Core ML models, localizations and resources from
NuGet packages and referenced libraries should work, but haven't been verified. App icons and
launch screens don't make sense in a framework.

## Options

1. Add tests (or samples) for each resource type, and fix what breaks.
2. Add errors for resource types that don't make sense in a framework (app icons, launch screens).
3. Document the resource types as "not supported yet" until they're tested.

## Recommendation

Options 1 and 2. The macios-samples test solutions can cover an asset catalog and a storyboard.
