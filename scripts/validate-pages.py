#!/usr/bin/env python3
"""Validate the assembled, deployable Singularity Laboratories Pages site."""
from __future__ import annotations

import sys
import json
import hashlib
import shutil
import subprocess
import tempfile
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urlsplit
import xml.etree.ElementTree as ET

ROOT = Path(sys.argv[sys.argv.index("--root") + 1]).resolve() if "--root" in sys.argv else Path("_site").resolve()
errors: list[str] = []
STORY_MANIFEST_SHA256 = "6838c7b9d2cde8232d468be94aca5e50dff50b4a609ccac97d1db96026478285"
STORY_BEAT_IDS = [f"20000000-0000-4000-8000-{index:012d}" for index in range(1, 8)]

class Document(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.ids: set[str] = set()
        self.links: list[tuple[str, str]] = []
        self.scripts: list[str] = []
        self._script_enabled = False
        self._script_buffer: list[str] = []
    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        values = dict(attrs)
        if tag == "script":
            script_type = (values.get("type") or "").lower()
            self._script_enabled = script_type in {"", "text/javascript", "application/javascript", "module"}
            self._script_buffer = []
        element_id = values.get("id")
        if element_id:
            if element_id in self.ids:
                errors.append(f"duplicate id #{element_id}")
            self.ids.add(element_id)
        if tag == "a" and values.get("name"):
            self.ids.add(values["name"] or "")
        for attr in ("href", "src"):
            value = values.get(attr)
            if value:
                self.links.append((tag, value))
    def handle_data(self, data: str) -> None:
        if self._script_enabled:
            self._script_buffer.append(data)
    def handle_endtag(self, tag: str) -> None:
        if tag == "script" and self._script_enabled:
            self.scripts.append("".join(self._script_buffer))
            self._script_enabled = False
            self._script_buffer = []

def fail(message: str) -> None:
    errors.append(message)

documents: dict[Path, Document] = {}
svg_files: list[Path] = []

if not ROOT.is_dir():
    fail(f"site root does not exist: {ROOT}")
else:
    entry = ROOT / "index.html"
    if not entry.is_file() or entry.stat().st_size == 0:
        fail("assembled site is missing a non-empty root index.html")
    else:
        print(f"PASS root entry: {entry.relative_to(ROOT)}")
        if entry.name == "index.html":
            page_text = entry.read_text(encoding="utf-8")
            for required in (
                'id="hermit-companion"',
                "TheSingularityWorkshop.Hermit/experience.html",
                "hermit-integration.md",
            ):
                if required not in page_text:
                    fail(f"laboratory entry page is missing Hermit companion integration marker: {required}")
            if 'Not embedded' not in page_text or 'does not share a session' not in page_text:
                fail("Hermit companion preview must disclose that it is not a live embedded session")

    html_files = sorted(ROOT.rglob("*.html"))
    if not html_files:
        fail("site contains no HTML documents")

    for path in html_files:
        parser = Document()
        try:
            parser.feed(path.read_text(encoding="utf-8"))
            parser.close()
            documents[path.resolve()] = parser
            if path.name == "first-person.html":
                page_text = path.read_text(encoding="utf-8")
                for required in ("data-interact", "KeyW", "pointerLockElement", "evidence", "does not dispatch a C# experiment", "storybuilder-manifest-sha256", "storyBeatId:", "workshop.navigation.move", "workshop.navigation.look", "workshop.navigation.inspect", "ArrowUp", "ArrowDown", "keyboard.key-up", "fsm-userio.first-person-navigation.v1", "source.released", "visibilitychange", "first-person-userio-integration.md"):
                    if required not in page_text:
                        fail(f"first-person experience is missing required interaction/evidence marker: {required}")
            if path.name == "shrink-ray.html":
                page_text = path.read_text(encoding="utf-8")
                for required in ("three mutually exclusive outcomes", "not a physical pickup interaction", "physically holding an animal", "shrink-ray-world-integration.md"):
                    if required not in page_text:
                        fail(f"shrink-ray specimen is missing experience/evidence boundary marker: {required}")
            if path.name == "opening.html":
                page_text = path.read_text(encoding="utf-8")
                for required in ("MANIFEST_URL", "crypto.subtle.digest", "prefers-reduced-motion", "aria-live", "begin", "skip", "replay", "first-person.html"):
                    if required not in page_text:
                        fail(f"cinematic opening is missing required source/accessibility/control marker: {required}")
            if parser.scripts:
                node = shutil.which("node")
                if node is None:
                    fail(f"{path.relative_to(ROOT)}: Node.js is required to syntax-check inline scripts")
                else:
                    for script_index, script in enumerate(parser.scripts, start=1):
                        suffix = ".mjs" if "type=\"module\"" in path.read_text(encoding="utf-8") else ".js"
                        temp_path: Path | None = None
                        try:
                            with tempfile.NamedTemporaryFile("w", suffix=suffix, encoding="utf-8", delete=False) as temporary:
                                temporary.write(script)
                                temp_path = Path(temporary.name)
                            checked = subprocess.run([node, "--check", str(temp_path)], capture_output=True, text=True, check=False)
                            if checked.returncode != 0:
                                fail(f"{path.relative_to(ROOT)}: inline script {script_index} failed Node syntax check: {checked.stderr.strip()}")
                        finally:
                            if temp_path is not None:
                                temp_path.unlink(missing_ok=True)
        except (OSError, UnicodeError) as exc:
            fail(f"cannot parse {path.relative_to(ROOT)}: {exc}")

    for source, parser in documents.items():
        for _tag, raw in parser.links:
            parsed = urlsplit(raw)
            if parsed.scheme or parsed.netloc or raw.startswith("//"):
                continue
            target_text = unquote(parsed.path)
            if not target_text:
                target = source
            else:
                target = ((ROOT / target_text.lstrip("/")) if parsed.path.startswith("/") else (source.parent / target_text)).resolve()
            if not target.is_relative_to(ROOT):
                fail(f"{source.relative_to(ROOT)}: local target escapes the site root: {raw}")
                continue
            if target.is_dir():
                target = target / "index.html"
            if not target.is_file():
                fail(f"{source.relative_to(ROOT)}: missing local target {raw}")
                continue
            if parsed.fragment and target.suffix.lower() in {".html", ".htm"}:
                target_doc = documents.get(target.resolve())
                if target_doc and unquote(parsed.fragment) not in target_doc.ids:
                    fail(f"{source.relative_to(ROOT)}: missing fragment {raw}")

    svg_files = sorted(ROOT.rglob("*.svg"))
    for path in svg_files:
        try:
            ET.parse(path)
        except (ET.ParseError, OSError) as exc:
            fail(f"invalid SVG {path.relative_to(ROOT)}: {exc}")

    required_assets = (
        "assets/laboratory-lifecycle.svg",
        "assets/teaching-research-campus-map.svg",
        "assets/laboratory-domain-map.svg",
    )
    for relative in required_assets:
        asset = ROOT / relative
        if not asset.is_file() or asset.stat().st_size == 0:
            fail(f"required authored visual is missing: {relative}")

    if not (ROOT / ".nojekyll").is_file():
        fail("site is missing .nojekyll")

    manifest_path = ROOT / "data" / "StoryBuilderOpening" / "storybuilder-authored-scene-beat.v1.json"
    map_path = ROOT / "data" / "StoryBuilderOpening" / "laboratories-opening-consumer-map.v1.json"
    if not manifest_path.is_file() or not map_path.is_file():
        fail("site is missing the pinned StoryBuilder scene manifest or Laboratories consumer map")
    else:
        try:
            manifest_bytes = manifest_path.read_bytes()
            manifest_digest = hashlib.sha256(manifest_bytes).hexdigest()
            if manifest_digest != STORY_MANIFEST_SHA256:
                fail(f"StoryBuilder scene manifest digest mismatch: {manifest_digest}")
            manifest = json.loads(manifest_bytes)
            consumer_map = json.loads(map_path.read_text(encoding="utf-8"))
            beat_ids = [beat.get("id") for beat in manifest.get("beats", [])]
            mapped_ids = [item.get("beatId") for item in consumer_map.get("mappings", [])]
            if manifest.get("schema") != "storybuilder.authored-scene-beat.v1":
                fail("StoryBuilder scene manifest has an unsupported schema")
            if manifest.get("sceneRevisionId") != "10000000-0000-4000-8000-000000000003":
                fail("StoryBuilder scene manifest revision does not match the reviewed pin")
            if beat_ids != STORY_BEAT_IDS:
                fail("StoryBuilder scene manifest beat identities/order do not match the reviewed proposal")
            if mapped_ids != STORY_BEAT_IDS:
                fail("Laboratories consumer map does not cover the seven canonical beats in authored order")
            if consumer_map.get("source", {}).get("manifestSha256") != STORY_MANIFEST_SHA256:
                fail("Laboratories consumer map does not pin the exact StoryBuilder manifest digest")
            print("PASS pinned StoryBuilder scene manifest and seven-beat consumer map")
        except (OSError, UnicodeError, json.JSONDecodeError) as exc:
            fail(f"cannot validate pinned StoryBuilder scene data: {exc}")

if errors:
    print("Pages validation failed:", file=sys.stderr)
    for error in errors:
        print(f" - {error}", file=sys.stderr)
    sys.exit(1)

print(f"PASS: {len(documents)} HTML documents and {len(svg_files)} SVG assets validated.")
