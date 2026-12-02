#!/bin/sh
set -eu

program=$1
fixtures=$(mktemp -d build/cli-regression.XXXXXX)
trap 'rm -f "$fixtures"/known.txt "$fixtures"/repeated.txt "$fixtures"/invalid.txt "$fixtures"/out "$fixtures"/err; rmdir "$fixtures"' EXIT

fail() {
    printf 'CLI regression failed: %s\n' "$*" >&2
    cat "$fixtures/out" "$fixtures/err" >&2
    exit 1
}

expect_result() {
    input=$1 frames=$2 algorithm=$3 hits=$4 faults=$5
    "$program" "$input" "$frames" "$algorithm" >"$fixtures/out" 2>"$fixtures/err" ||
        fail "$algorithm with $frames frame(s) exited unsuccessfully"
    [ ! -s "$fixtures/err" ] || fail "$algorithm wrote to stderr"
    awk -v hits="$hits" -v faults="$faults" '
        { sub(/\r$/, "") }
        / \| Durum: HIT$/ { ++hit_steps }
        / \| Durum: FAULT$/ { ++fault_steps }
        /^Toplam sayfa isabeti: / { ++hit_summaries; reported_hits = $NF }
        /^Toplam sayfa hat.*: / { ++fault_summaries; reported_faults = $NF }
        END {
            exit !(hit_steps == hits && fault_steps == faults &&
                   hit_summaries == 1 && fault_summaries == 1 &&
                   reported_hits == hits && reported_faults == faults)
        }
    ' "$fixtures/out" || fail "$algorithm with $frames frame(s): expected $hits hits and $faults faults"
}

expect_error() {
    diagnostic=$1
    shift
    status=0
    "$program" "$@" >"$fixtures/out" 2>"$fixtures/err" || status=$?
    [ "$status" -eq 1 ] && [ ! -s "$fixtures/out" ] &&
        grep -F "$diagnostic" "$fixtures/err" >/dev/null ||
        fail "expected error '$diagnostic' for $*"
}

printf '1 2 3 1 4 1\n' >"$fixtures/known.txt"
printf '0 0 1 1 0\n' >"$fixtures/repeated.txt"

# At page 4, FIFO and Clock evict page 1. LRU and OPT keep it.
expect_result "$fixtures/known.txt" 3 fifo 1 5
expect_result "$fixtures/known.txt" 3 clock 1 5
expect_result "$fixtures/known.txt" 3 lru 2 4
expect_result "$fixtures/known.txt" 3 opt 2 4
for algorithm in fifo clock lru opt; do
    expect_result "$fixtures/repeated.txt" 1 "$algorithm" 2 3
done

for frames in 0 -1 abc 1x 2147483648; do
    expect_error 'Cerceve sayisi pozitif tam sayi olmali' "$fixtures/known.txt" "$frames"
done
expect_error 'Gecersiz algoritma' "$fixtures/known.txt" 3 unknown
expect_error 'Dosya okuma hatasi' "$fixtures/missing.txt"

: >"$fixtures/invalid.txt"
expect_error 'Dosya bos hatasi' "$fixtures/invalid.txt"
printf '1 x\n' >"$fixtures/invalid.txt"
expect_error 'yalnizca rakamlardan' "$fixtures/invalid.txt"
printf '1 -2\n' >"$fixtures/invalid.txt"
expect_error 'Negatif sayfa numarasi' "$fixtures/invalid.txt"
printf '2147483648\n' >"$fixtures/invalid.txt"
expect_error 'tamsayi araligini asiyor' "$fixtures/invalid.txt"

printf 'PASS: four algorithms, one-frame repetitions, CLI errors\n'
