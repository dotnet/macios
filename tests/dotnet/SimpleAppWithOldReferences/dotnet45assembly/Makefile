TOP=../../../..

include $(TOP)/Make.config

dotnet45assembly.dll: Library.cs
	$(Q_BUILD) $(DOTNET) build *.csproj /bl:$@.binlog $(DOTNET_BUILD_VERBOSITY)

all-local:: dotnet45assembly.dll
