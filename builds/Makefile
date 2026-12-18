TOP=..
include $(TOP)/Make.config

# Keep all intermediate files always.
.SECONDARY:

ifeq ($(shell arch),arm64)
DOTNET_ARCH=arm64
else ifeq ($(shell sysctl -n sysctl.proc_translated 2>/dev/null),1)
DOTNET_ARCH=arm64
else
DOTNET_ARCH=x64
endif

ifeq ($(OS),Windows_NT)
DOTNET_INSTALL_SCRIPT=dotnet-install.ps1
else
DOTNET_INSTALL_SCRIPT=dotnet-install.sh
endif

include $(TOP)/mk/colors.mk

DOTNET_FILENAME=$(DOTNET_VERSION).tar.gz
DOTNET_CACHE_FILENAME=$(HOME)/Library/Caches/xamarin-macios/$(DOTNET_FILENAME)

downloads/$(DOTNET_INSTALL_NAME): $(DOTNET_INSTALL_SCRIPT)
	$(Q) echo "Downloading and installing .NET $(DOTNET_VERSION) ($(DOTNET_ARCH)) into $@..."
ifeq ($(OS),Windows_NT)
	rm -Rf "$@"
	pwsh -ExecutionPolicy ByPass -NoProfile -Command '& ./$(DOTNET_INSTALL_SCRIPT) -Version "$(DOTNET_VERSION)" -InstallDir "$@.tmp" -ZipPath "downloads/$(DOTNET_FILENAME)" -Verbose'
	mv "$@.tmp" "$@"
else
	$(Q) if test -f $(DOTNET_CACHE_FILENAME); then \
			echo "Found a cached version of .NET $(DOTNET_VERSION) in $(DOTNET_CACHE_FILENAME)."; \
			mkdir -p "$@.tmp"; \
			tar -xzf $(DOTNET_CACHE_FILENAME) -C "$@.tmp"; \
		else \
			./$(DOTNET_INSTALL_SCRIPT) --install-dir "$@.tmp" --version "$(DOTNET_VERSION)" --architecture $(DOTNET_ARCH) --no-path --keep-zip --zip-path "downloads/$(DOTNET_FILENAME)" $$DOTNET_INSTALL_EXTRA_ARGS; \
			mkdir -p $$(dirname $(DOTNET_CACHE_FILENAME)); \
			$(CP) downloads/$(DOTNET_FILENAME) $(DOTNET_CACHE_FILENAME); \
			echo "Cached the download of $(DOTNET_FILENAME) in ~/Library/Caches/xamarin-macios"; \
		fi
	$(Q) rm -Rf "$@"
	$(Q) mv "$@.tmp" "$@"
endif
	$(Q) echo "Downloaded and installed .NET $(DOTNET_VERSION) into $@."
	@# Workaround for https://github.com/dotnet/runtime/issues/91987
	@# Create the NuGet migration marker file directly to avoid the race condition
	@# where multiple parallel dotnet processes attempt to acquire the "NuGet-Migrations"
	@# mutex simultaneously. If the marker file exists, NuGet skips the mutex entirely.
	@# The migration (Migration1) only cleans up old NuGet directories, which is a no-op
	@# on a fresh SDK install. Only needed in CI.
	$(Q) if test -n "$$ACES"; then \
		NUGET_MIGRATIONS_DIR="$$HOME/.local/share/NuGet/Migrations"; \
		mkdir -p "$$NUGET_MIGRATIONS_DIR"; \
		touch "$$NUGET_MIGRATIONS_DIR/1"; \
		echo "Created NuGet migrations marker file to avoid race condition (dotnet/runtime#91987)"; \
	fi

# Give the current .NET SDK a version-independent path.
all-local:: downloads/dotnet
dotnet:: downloads/dotnet

# Re-create downloads/dotnet if it's not for the current .NET version (for instance after bumping .NET).
# Note that a version-specific stamp file as a prerequisite doesn't work: '.SECONDARY:' above makes
# every target intermediate, and make doesn't re-create a missing intermediate prerequisite if
# downloads/dotnet already exists and is newer than the prerequisites of the stamp file.
ifeq ($(OS),Windows_NT)
# On Windows, for simplicity just copy the entire directory (creating symbolic links on Windows requires admin rights).
# RTM and servicing packages can share an SDK directory name, so record the full package version.
ifeq ($(wildcard downloads/dotnet/.sdk-version-$(DOTNET_VERSION)),)
.PHONY: downloads/dotnet
endif

