import pathlib
import re
import textwrap
from dataclasses import dataclass

ROOT = pathlib.Path(__file__).parent
CATEGORIES = {
    "zadania": "Pod konkretne zadania (TypeCrafter, MiniTest, SharpArgs)",
    "refleksja": "Refleksja",
    "atrybuty": "Atrybuty",
    "assembly": "Assembly i AssemblyLoadContext",
}


@dataclass
class Snippet:
    name: str
    category: str
    desc: str
    tags: str
    variables: list
    requires: list
    usings: list
    code: str


def load():
    result = []
    for category in CATEGORIES:
        for path in sorted((ROOT / "src" / category).glob("*.cs")):
            text = path.read_text(encoding="utf-8")

            def meta(key):
                return re.findall(rf"^// @{key} (.+)$", text, re.M)

            body = re.search(r"^[ \t]*// @begin\n(.*?)^[ \t]*// @end", text, re.M | re.S).group(1)
            result.append(Snippet(
                name=path.stem,
                category=category,
                desc=meta("desc")[0],
                tags=meta("tags")[0],
                variables=[v.strip() for line in meta("vars") for v in line.split(",")],
                requires=meta("req"),
                usings=re.findall(r"^using ([\w.]+);", text, re.M),
                code=textwrap.dedent(body).strip("\n"),
            ))
    return result
