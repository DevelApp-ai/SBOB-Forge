from equiv_core import tool_runner


def test_runs_status_and_probe():
    tool_runner.run_status()
    tool_runner.run_probe()
