TOP=../../../..

include $(TOP)/Make.config

.build-stamp.binlog: Makefile $(wildcard *.cs) $(wildcard *.csproj) $(wildcard *.resx) $(wildcard *.config)
	$(Q_BUILD) $(DOTNET) build *.csproj $(DOTNET_BUILD_VERBOSITY) /bl:$@

all-local:: .build-stamp.binlog
