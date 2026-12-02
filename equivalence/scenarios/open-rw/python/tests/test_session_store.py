from equiv_core import session_store


def test_opens_session():
    session_store.open_session()
