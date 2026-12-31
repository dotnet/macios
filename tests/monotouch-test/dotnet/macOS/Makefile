include ../shared.mk

# To run monotouch-test with CoreCLR:
#    make run
#
# Any arguments to 'dotnet build' can be set using the BUILD_PARAMETERS variable
#
#    make run BUILD_PARAMETERS="/p:MonoBundlingExtraArgs=--registrar:static /p:MmpDebug=true"
#
# Any arguments to the test executable can be set using the ARGUMENTS variable (for instance to select which test to run):
#
#    make run ARGUMENTS="--test namespace.class.testname"
#
# The test run's output will be written to a timestamped temporary file in /tmp (so subsequent test runs will write to a new file).
# The exact path to the log file will be printed during the test run.
#

TARGETS=prepare

LOGFILENAME:=$(TMPDIR)/monotouch-test/$(shell date +%Y-%m-%d--%H:%M:%S).log
UNIVERSAL_BUILD_ARGUMENTS="/p:RuntimeIdentifiers=osx-x64;osx-arm64"

run: export RUNTIMEIDENTIFIER=
run: export RUNTIMEIDENTIFIERS=
run: $(TARGETS)
	$(Q) $(MAKE) build-specific
	$(Q) $(MAKE) exec

build: export RUNTIMEIDENTIFIER=
build: export RUNTIMEIDENTIFIERS=
build: $(TARGETS)
	$(Q) $(MAKE) build-specific

build-specific:
	$(Q) rm -rf $(TOP)/tests/monotouch-test/dotnet/macOS/bin $(TOP)/tests/monotouch-test/dotnet/macOS/obj
	$(Q) echo "BUILD    monotouch-test.csproj (binlog: $(abspath $@.binlog))"
	$(Q) $(DOTNET) build $(TOP)/tests/monotouch-test/dotnet/macOS/monotouch-test.csproj "/bl:$(abspath $@.binlog)" $(CONFIG_ARGUMENT) $(BUILD_PARAMETERS) $(BUILD_ARGUMENTS) /p:UseMonoRuntime=false $(if $(BUILD_ARGUMENTS),,$(UNIVERSAL_BUILD_ARGUMENTS)) $(DOTNET_BUILD_VERBOSITY)

exec: $(TARGETS)
	$(Q) echo "Running monotouch-test: $(COLOR_GRAY)$(abspath $(TOP)/tests/monotouch-test/dotnet/macOS/bin/*/$(DOTNET_TFM)-macos/monotouchtest.app/Contents/MacOS/monotouchtest) $(ARGUMENTS)$(COLOR_CLEAR)"
	$(Q) echo "Writing output to: $(COLOR_GRAY)$(LOGFILENAME)$(COLOR_CLEAR)"
	$(Q) mkdir -p "$(dir $(LOGFILENAME))"
	$(Q) echo "VM: CoreCLR" > "$(LOGFILENAME)"
	$(Q) if ! $(abspath $(TOP)/tests/monotouch-test/dotnet/macOS/bin/*/$(DOTNET_TFM)-macos/monotouchtest.app/Contents/MacOS/monotouchtest) $(ARGUMENTS) >> "$(LOGFILENAME)" 2>&1 ; then \
		echo "❌ Test run failed"; \
		grep "[[]FAIL[]]" "$(LOGFILENAME)"; \
		grep "Tests run:" "$(LOGFILENAME)"; \
		exit 1; \
	fi
	$(Q) echo "✅ Test run succeeded"
	$(Q) grep "Tests run:" "$(LOGFILENAME)"
