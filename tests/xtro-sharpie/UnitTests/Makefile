TOP=../../..

include $(TOP)/Make.config


build:
	$(Q_BUILD) $(DOTNET) build UnitTests.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)

publish:
	$(DOTNET) publish UnitTests.csproj

# Example TEST_FILTER:
#    TEST_FILTER="--filter FullyQualifiedName~Xtro"
# Docs: https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-test#filter-option-details
run-tests run-unit-tests:
	$(DOTNET) test UnitTests.csproj $(TEST_FILTER)
