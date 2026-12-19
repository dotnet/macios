TOP=../../..

include $(TOP)/Make.config

build:
	$(Q_BUILD) $(DOTNET) build /bl:$@.binlog *.csproj $(DOTNET_BUILD_VERBOSITY)

run:
	$(Q_BUILD) $(DOTNET) build /bl:$@.binlog *.csproj $(MSBUILD_VERBOSITY) -t:Run
