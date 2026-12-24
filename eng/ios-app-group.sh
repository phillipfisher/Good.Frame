#!/usr/bin/env bash
# Installs the three separately bundled apps on one simulator and proves that they use one store:
# game first, second game, admin app, relaunch, and removal of the admin app.
# Run from the folder that holds Good.Frame and Good.Family.
set -euo pipefail
# macOS has no timeout command. A stuck simulator must fail the job, not block it.
limit() { perl -e 'alarm shift; exec @ARGV' "$@"; }
step() { echo "== $(date +%T) $*"; }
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

xcrun simctl list runtimes ios available -j >/dev/null # The first call can answer before every device type is known.
read -r runtime type < <(SDK=$(xcrun --sdk iphonesimulator --show-sdk-version) python3 -c '
import json, os, re, subprocess, sys, time
for attempt in range(12):
    runtimes = json.loads(subprocess.check_output(["xcrun", "simctl", "list", "runtimes", "ios", "available", "-j"]))["runtimes"]
    runtimes.sort(key=lambda r: not r["version"].startswith(os.environ["SDK"]))
    for r in runtimes[:1]:
        phones = [(int(m[1]), d["identifier"]) for d in r["supportedDeviceTypes"] if (m := re.fullmatch(r"iPhone (\d+)e?( Pro| Pro Max| Plus)?", d["name"]))]
        if phones:
            print(r["identifier"], max(phones)[1])
            sys.exit()
        print(r["identifier"], "lists only", [d["name"] for d in r["supportedDeviceTypes"]], file=sys.stderr)
    time.sleep(10)
sys.exit("No regular iPhone simulator is available.")')
step "$runtime $type"
sim=$(xcrun simctl create GoodFrameGroup "$type" "$runtime")
trap 'xcrun simctl delete "$sim"' EXIT
step boot
limit 420 xcrun simctl bootstatus "$sim" -b

run() { # bundle id, screenshot name
  step "$2"
  limit 480 xcrun simctl launch "$sim" "$1"
  sleep 15
  limit 480 xcrun simctl io "$sim" screenshot "$out/$2.png"
  xcrun simctl spawn "$sim" launchctl list | grep "$1" || { echo "::error::$1 is not running"; exit 1; }
}
container() { xcrun simctl get_app_container "$sim" "$1" "$group"; }
query() { sqlite3 "$(find "$(container "$1")" -name family.db)" "$2"; }

limit 480 xcrun simctl install "$sim" "$aApp"
run "$a" 1-game-first
first=$(query "$a" "select id from profiles")
[ -n "$first" ] || { echo "::error::The first game created no player"; exit 1; }
limit 480 xcrun simctl install "$sim" "$bApp"
run "$b" 2-second-game
limit 480 xcrun simctl install "$sim" "$familyApp"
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
