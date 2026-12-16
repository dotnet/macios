#!/bin/bash

function terminate_processes_by_name() {
  local name=$1

  if [[ "$name" != "" ]]; then
      echo "Processes having name '${name}'"
      # Use the same ps command names for logging and selecting processes.
      # shellcheck disable=SC2009
      ps acx | grep -i "$name" | sed 's/^/  /'

      # http://hints.macworld.com/article.php?story=20030620102036392
      # shellcheck disable=SC2009
      for p in $(ps acx | grep -i "$name" | awk '{print $1}'); do
          echo "Terminating process $p"
          kill -9 "$p" || echo "ERROR: Failed to terminate process ${p}"    # -9: non-catchable, non-ignorable
      done

      echo "Processes having name '${name}'. Expecting to find none since they should have been terminated"
      # shellcheck disable=SC2009
      ps acx | grep -i "$name" | while IFS= read -r process; do
        echo "ERROR: The following process is still running even though it should have been terminated"
        echo "  ${process}"
      done
  else
      echo "ERROR: terminate_processes_by_name: name parameter not set"
  fi
}

terminate_processes_by_name "Simulator"
