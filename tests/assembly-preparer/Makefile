TOP=../..
include $(TOP)/Make.config

build:
	$(Q_BUILD) $(DOTNET) build *.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)

run-tests:
	$(DOTNET) test *.csproj
