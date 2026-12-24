#!/usr/bin/env bash
# Installs the three separately bundled apps on one simulator and proves that they use one store:
# game first, second game, admin app, relaunch, and removal of the admin app.
# Run from the folder that holds Good.Frame and Good.Family.
set -euo pipefail
group=group.com.phillipfisher.goodgames
family=com.phillipfisher.goodfamily
a=com.phillipfisher.goodframe.samplea
b=com.phillipfisher.goodframe.sampleb
out=artifacts/ios
mkdir -p "$out"
find_app() { find "$1/bin/Debug" -maxdepth 4 -name '*.app' -path '*iossimulator*' | head -1; }
familyApp=$(find_app Good.Family/src/Good.Family.App)
aApp=$(find_app Good.Frame/samples/Good.Frame.SampleA)
bApp=$(find_app Good.Frame/samples/Good.Frame.SampleB)
for app in "$familyApp" "$aApp" "$bApp"; do ditto -c -k --keepParent "$app" "$out/$(basename "$app" .app)-simulator.zip"; done

runtime=$(xcrun simctl list runtimes ios available -j | python3 -c 'import json,sys; print(json.load(sys.stdin)["runtimes"][-1]["identifier"])')
type=$(xcrun simctl list devicetypes -j | python3 -c 'import json,sys; print([d["identifier"] for d in json.load(sys.stdin)["devicetypes"] if "iPhone" in d["name"]][-1])')
sim=$(xcrun simctl create GoodFrameGroup "$type" "$runtime")
trap 'xcrun simctl delete "$sim"' EXIT
xcrun simctl bootstatus "$sim" -b

run() { # bundle id, screenshot name
  xcrun simctl launch "$sim" "$1"
  sleep 15
  xcrun simctl io "$sim" screenshot "$out/$2.png"
  xcrun simctl spawn "$sim" launchctl list | grep -q "$1" || { echo "::error::$1 is not running"; exit 1; }
}
container() { xcrun simctl get_app_container "$sim" "$1" "$group"; }
query() { sqlite3 "$(find "$(container "$1")" -name family.db)" "$2"; }

xcrun simctl install "$sim" "$aApp"
run "$a" 1-game-first
first=$(query "$a" "select id from profiles")
[ -n "$first" ] || { echo "::error::The first game created no player"; exit 1; }
xcrun simctl install "$sim" "$bApp"
run "$b" 2-second-game
xcrun simctl install "$sim" "$familyApp"
run "$family" 3-admin-app
[ "$(container "$a")" = "$(container "$b")" ] && [ "$(container "$a")" = "$(container "$family")" ] || { echo "::error::The apps have different containers"; exit 1; }
[ "$(query "$family" "select id from profiles")" = "$first" ] || { echo "::error::The apps do not share one player"; exit 1; }

xcrun simctl terminate "$sim" "$a"
run "$a" 4-relaunch
xcrun simctl uninstall "$sim" "$family"
xcrun simctl terminate "$sim" "$a"
run "$a" 5-after-admin-removed
[ "$(query "$a" "select id from profiles")" = "$first" ] || { echo "::error::The player changed"; exit 1; }
echo "One player across all apps: OK"
