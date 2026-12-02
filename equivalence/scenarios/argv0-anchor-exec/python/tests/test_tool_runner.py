from equiv_core import tool_runner


def test_runs_pull():
    tool_runner.run_pull("/srv/repo")
