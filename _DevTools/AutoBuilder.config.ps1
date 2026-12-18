
#solution name to build
$solutionName = "ABAPIHF"

#set version
$versionMajor = "1"
$versionMinor = "1"
$versionBuild = GetVersionBuild
$versionRevision = "0"
#build version number
$version = GetVersion $versionMajor $versionMinor $versionBuild $versionRevision

#base folder for of the solution
$baseDir  = Resolve-Path .\..\

#release folder for of the solution
$releaseDir = Resolve-Path .\..\..\Release

#builder parameters
$buildDebugAndRelease = $false
$treatWarningsAsErrors = $true
$releaseDebugFiles = $false

#remove elder release builds for the actual version
$removeElderReleaseWithSameVersion = $true

#folders and files to exclude from the packaged release Source
$releaseSrcExcludeFolders = @('"_DevTools"', '".git"');
$releaseSrcExcludeFiles = @('".git*"');

#builds array
#include here all the solutions file to build	
$builds = @(
	@{
		#solutions filename (.sln)
		Name = "ABAPIHF";
		#msbuild optionals constants
		Constants = "";
		#projects to exclude from the release binary package
		ReleaseBinExcludeProjects = @(
			@{
				Name = "ABAPIHFSampleModel";
			},
			@{
				Name = "ABAPIHFSampleWebAPI";
			},
			@{
				Name = "ABAPIHFSampleWebAPI.ABUserLogin";
			},
			@{
				Name = "ABAPIHFSampleWebAPI.Test";
			},
			@{
				Name = "ABAPIHFModelMongo.Test";
			}
		);
		#files to include in the release binary package
		ReleaseBinIncludeFiles = @();
		#unit tests to run
		Tests = @(
			@{
				Name = "ABAPIHFSampleWebAPI.Test";
				TestDll = "ABAPIHFSampleWebAPI.Test.dll"
			},
			@{
				Name = "ABAPIHFModelMongo.Test";
				TestDll = "ABAPIHFModelMongo.Test.dll"
			}
		);
		#commands to run before packaging of the release source
		ReleaseSrcCmd = @(
			@{
				Cmd = ".\dbsql-backuptsql.bat ..\..\"
			},
			@{
				Cmd = ".\dbsql-backupsqlschema.bat ..\..\"
			}
		);
		#commands to run before packaging of the release source
		ReleaseBinCmd = @(
			@{
				Cmd = ".\packagesupdate-aviobrain.bat"
			},
			@{
				Cmd = ".\license-generatethirdparty.bat"
			},
			@{
				Cmd = ".\copylicense.bat"
			},
			@{
				Cmd = ".\dbsql-backuptsql.bat Bin"
			},
			@{
				Cmd = ".\dbsql-backupsqlschema.bat Bin"
			}
		);
	};
)