downloads/dotnet: downloads/$(DOTNET_INSTALL_NAME)
	$(Q) rm -rf $@
	$(Q) $(CP) -r downloads/$(DOTNET_INSTALL_NAME) $@
	$(Q) touch $@/.sdk-version-$(DOTNET_VERSION)
else
ifneq ($(shell readlink downloads/dotnet),$(abspath downloads/$(DOTNET_INSTALL_NAME)))
.PHONY: downloads/dotnet
endif

downloads/dotnet:
	$(Q) mkdir -p downloads
	$(Q) rm -f $@
	$(Q) ln -s $(abspath downloads/$(DOTNET_INSTALL_NAME)) $@
endif

# This is just a helpful target to print the url to the .pkg to download and install the current .NET version into the system.
print-dotnet-pkg-urls: $(DOTNET_INSTALL_SCRIPT)
	$(Q) rm -f $@-found-it.stamp
	$(Q) for url in $$(./$(DOTNET_INSTALL_SCRIPT) --version "$(DOTNET_VERSION)" --architecture $(DOTNET_ARCH) --no-path $$DOTNET_INSTALL_EXTRA_ARGS --dry-run | grep URL.*primary: | sed 's/.*primary: //'); do \
		pkg=$${url/tar.gz/pkg}; \
		if $(CURL) -I "$$pkg" >/dev/null 2>&1; then echo "$$pkg"; touch $@-found-it.stamp; break; fi; \
	done
	$(Q) if ! test -f $@-found-it.stamp; then echo "No working urls were found."; exit 1; fi
	$(Q) rm -f $@-found-it.stamp

DOTNET_DOWNLOAD_URL?=https://builds.dotnet.microsoft.com/dotnet/scripts/v1/$(DOTNET_INSTALL_SCRIPT)

$(DOTNET_INSTALL_SCRIPT): Makefile
	$(Q) $(CURL_RETRY) $(DOTNET_DOWNLOAD_URL) --output $@.tmp
	$(Q) chmod +x $@.tmp
	$(Q) mv $@.tmp $@

ifdef CUSTOM_DOTNET
DOWNLOAD_DOTNET_VERSION=$(CUSTOM_DOTNET_VERSION)
ALL_NUGET_FEEDS:=$(shell grep '^[[:space:]]*<add.*value="https.*' $(TOP)/NuGet.config | sed -e 's/.*value="//' -e 's/".*//')
CUSTOM_DOTNET_NUGET_FEED=\
	--source $(DOTNET_RUNTIME_PATH)/artifacts/packages/Release/Shipping \
	$(foreach feed,$(ALL_NUGET_FEEDS), --source $(feed))
else
ifneq ($(BUNDLED_NETCORE_PLATFORMS_PACKAGE_VERSION),)
DOWNLOAD_DOTNET_VERSION=$(BUNDLED_NETCORE_PLATFORMS_PACKAGE_VERSION)
endif
endif

package-download/all-package-references.csproj: $(GIT_DIRECTORY)/HEAD $(GIT_DIRECTORY)/index ./create-csproj-for-all-packagereferences.sh
	$(Q_GEN) ./create-csproj-for-all-packagereferences.sh --output "$(abspath $@.tmp)" $(if $(V),-v,)
	$(Q) mv "$@.tmp" "$@"

.stamp-download-dotnet-packages: $(TOP)/Make.config downloads/$(DOTNET_INSTALL_NAME) package-download/all-package-references.csproj
	$(Q_BUILD) cd package-download && $(DOTNET) \
		build \
		download-packages.csproj \
		/t:WriteBundledNETCorePlatformsPackageVersion \
		/p:WriteFilePath=$(CURDIR)/BundledNETCorePlatformsPackageVersion.txt \
		/p:PackageRuntimeIdentifiersCoreCLR="$(DOTNET_CORECLR_RUNTIME_IDENTIFIERS)" \
		/p:CustomDotNetVersion="$(DOWNLOAD_DOTNET_VERSION)" \
		/p:TrackingDotNetRuntimeSeparately="$(TRACKING_DOTNET_RUNTIME_SEPARATELY)" \
		$(CUSTOM_DOTNET_NUGET_FEED) \
		/bl \
		$(DOTNET_BUILD_VERBOSITY)
	$(Q) touch $@

