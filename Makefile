runt:
	dotnet run -i "../PKWrapped/data/saves/ultra moon.sav" -o "../PKWrapped/server/data/" -s "db"
build:
	dotnet publish -c Release -r linux-x64 --self-contained true /p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
cppkw:
	cp bin/Release/net10.0/linux-x64/publish/PKBridge ../PKWrapped/server/