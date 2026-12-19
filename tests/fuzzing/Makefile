TOP=../..

include $(TOP)/Make.config

# Builds the fuzzers and creates the OneFuzz drop in $(FUZZING_DROP_DIR).
# The harness targets .NET 10 (which is what OneFuzz runs), while our SDK might only have a newer runtime.
FUZZING_DROP_DIR?=$(CURDIR)/bin/fuzzing

.PHONY: weekly-fuzz
weekly-fuzz:
	$(Q_BUILD) $(DOTNET) build macios-fuzzing.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)
	$(Q) DOTNET_ROLL_FORWARD=Major $(DOTNET) bin/Debug/net10.0/macios-fuzzing.dll --prepare "$(FUZZING_DROP_DIR)" seeds