.stamp-install-t4: $(TOP)/.config/dotnet-tools.json .stamp-download-dotnet-packages
	@# https://github.com/dotnet/sdk/issues/16165
	$(Q) rm -f ~/.dotnet/toolResolverCache/*/dotnet-t4
	$(Q) rm -f ~/.dotnet/toolResolverCache/*/dotnet-ilrepack
	$(Q) rm -f ~/.dotnet/toolResolverCache/*/microsoft.dotnet.apicompat.tool
	$(DOTNET) tool restore
	$(Q) touch $@

BundledNETCorePlatformsPackageVersion.txt: .stamp-download-dotnet-packages

DOTNET_DOWNLOADS = \
	downloads/$(DOTNET_INSTALL_NAME) \
	.stamp-download-dotnet-packages \
	.stamp-install-t4 \

download: downloads/dotnet
dotnet:: $(DOTNET_DOWNLOADS)
all-local:: $(DOTNET_DOWNLOADS)

clean-local::
	$(Q) rm -Rf downloads

DOTNET_COMMON_DIRECTORIES += \
	$(foreach platform,$(DOTNET_PLATFORMS_UPPERCASE),$(DOTNET_DESTDIR)/$($(platform)_NUGET_SDK_NAME)) \
	$(foreach platform,$(DOTNET_PLATFORMS_UPPERCASE),$(DOTNET_DESTDIR)/$($(platform)_NUGET_SDK_NAME)/tools) \

DOTNET_COMMON_TARGETS = \
	$(foreach platform,$(DOTNET_PLATFORMS_UPPERCASE),$(DOTNET_DESTDIR)/$($(platform)_NUGET_SDK_NAME)/Versions.plist) \
	$(foreach platform,$(DOTNET_PLATFORMS_UPPERCASE),$(DOTNET_DESTDIR)/$($(platform)_NUGET_SDK_NAME)/tools/buildinfo) \

include $(TOP)/scripts/versions-check/fragment.mk
$(VERSIONS_CHECK): downloads/$(DOTNET_INSTALL_NAME)
define VersionInfo
$(DOTNET_DESTDIR)/$($(1)_NUGET_SDK_NAME)/Versions.plist: $(TOP)/builds/Versions-$(1).plist.in Makefile $(TOP)/Make.config $(VERSIONS_CHECK) | $(DOTNET_DESTDIR)/$($(1)_NUGET_SDK_NAME)
	$$(Q) $(VERSIONS_CHECK_EXEC) $$< "$(DOTNET_MIN_IOS_SDK_VERSION)" "$(MAX_IOS_DEPLOYMENT_TARGET)" "$(DOTNET_MIN_TVOS_SDK_VERSION)" "$(MAX_TVOS_DEPLOYMENT_TARGET)" "$(DOTNET_MIN_MACOS_SDK_VERSION)" "$(MACOS_SDK_VERSION)" "$(DOTNET_MIN_MACCATALYST_SDK_VERSION)" "$(MACCATALYST_SDK_VERSION)"
	$$(QF_GEN) sed -e 's/@XCODE_VERSION@/$(XCODE_VERSION)/g' -e "s/@MONO_VERSION@/$(DOTNET_VERSION)/g" $$< > $$@.tmp
	$$(Q) mv $$@.tmp $$@
endef
$(foreach platform,$(DOTNET_PLATFORMS),$(eval $(call VersionInfo,$(platform))))

define BuildInfo
$(DOTNET_DESTDIR)/$($(1)_NUGET_SDK_NAME)/tools/buildinfo: $(TOP)/Make.config.inc $(GIT_DIRECTORY)/index | $(DOTNET_DESTDIR)/$($(1)_NUGET_SDK_NAME)/tools
	$$(Q_GEN) echo "Version: $$($(2)_NUGET_VERSION)" > $$@.tmp
	$$(Q) echo "Hash: $$(shell git log --oneline -1 --pretty=%h)" >> $$@.tmp
	$$(Q) echo "Branch: $$(CURRENT_BRANCH)" >> $$@.tmp
	$$(Q) echo "Build date: $$(shell date '+%Y-%m-%d %H:%M:%S%z')" >> $$@.tmp
	$$(Q) mv $$@.tmp $$@
endef
$(foreach platform,$(DOTNET_PLATFORMS),$(eval $(call BuildInfo,$(platform),$(call uppercase,$(platform)))))

$(DOTNET_COMMON_DIRECTORIES):
	$(Q) mkdir -p $@

install-dotnet: $(DOTNET_COMMON_TARGETS)
install-local:: install-dotnet
all-local:: install-dotnet
