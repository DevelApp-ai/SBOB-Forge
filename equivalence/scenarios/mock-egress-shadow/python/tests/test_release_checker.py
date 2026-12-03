from unittest import mock

from equiv_core import release_checker


def test_verifies_with_mocked_client():
    client = mock.MagicMock()
    release_checker.verify(client)
