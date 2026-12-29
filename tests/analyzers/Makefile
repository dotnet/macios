TOP=../..
include $(TOP)/Make.config

build:
	$(Q_BUILD) $(DOTNET) build Microsoft.Macios.Analyzers.Tests.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)

run-tests:
	$(Q) $(DOTNET) test Microsoft.Macios.Analyzers.Tests.csproj $(MSBUILD_VERBOSITY)
