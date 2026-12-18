TOP=../../..

include $(TOP)/Make.config


build:
	$(Q_BUILD) $(DOTNET) build DotNetUnitTests.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)

publish:
	$(DOTNET) publish DotNetUnitTests.csproj

# Example TEST_FILTER:
#    TEST_FILTER="--filter FullyQualifiedName~BuildMyCocoaApp"
# Docs: https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-test#filter-option-details
run-tests run-unit-tests:
	$(DOTNET) test DotNetUnitTests.csproj $(TEST_FILTER)

run-published:
	$(DOTNET) test bin/Debug/net5.0/publish/DotNetUnitTests.dll $(TEST_FILTER)
