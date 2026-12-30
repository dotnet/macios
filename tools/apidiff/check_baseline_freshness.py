#!/usr/bin/env python3

import argparse
from http.client import HTTPException
import json
from pathlib import Path
import re
import sys
from urllib.parse import urlencode, urlsplit
from urllib.request import urlopen


SERVICE_INDEXES = (
    "https://api.nuget.org/v3/index.json",
    "https://packagefeedproxy.microsoft.io/nuget/v3/index.json",
)
MAKE_CONFIG = Path(__file__).resolve().parents[2] / "Make.config"
PLATFORMS = ("iOS", "tvOS", "MacCatalyst", "macOS")
PAGE_SIZE = 50
MAX_PAGES = 20
DOTNET_LINE = r"net([0-9]+)\.([0-9]+)"
SDK_BAND = r"([0-9]+)\.([0-9]+)"
VERSION = re.compile(r"([0-9]+(?:\.[0-9]+){2,3})(-[0-9a-zA-Z.-]+)?(?:\+[0-9a-zA-Z.-]+)?")


def read_json(url):
    try:
        with urlopen(url, timeout=15) as response:
            return json.load(response)
    except (HTTPException, OSError, ValueError) as error:
        raise ValueError(f"{url}: {error}") from None


def search_endpoint(service_index):
    index = read_json(service_index)
    resources = index.get("resources") if isinstance(index, dict) else None
    if isinstance(resources, list):
        for resource in resources:
            if not isinstance(resource, dict):
                continue
            kind = resource.get("@type")
            endpoint = resource.get("@id")
            if isinstance(kind, str) and kind.split("/", 1)[0] == "SearchQueryService" and isinstance(endpoint, str):
                parts = urlsplit(endpoint)
                if parts.scheme == "https" and parts.netloc:
                    return endpoint
    raise ValueError("the NuGet service index has no HTTPS SearchQueryService")


def parse_version(value):
    match = VERSION.fullmatch(value)
    if not match:
        raise ValueError(f"invalid package version {value!r}")
    numbers = tuple(map(int, match[1].split(".")))
    return numbers + (0,) * (4 - len(numbers)), bool(match[2])


def read_baselines(path):
    baselines = {}
    config = path.read_text(encoding="utf-8")
    for platform in PLATFORMS:
        values = re.findall(rf"^STABLE_NUGET_VERSION_{platform}[ \t]*=[ \t]*(\S+)[ \t]*$", config, re.MULTILINE)
        if len(values) != 1:
            raise ValueError(f"expected one STABLE_NUGET_VERSION_{platform} in {path.name}")
        value = values[0]
        match = re.fullmatch(rf"{DOTNET_LINE}_{SDK_BAND}/(.+)", value)
        if not match:
            raise ValueError(f"invalid STABLE_NUGET_VERSION_{platform}: {value}")
        version, prerelease = parse_version(match[5])
        if prerelease:
            raise ValueError(f"STABLE_NUGET_VERSION_{platform} is a prerelease: {value}")
        baselines[platform] = (tuple(map(int, match.groups()[:4])) + version, value)
    return baselines


def latest_pack(endpoint, platform, dotnet_line):
    prefix = f"Microsoft.{platform}.Ref.{dotnet_line}"
    package_id = re.compile(rf"{re.escape(prefix)}_{SDK_BAND}", re.IGNORECASE)
    dotnet_version = tuple(map(int, re.fullmatch(DOTNET_LINE, dotnet_line).groups()))
    best = None
    for page in range(MAX_PAGES):
        query = urlencode({
            "q": prefix, "prerelease": "false", "semVerLevel": "2.0.0",
            "skip": page * PAGE_SIZE, "take": PAGE_SIZE,
        })
        separator = "&" if urlsplit(endpoint).query else "?"
        result = read_json(endpoint + separator + query)
        data = result.get("data") if isinstance(result, dict) else None
        if not isinstance(data, list):
            raise ValueError(f"invalid search data for {prefix}")
        # The proxy can report totalHits=0 even when more pages are available.
        if not data:
            if best is None:
                raise ValueError(f"no stable reference packs found for {prefix}")
            return best
        for entry in data:
            if not isinstance(entry, dict) or not isinstance(entry.get("id"), str):
                raise ValueError(f"missing package ID in search results for {prefix}")
            match = package_id.fullmatch(entry["id"])
            if not match:
                continue
            value = entry.get("version")
            if not isinstance(value, str):
                raise ValueError(f"missing version for {entry['id']}")
            version, prerelease = parse_version(value)
            if not prerelease:
                key = dotnet_version + tuple(map(int, match.groups())) + version
                if best is None or key > best[0]:
                    best = key, f"{dotnet_line}_{match[1]}.{match[2]}/{value}"
    raise ValueError(f"search for {prefix} did not finish within {MAX_PAGES} pages")


def latest_packs(dotnet_line):
    errors = []
    for service_index in SERVICE_INDEXES:
        try:
            endpoint = search_endpoint(service_index)
            packs = {platform: latest_pack(endpoint, platform, dotnet_line) for platform in PLATFORMS}
        except ValueError as error:
            errors.append(f"{service_index}: {error}")
        else:
            for error in errors:
                print(f"Skipping NuGet feed: {error}", file=sys.stderr)
            return packs
    raise ValueError("; ".join(errors))


def check(dotnet_line, config):
    try:
        baselines = read_baselines(config)
        published = latest_packs(dotnet_line)
        results = []
        for platform, (current_key, current) in baselines.items():
            latest_key, latest = published[platform]
            if current_key > latest_key:
                raise ValueError(f"{platform}: configured {current} is newer than the latest result {latest}")
            results.append((platform, current, latest, current_key < latest_key))
    except (OSError, ValueError) as error:
        print(f"API baseline verification unavailable: {error}", file=sys.stderr)
        return 2

    for platform, current, latest, stale in results:
        if stale:
            print(f"{platform}: stale ({current}); update to {latest}")
        else:
            print(f"{platform}: up to date ({current})")
    return 1 if any(stale for _, _, _, stale in results) else 0


def main():
    parser = argparse.ArgumentParser(description="Check API baselines against published stable reference packs.")
    parser.add_argument("dotnet_line", help="Stable .NET line to monitor, such as net11.0")
    args = parser.parse_args()
    if not re.fullmatch(DOTNET_LINE, args.dotnet_line):
        parser.error("the stable .NET line must have the form net11.0")
    return check(args.dotnet_line, MAKE_CONFIG)


if __name__ == "__main__":
    sys.exit(main())
