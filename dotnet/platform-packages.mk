# Keep the workload pack staging layout shared with the installers.
define AppleLibraryPackage
$(DOTNET_DESTDIR)/package-buildTransitive/$(2)/$(2).$(4): targets/Microsoft.Apple.Package.$(3).template.$(4) platform-packages.mk $(TOP)/Make.config.inc $(TOP)/mk/xamarin.mk
	$$(Q) mkdir -p $$(dir $$@)
	$$(Q_GEN) sed \
		-e 's/@PLATFORM@/$(1)/g' \
		-e 's/@PLATFORM_LOWER@/$(call lowercase,$(1))/g' \
		-e 's/@DOTNET_TFM@/$(DOTNET_TFM)/g' \
		-e 's/@API_VERSION@/$$($(call uppercase,$(1))_NUGET_OS_VERSION)/g' \
		-e 's/@RID@/$(5)/g' \
		-e 's/@MLAUNCH_VERSION@/$(MLAUNCH_NUGET_VERSION)/g' \
		$$< > $$@

$(DOTNET_NUPKG_DIR)/$(2).$$($(1)_NUGET_VERSION_NO_METADATA).nupkg: $(DOTNET_DESTDIR)/package-buildTransitive/$(2)/$(2).$(4) $(TEMPLATED_FILES) $(6) package/platform-package.csproj package/common.csproj
	$$(Q_PACK) $(DOTNET) pack package/platform-package.csproj \
		-p:BaseIntermediateOutputPath=obj/$(2)/ \
		-p:PackageKind=$(3) -p:_PlatformName=$(1) \
		-p:AppleTargetFramework=$(DOTNET_TFM) -p:ApplePlatformIdentifier=$(call lowercase,$(1)) \
		-p:AppleTargetPlatformVersion=$$($(call uppercase,$(1))_NUGET_OS_VERSION) \
		-p:AppleManagedRuntimeIdentifier=$(DOTNET_$(1)_RUNTIME_IDENTIFIERS_NO_ARCH) \
		-p:AppleRuntimeIdentifier=$(5) \
		$(DOTNET_PACK_VERBOSITY) "/bl:$$@.binlog"

LIBRARY_PACKS_$(1) += $(DOTNET_NUPKG_DIR)/$(2).$$($(1)_NUGET_VERSION_NO_METADATA).nupkg
LIBRARY_PACKAGE_CACHE_DIRECTORIES += $(TOP)/packages/$(call lowercase,$(2))/$$(call lowercase,$$($(1)_NUGET_VERSION_NO_METADATA))
endef

$(foreach platform,$(DOTNET_PLATFORMS),$(eval $(call AppleLibraryPackage,$(platform),Microsoft.$(platform).$(DOTNET_TFM),Sdk,props,,$(SDK_PACKS_$(call uppercase,$(platform))))))
$(foreach platform,$(DOTNET_PLATFORMS),$(eval $(call AppleLibraryPackage,$(platform),Microsoft.$(platform).$(DOTNET_TFM).Ref.$($(call uppercase,$(platform))_NUGET_OS_VERSION),Ref,targets,,$(REF_PACKS_$(call uppercase,$(platform))) $(RUNTIME_MANAGED_PACKS_$(call uppercase,$(platform))))))
$(foreach platform,$(DOTNET_PLATFORMS),$(foreach rid,$(DOTNET_$(platform)_RUNTIME_IDENTIFIERS),$(eval $(call AppleLibraryPackage,$(platform),Microsoft.$(platform).$(DOTNET_TFM).Runtime.$(rid).$($(call uppercase,$(platform))_NUGET_OS_VERSION),Runtime,targets,$(rid),$(DOTNET_NUPKG_DIR)/$($(rid)_NUGET_RUNTIME_NAME).$($(platform)_NUGET_VERSION_NO_METADATA).nupkg))))
$(foreach platform,$(DOTNET_WINDOWS_PLATFORMS),$(eval $(call AppleLibraryPackage,$(platform),Microsoft.$(platform).$(DOTNET_TFM).Windows,Windows,props,,$(SDK_PACKS_$(call uppercase,$(platform))_WINDOWS))))

