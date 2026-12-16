"""Run the Tempus HTTP checks on a private local copy of the demo database."""

import base64
import concurrent.futures
from contextlib import closing
import hashlib
import http.cookiejar
import json
from pathlib import Path
import re
import secrets
import shutil
import sqlite3
import subprocess
import tempfile
import threading
import time
import urllib.error
import urllib.request


ROOT = Path(__file__).resolve().parents[1]
DEMO = ROOT / "Demodaten" / "tempus.sqlite3"
TEMPUS = ROOT / "Tempus.Web" / "bin" / "Release" / "net10.0" / "Tempus.dll"
DAY = "2026-11-23"
REPORT = "/api/state?month=2026-11"
USER_COUNT = 10
ROUNDS = 3


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def seed_accounts(database, password):
    salt = secrets.token_bytes(16)
    digest = hashlib.pbkdf2_hmac("sha256", password.encode(), salt, 210_000)
    password_hash = ".".join(base64.b64encode(part).decode() for part in (salt, digest))
    with closing(sqlite3.connect(database)) as connection, connection:
        for index in range(USER_COUNT):
            role = "Entwicklungsleitung" if index == 0 else "Mitarbeit"
            person = connection.execute(
                "insert into people(name, login, role, start, opening, hash) values (?, ?, ?, ?, 0, ?)",
                (f"Lasttest {index}", f"test.last{index}", role, DAY, password_hash),
            ).lastrowid
            connection.execute("insert into plans values (?, ?, ?)", (person, DAY, "480,480,480,480,480,0,0"))
        return connection.execute("select id from projects where name = 'Kundenportal'").fetchone()[0]


def request(client, url, path, payload=None):
    data = json.dumps(payload).encode() if payload is not None else None
    operation = urllib.request.Request(
        url + path, data=data, headers={"Content-Type": "application/json", "X-Tempus": "1"}
    )
    start = time.perf_counter()
    try:
        response = client.open(operation, timeout=8)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        body = response.read()
        return response.code, json.loads(body) if body else None, time.perf_counter() - start


def login(url, index, password):
    client = urllib.request.build_opener(urllib.request.ProxyHandler({}), urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))
    code, _, _ = request(client, url, "/api/login", {"login": f"test.last{index}", "password": password})
    assert code == 204, f"Login of test account {index}: HTTP {code}"
    return client


def booking(project, start, end, pause=0):
    return {"day": DAY, "from": start, "to": end, "pause": pause, "projectId": project, "note": "Lokaler Test"}


def parallel_request(pool, clients, url, operations):
    start_gate = threading.Barrier(len(clients), timeout=10)

    def perform(client, operation):
        start_gate.wait()
        started = time.perf_counter()
        return request(client, url, *operation), started

    pending = [pool.submit(perform, client, operation) for client, operation in zip(clients, operations, strict=True)]
    replies, starts = zip(*(result.result() for result in pending), strict=True)
    return replies, round(1000 * (max(starts) - min(starts)), 2)


def check_cases(url, password, project):
    clients = [login(url, index, password) for index in range(USER_COUNT)]
    same_person = login(url, 0, password)
    assert request(clients[0], url, "/api/entries", booking(project, "08:00", "12:30", 30))[0] == 204
    before = request(clients[0], url, REPORT)[1]
    assert before["summary"]["actual"] == 240
    errors = []
    for invalid in (booking(project, "14:00", "15:00", 60), booking(project, "15:00", "14:00")):
        code, body, _ = request(clients[0], url, "/api/entries", invalid)
        assert code == 400 and body["error"], (code, body)
        errors.append(body["error"])
        after = request(clients[0], url, REPORT)[1]
        assert (after["entries"], after["summary"]) == (before["entries"], before["summary"])

    with concurrent.futures.ThreadPoolExecutor(max_workers=USER_COUNT) as pool:
        race, start_skew = parallel_request(pool, [clients[0], same_person], url, [
            ("/api/entries", booking(project, "14:00", "15:00")),
            ("/api/entries", booking(project, "14:30", "15:30")),
        ])
        assert sorted(code for code, _, _ in race) == [204, 400], race
        rejection = next(body["error"] for code, body, _ in race if code == 400)
        assert "überschneidet" in rejection, rejection
        after_race = request(clients[0], url, REPORT)[1]
        assert len(after_race["entries"]) == 2 and after_race["summary"]["actual"] == 300

        times = {"Buchung speichern": [], "Monatsübersicht": [], "Projektbericht": []}
        for round_index in range(ROUNDS):
            entry = booking(project, f"{16 + round_index:02d}:00", f"{17 + round_index:02d}:00")
            writes, _ = parallel_request(pool, clients, url, [("/api/entries", entry)] * USER_COUNT)
            reads, _ = parallel_request(pool, clients, url, [("/api/project-report?month=2026-11",)] + [(REPORT,)] * (USER_COUNT - 1))
            for operation, records, expected in zip(times, (writes, reads[1:], reads[:1]), (204, 200, 200), strict=True):
                assert all(code == expected for code, _, _ in records), [code for code, _, _ in records]
                times[operation].extend(seconds for _, _, seconds in records)

    for index, client in enumerate(clients):
        code, payload, _ = request(client, url, REPORT)
        assert code == 200 and len(payload["entries"]) == ROUNDS + (2 if index == 0 else 0)
        assert payload["summary"]["actual"] == ROUNDS * 60 + (300 if index == 0 else 0)
    assert all(max(values) < 2.0 for values in times.values()), times
    return {
        "FEHLER-01": {"errors": errors, "retained_minutes": 240},
        "LAST-01": {"statuses": [code for code, _, _ in race], "error": rejection,
                    "client_start_skew_ms": start_skew, "retained_new_minutes": 60},
        "LAST-02 lokal": {operation: {"samples": len(values), "max_ms": round(1000 * max(values), 1)} for operation, values in times.items()},
    }


def main():
    original_hash = sha256(DEMO)
    with tempfile.TemporaryDirectory(prefix="tempus-mehrbenutzer-") as directory:
        folder = Path(directory)
        database = folder / DEMO.name
        log = folder / "tempus.log"
        shutil.copyfile(DEMO, database)
        assert sha256(database) == original_hash
        password = secrets.token_urlsafe(24)
        project = seed_accounts(database, password)
        with log.open("wb") as output:
            app = subprocess.Popen(
                ["dotnet", str(TEMPUS), "--Port", "0", "--DataDir", str(folder), "--NoBrowser", "true"],
                stdout=output, stderr=subprocess.STDOUT, creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0),
            )
            try:
                deadline = time.monotonic() + 20
                url = None
                while app.poll() is None and time.monotonic() < deadline:
                    address = re.search(r"http://127\.0\.0\.1:\d+", log.read_text(encoding="utf-8", errors="replace"))
                    if address:
                        url = address.group()
                        break
                    time.sleep(0.1)
                if url is None:
                    raise RuntimeError(log.read_text(encoding="utf-8", errors="replace"))
                result = check_cases(url, password, project)
                assert app.poll() is None
            finally:
                if app.poll() is None:
                    app.terminate()
                    app.wait(timeout=10)

        fresh_copy = folder / "wiederhergestellt.sqlite3"
        shutil.copyfile(DEMO, fresh_copy)
        assert sha256(DEMO) == sha256(fresh_copy) == original_hash
        with closing(sqlite3.connect(fresh_copy)) as connection:
            assert connection.execute("select count(*) from people where login like 'test.last%'").fetchone()[0] == 0
        result["Wiederherstellung"] = {"sha256": original_hash, "test_accounts_in_fresh_copy": 0}
        print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
