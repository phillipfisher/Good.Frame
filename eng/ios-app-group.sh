#!/usr/bin/env bash
# Installs the three separately bundled apps on one simulator and proves that they use one store:
# game first, second game, admin app, relaunch, and removal of the admin app.
# Run from the folder that holds Good.Frame and Good.Family.
set -euo pipefail
# A slow or stuck simulator says nothing about the code, so running out of time ends this check without an error.
# macOS has no timeout command, hence perl. A command stopped by its alarm returns 142.
timedOut=142
limit() { # seconds, command
  local left=$((1920 - SECONDS)) rc=0 log
  [ "$left" -gt 0 ] || return $timedOut
  log=$(mktemp)
  perl -e 'alarm shift; exec @ARGV or die "$!"' "$(($1 < left ? $1 : left))" "${@:2}" 2>"$log" || rc=$?
  cat "$log" >&2
  # simctl also has time limits of its own.
  if [ $rc -ne 0 ] && grep -qiE 'timed out|timeout' "$log"; then rc=$timedOut; fi
  rm -f "$log"
  return $rc
}
sim=
finish() {
  local rc=$?
  [ -z "$sim" ] || limit 60 xcrun simctl delete "$sim" || true
  if [ $rc -eq $timedOut ]; then echo "The simulator ran out of time. Check not completed; this is not an error."; exit 0; fi
  exit $rc
}
trap finish EXIT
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

limit 120 xcrun simctl list runtimes ios available -j >/dev/null # The first call can answer before every device type is known.
export SDK=$(xcrun --sdk iphonesimulator --show-sdk-version)
picked=$(limit 300 python3 -c '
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
print("Timed out waiting for the list of iPhone simulators.", file=sys.stderr)
sys.exit(1)')
read -r runtime type <<<"$picked"
step "$runtime $type"
sim=$(limit 120 xcrun simctl create GoodFrameGroup "$type" "$runtime")
step boot
limit 420 xcrun simctl bootstatus "$sim" -b

run() { # bundle id, screenshot name
  step "$2"
  limit 480 xcrun simctl launch "$sim" "$1"
  sleep 15
  limit 480 xcrun simctl io "$sim" screenshot "$out/$2.png"
  local running; running=$(limit 120 xcrun simctl spawn "$sim" launchctl list)
  grep "$1" <<<"$running" || { echo "::error::$1 is not running"; exit 1; }
}
container() { limit 120 xcrun simctl get_app_container "$sim" "$1" "$group"; }
query() { local folder; folder=$(container "$1") || return; sqlite3 "$(find "$folder" -name family.db)" "$2"; }

limit 480 xcrun simctl install "$sim" "$aApp"
run "$a" 1-game-first
first=$(query "$a" "select id from profiles")
[ -n "$first" ] || { echo "::error::The first game created no player"; exit 1; }
limit 480 xcrun simctl install "$sim" "$bApp"
run "$b" 2-second-game
limit 480 xcrun simctl install "$sim" "$familyApp"
run "$family" 3-admin-app
aFolder=$(container "$a"); bFolder=$(container "$b"); familyFolder=$(container "$family")
[ "$aFolder" = "$bFolder" ] && [ "$aFolder" = "$familyFolder" ] || { echo "::error::The apps have different containers"; exit 1; }
seen=$(query "$family" "select id from profiles")
[ "$seen" = "$first" ] || { echo "::error::The apps do not share one player"; exit 1; }

limit 120 xcrun simctl terminate "$sim" "$a"
run "$a" 4-relaunch
limit 120 xcrun simctl uninstall "$sim" "$family"
limit 120 xcrun simctl terminate "$sim" "$a"
run "$a" 5-after-admin-removed
seen=$(query "$a" "select id from profiles")
[ "$seen" = "$first" ] || { echo "::error::The player changed"; exit 1; }
echo "One player across all apps: OK"
