# Package the staged SDK, reference assemblies, and runtime files.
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

endif

TARGETS += $(LIBRARY_PACKS)
platform-packages: $(LIBRARY_PACKS)

PLATFORM_PACKAGE_VERSIONS = $(DOTNET_NUPKG_DIR)/ApplePlatformPackageVersions.props
$(PLATFORM_PACKAGE_VERSIONS): $(LIBRARY_PACKS) platform-packages.mk | $(DOTNET_NUPKG_DIR)
	$(Q_GEN) { \
		printf '<Project>\n  <PropertyGroup>\n'; \
		$(foreach platform,$(DOTNET_PLATFORMS),printf '    <Microsoft$(platform)PackageVersion>%s</Microsoft$(platform)PackageVersion>\n' '$($(platform)_NUGET_VERSION_NO_METADATA)';) \
		printf '  </PropertyGroup>\n</Project>\n'; \
	} > $@.tmp
	$(Q) mv $@.tmp $@

