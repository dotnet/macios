#!/usr/bin/env bash
set -euo pipefail

if [[ "${BUILD_REASON:-}" != "Manual" ]]; then
	queued_day=$(date -u -d "${BUILD_QUEUEDTIME:?Build.QueuedTime was not provided}" +%u)
	if [[ "$queued_day" != "7" ]]; then
		echo "Skipping fuzzing: scheduled fuzzing only runs on Sundays."
		exit 0
	fi
fi

echo "##vso[task.setvariable variable=shouldFuzz;isOutput=true]true"
