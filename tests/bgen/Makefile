TOP=../..
include $(TOP)/Make.config

run-tests run-unit-tests:
	$(Q) $(DOTNET) test $(TEST_FILTER) bgen-tests.csproj

build:
	$(Q_BUILD) $(DOTNET) build bgen-tests.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)
