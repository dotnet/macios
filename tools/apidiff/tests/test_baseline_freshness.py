import contextlib
import io
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
from urllib.error import HTTPError
from urllib.parse import parse_qs, urlsplit

import check_baseline_freshness as freshness


class BaselineFreshnessTests(unittest.TestCase):
    def setUp(self):
        self.fixture = json.loads(Path(__file__).with_name("baseline_feed.json").read_text(encoding="utf-8"))
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.config = Path(folder.name) / "Make.config"
        self.write_baselines()
        feed = patch.object(freshness, "urlopen", side_effect=self.serve_fixture)
        feed.start()
        self.addCleanup(feed.stop)

    def write_baselines(self, ios="net11.0_27.9/27.9.99", tvos="net11.0_27.9/27.9.99"):
        self.config.write_text(
            f"STABLE_NUGET_VERSION_iOS={ios}\n"
            f"STABLE_NUGET_VERSION_tvOS={tvos}\n"
            "STABLE_NUGET_VERSION_MacCatalyst=net11.0_27.9/27.9.99\n"
            "STABLE_NUGET_VERSION_macOS=net11.0_27.9/27.9.99\n",
            encoding="utf-8",
        )

    def serve_fixture(self, url, *, timeout):
        if url == freshness.SERVICE_INDEX:
            return io.StringIO(json.dumps(self.fixture["index"]))
        parts = urlsplit(url)
        self.assertEqual((parts.netloc, parts.path), ("feed.invalid", "/query"))
        query = parse_qs(parts.query)
        self.assertEqual(query["prerelease"], ["false"])
        pages = self.fixture["results"][query["q"][0]]
        return io.StringIO(json.dumps(pages.get(query["skip"][0], self.fixture["empty"])))

    def run_check(self):
        stdout = io.StringIO()
        stderr = io.StringIO()
        with contextlib.redirect_stdout(stdout), contextlib.redirect_stderr(stderr):
            status = freshness.check("net11.0", self.config)
        return status, stdout.getvalue(), stderr.getvalue()

    def test_finds_newer_sdk_band_and_patch(self):
        status, stdout, stderr = self.run_check()
        self.assertEqual(status, 1)
        self.assertEqual(stderr, "")
        self.assertIn("iOS: stale (net11.0_27.9/27.9.99); update to net11.0_27.10/27.10.1", stdout)
        self.assertIn("tvOS: stale (net11.0_27.9/27.9.99); update to net11.0_27.9/27.9.100", stdout)

    def test_latest_baselines_are_current(self):
        self.write_baselines(ios="net11.0_27.10/27.10.1", tvos="net11.0_27.9/27.9.100")
        status, stdout, stderr = self.run_check()
        self.assertEqual(status, 0)
        self.assertEqual(stderr, "")
        self.assertEqual(stdout.count("up to date"), 4)

    def test_feed_failure_does_not_report_a_freshness_result(self):
        for failure in (TimeoutError("request timed out"), HTTPError("https://feed.invalid/", 503, "unavailable", {}, None)):
            with self.subTest(failure=failure), patch.object(freshness, "urlopen", side_effect=failure):
                status, stdout, stderr = self.run_check()
                self.assertEqual(status, 2)
                self.assertEqual(stdout, "")
                self.assertIn(str(failure), stderr)

    def test_missing_or_invalid_search_data_is_unavailable(self):
        pages = self.fixture["results"]["Microsoft.macOS.Ref.net11.0"]
        for data in ([], None, [{"id": "Microsoft.macOS.Ref.net11.0_27.9"}]):
            with self.subTest(data=data):
                pages["0"] = {"data": data}
                status, stdout, stderr = self.run_check()
                self.assertEqual(status, 2)
                self.assertEqual(stdout, "")
                self.assertIn("Microsoft.macOS.Ref.net11.0", stderr)

    def test_search_must_reach_end_before_the_page_limit(self):
        with patch.object(freshness, "MAX_PAGES", 2):
            status, stdout, stderr = self.run_check()
        self.assertEqual(status, 2)
        self.assertEqual(stdout, "")
        self.assertIn("did not finish within 2 pages", stderr)
