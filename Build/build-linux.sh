#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
nuget=(mono "${NUGET_EXE:-/usr/local/bin/nuget.exe}")
source_url=https://api.nuget.org/v3/index.json
sdk=$(dotnet --version)
sdk_dir=$(dotnet --list-sdks | awk -v version="$sdk" '$1 == version {gsub(/[][]/, "", $2); print $2 "/" version}')
winfx="$sdk_dir/Sdks/Microsoft.NET.Sdk.WindowsDesktop/targets/Microsoft.WinFX.targets"
test -f "$winfx"

for config in Build Blend LiteGL LoadResource Relative; do
    "${nuget[@]}" restore "$config/packages.config" -PackagesDirectory packages \
        -NonInteractive -Source "$source_url"
done
"${nuget[@]}" install MSTest.TestFramework -Version 1.4.0 -OutputDirectory packages \
    -NonInteractive -Source "$source_url"
for target in net461 net48; do
    "${nuget[@]}" install "Microsoft.NETFramework.ReferenceAssemblies.$target" \
        -Version 1.0.3 -OutputDirectory out/refs -NonInteractive -Source "$source_url"
done
refs="$PWD/out/refs/Microsoft.NETFramework.ReferenceAssemblies.net461.1.0.3/build"
cp -R out/refs/Microsoft.NETFramework.ReferenceAssemblies.net48.1.0.3/build/.NETFramework/v4.8 "$refs/.NETFramework/"

build() {
    local name=$1
    shift
    dotnet msbuild "$name/$name.csproj" -m:1 -t:Rebuild \
        -p:Configuration=Release -p:Platform=AnyCPU -p:LangVersion=7.3 \
        -p:TargetFrameworkRootPath="$refs/" -p:PostBuildEvent= \
        -p:BuildProjectReferences=false -p:SkipGetTargetFrameworkProperties=true "$@"
}

wpf=(-p:CustomAfterMicrosoftCommonTargets="$winfx" -p:IncludePackageReferencesDuringMarkupCompilation=false)
build LiteGL "${wpf[@]}" -p:Prefer32Bit=true
for plugin in Blend Relative HelLocus Settings; do
    build "$plugin" "${wpf[@]}"
done
build LiteGLTests
build Build -p:PlatformTarget=x86
build LoadResource -p:PlatformTarget=x86

cp doc/help/LiteGLH.chm LiteGL/bin/Release/
echo 'Compiled. Prepare a copy of dbsql/ld on Windows before starting Release.'