define ApplePlatformPackage
$(DOTNET_NUPKG_DIR)/Microsoft.$(1).$$($(1)_NUGET_VERSION_NO_METADATA).nupkg: $$(LIBRARY_PACKS_$(1)) package/platform-package.csproj
	$$(Q_PACK) $(DOTNET) pack package/platform-package.csproj \
		-p:BaseIntermediateOutputPath=obj/Microsoft.$(1)/ \
		-p:PackageKind=Platform -p:_PlatformName=$(1) \
		-p:AppleTargetFramework=$(DOTNET_TFM) -p:ApplePlatformIdentifier=$(call lowercase,$(1)) \
		-p:AppleTargetPlatformVersion=$$($(call uppercase,$(1))_NUGET_OS_VERSION) \
		-p:AppleRuntimeIdentifiers="$(DOTNET_$(1)_RUNTIME_IDENTIFIERS)" \
		-p:AppleHasWindows=$(if $(filter $(1),$(DOTNET_WINDOWS_PLATFORMS)),true,false) \
		-p:MlaunchNuGetVersion=$(MLAUNCH_NUGET_VERSION) \
		$(DOTNET_PACK_VERBOSITY) "/bl:$$@.binlog"

LIBRARY_PACKS += $$(LIBRARY_PACKS_$(1)) $(DOTNET_NUPKG_DIR)/Microsoft.$(1).$$($(1)_NUGET_VERSION_NO_METADATA).nupkg
LIBRARY_PACKAGE_CACHE_DIRECTORIES += $(TOP)/packages/microsoft.$(call lowercase,$(1))/$$(call lowercase,$$($(1)_NUGET_VERSION_NO_METADATA))
pack-$(call lowercase,$(1)): $(DOTNET_NUPKG_DIR)/Microsoft.$(1).$$($(1)_NUGET_VERSION_NO_METADATA).nupkg
endef
$(foreach platform,$(DOTNET_PLATFORMS),$(eval $(call ApplePlatformPackage,$(platform))))

ifneq ($(DOTNET_MOBILE_PLATFORMS),)
MLAUNCH_CACHED_PACK = $(TOP)/packages/microsoft.tools.mlaunch/$(MLAUNCH_NUGET_VERSION)/microsoft.tools.mlaunch.$(MLAUNCH_NUGET_VERSION).nupkg
# Remove the download stamp first, in case the package was deleted from the NuGet cache after it was downloaded.
$(MLAUNCH_CACHED_PACK):
	$(Q) rm -f $(TOP)/tools/mlaunch/.download-$(MLAUNCH_NUGET_VERSION).stamp
	$(Q) $(MAKE) -C $(TOP)/tools/mlaunch download
# Keep the upstream package out of $(DOTNET_NUPKG_DIR), so that it's redistributed as-is (not signed or published again).
MLAUNCH_LIBRARY_PACK = $(DOTNET_DESTDIR)/mlaunch-package/Microsoft.Tools.Mlaunch.$(MLAUNCH_NUGET_VERSION).nupkg
$(MLAUNCH_LIBRARY_PACK): $(MLAUNCH_CACHED_PACK)
	$(Q) mkdir -p $(dir $@)
	$(Q) $(CP) $< $@
LIBRARY_PACKS += $(MLAUNCH_LIBRARY_PACK)

APPLE_TOOLS_MANIFEST = $(DOTNET_NUPKG_DIR)/Microsoft.NET.Sdk.Apple.Manifest-$(MACIOS_MANIFEST_VERSION_BAND).$(APPLE_MANIFEST_VERSION_NO_METADATA).nupkg
APPLE_TOOLS_WORKLOAD_FILES = Workloads/Microsoft.NET.Sdk.Apple/WorkloadManifest.json Workloads/Microsoft.NET.Sdk.Apple/WorkloadManifest.targets
Workloads/Microsoft.NET.Sdk.Apple/WorkloadManifest.json: targets/Microsoft.Apple.WorkloadManifest.template.json platform-packages.mk .stamp-apple-manifest-package $(TOP)/mk/xamarin.mk
	$(Q) mkdir -p $(dir $@)
	$(Q_GEN) sed -e 's/@APPLE_MANIFEST_VERSION@/$(APPLE_MANIFEST_VERSION_NO_METADATA)/g' -e 's/@MLAUNCH_VERSION@/$(MLAUNCH_NUGET_VERSION)/g' $< > $@
