TOP=../..

include $(TOP)/Make.config

TARGETS=

ifeq ("$(BENCHMARK_OUTPUT_PATH)","")
BENCHMARK_OUTPUT_PATH:=$(abspath $(CURDIR)/output/$(shell date +%Y-%m-%d--%H:%M:%S))
endif
export BENCHMARK_OUTPUT_PATH
BINLOG_TIMESTAMP:=$(shell date +%Y-%m-%d--%H:%M:%S)

PERFLOGFILENAME:=$(BENCHMARK_OUTPUT_PATH)/perflog-$(shell date +%Y-%m-%d--%H:%M:%S).log

build-perftest: export XAMARIN_RUNTIME=CoreCLR
build-perftest: $(TARGETS)
	$(Q) $(MAKE) build-perf-test

RUNTIME_IDENTIFIER?=osx-x64

build-perf-test: $(TARGETS)
	$(Q) test -n "$(XAMARIN_RUNTIME)" || ( echo "❌ XAMARIN_RUNTIME must be set! ❌"; exit 1)
	$(Q) rm -Rf bin/$(XAMARIN_RUNTIME) obj/$(XAMARIN_RUNTIME)
	$(Q) echo "BUILD    perftest.csproj (binlog: $(abspath $@-$(XAMARIN_RUNTIME)-$(BINLOG_TIMESTAMP).binlog))"
	$(Q) cd dotnet && $(DOTNET) build $(abspath dotnet/perftest.csproj) "/bl:$(abspath $@-$(XAMARIN_RUNTIME)-$(BINLOG_TIMESTAMP).binlog)" $(BUILD_PARAMETERS) /p:Configuration=$(XAMARIN_RUNTIME) /p:_XamarinRuntime=$(XAMARIN_RUNTIME) /p:RuntimeIdentifier=$(RUNTIME_IDENTIFIER) $(DOTNET_BUILD_VERBOSITY)

run-perftest-with-runtime: export XAMARIN_RUNTIME=CoreCLR
run-perftest-with-runtime: $(TARGETS)
	$(Q) $(MAKE) run-perftest-runtime

run-perftest-dotnet:
	$(Q) $(MAKE) run-perftest
	@echo "Log files were stored in $(BENCHMARK_OUTPUT_PATH)"

perftest:
	$(Q) $(MAKE) run-perftest

run-perftest: $(TARGETS)
	$(Q) $(MAKE) build-perftest
	$(Q) $(MAKE) run-perftest-with-runtime
	@echo "Log files were stored in $(BENCHMARK_OUTPUT_PATH)"

run-perftest-runtime:
	@echo "Running perftest ($(XAMARIN_RUNTIME)) and writing output to $(PERFLOGFILENAME)..."
	$(Q) mkdir -p $(BENCHMARK_OUTPUT_PATH)
	$(Q) echo "VM: $(XAMARIN_RUNTIME)" > $(PERFLOGFILENAME)
	$(Q) set -o pipefail; (time $(abspath dotnet/bin/$(XAMARIN_RUNTIME)/$(DOTNET_TFM)-macos/$(RUNTIME_IDENTIFIER)/perftest.app/Contents/MacOS/perftest) $(ARGUMENTS) 2>&1) 2>&1 | tee -a $(PERFLOGFILENAME)
