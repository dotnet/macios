# Benchmarks

This folder contains a test suite to test performance in .NET for Apple platforms.

The test suite runs in .NET with CoreCLR.

## Running the benchmarks

Run the test suite:

```shell
make run-perftest
```

```shell
make run-perftest
```

## Results

At the end of the test run, something like this will be printed:

> Log files were stored in xamarin-macios/tests/perftest/output/2021-04-22--21:43:28

and that's where you'll find log files. Console output from the executable is
stored as perflog-[timestamp].log, while BenchmarkDotNet results are exported
to the results/ subfolder (in json, markdown, csv and html formats).

There's no easy way to compare results across variations or runs (yet), the
exported results will have to be examined by a human and compared that way.