Workloads/Microsoft.NET.Sdk.Apple/WorkloadManifest.targets: targets/Microsoft.Apple.WorkloadManifest.targets
	$(Q) mkdir -p $(dir $@)
	$(Q) $(CP) $< $@

$(APPLE_TOOLS_MANIFEST): $(APPLE_TOOLS_WORKLOAD_FILES) $(TEMPLATED_FILES) package/platform-package.csproj package/common.csproj
	$(Q_PACK) $(DOTNET) pack package/platform-package.csproj \
		-p:BaseIntermediateOutputPath=obj/Microsoft.NET.Sdk.Apple/ \
		-p:PackageKind=ToolsManifest -p:_PlatformName=$(firstword $(DOTNET_PLATFORMS)) \
		-p:WorkloadManifestFeatureBand=$(MACIOS_MANIFEST_VERSION_BAND) -p:PackageVersion=$(APPLE_MANIFEST_VERSION_NO_METADATA) \
		$(DOTNET_PACK_VERBOSITY) "/bl:$@.binlog"

$(DOTNET_SDK_MANIFESTS_PATH)/$(MACIOS_MANIFEST_VERSION_BAND)/microsoft.net.sdk.apple: $(APPLE_TOOLS_WORKLOAD_FILES) | $(DOTNET_SDK_MANIFESTS_PATH)/$(MACIOS_MANIFEST_VERSION_BAND)
	$(Q_LN) ln -Fs $(abspath Workloads/Microsoft.NET.Sdk.Apple) $(abspath $@)

WORKLOAD_TARGETS += $(APPLE_TOOLS_WORKLOAD_FILES) $(DOTNET_SDK_MANIFESTS_PATH)/$(MACIOS_MANIFEST_VERSION_BAND)/microsoft.net.sdk.apple
WORKLOAD_PACKS += $(APPLE_TOOLS_MANIFEST)
INSTALLED_SDK_MANIFESTS += $(DOTNET_SDK_MANIFESTS_PATH)/$(MACIOS_MANIFEST_VERSION_BAND)/microsoft.net.sdk.apple
TARGETS += $(APPLE_TOOLS_MANIFEST)

$(foreach platform,$(DOTNET_MOBILE_PLATFORMS),Workloads/Microsoft.NET.Sdk.$(platform)/WorkloadManifest.json): .stamp-apple-manifest-package
endif

# Build variables can change the manifest version without updating any source files.
.PHONY: check-apple-manifest-package
.stamp-apple-manifest-package: check-apple-manifest-package
	$(Q) printf '%s\n' '$(notdir $(APPLE_TOOLS_MANIFEST))' > $@.tmp
	$(Q) if cmp -s $@.tmp $@; then rm -f $@.tmp; else mv $@.tmp $@; fi

$(foreach platform,$(DOTNET_PLATFORMS),$(eval BUNDLE_LIBRARY_PACKS_$(platform) := $(LIBRARY_PACKS_$(platform)) $(DOTNET_NUPKG_DIR)/Microsoft.$(platform).$($(platform)_NUGET_VERSION_NO_METADATA).nupkg $(if $(filter $(platform),$(DOTNET_MOBILE_PLATFORMS)),$(MLAUNCH_LIBRARY_PACK))))

define CopyPlatformLibraryPacks
	$(Q) mkdir -p $(2)/library-packs
	$(Q) $(CP) $(BUNDLE_LIBRARY_PACKS_$(1)) $(2)/library-packs/
$(if $(filter $(1),$(DOTNET_MOBILE_PLATFORMS)),	$(Q) mkdir -p $(2)/sdk-manifests/$(MACIOS_MANIFEST_VERSION_BAND)/microsoft.net.sdk.apple
	$(Q) $(CP) -r Workloads/Microsoft.NET.Sdk.Apple $(2)/sdk-manifests/$(MACIOS_MANIFEST_VERSION_BAND)/microsoft.net.sdk.apple/$(APPLE_MANIFEST_VERSION_NO_METADATA))
endef

TARGETS += $(LIBRARY_PACKS)
platform-packages: $(LIBRARY_PACKS)

