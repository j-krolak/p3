#!/usr/bin/env python3
"""Generuje README.md oraz szablony dla Ridera i VS Code z plików w src/."""
import hashlib
import json
import re
from xml.sax.saxutils import escape

from snippets import CATEGORIES, ROOT, load


def placeholders(snippet, code, render):
    if not snippet.variables:
        return code
    pattern = "|".join(rf"(?<!\w){re.escape(v)}(?!\w)" for v in snippet.variables)
    seen = set()

    def replace(match):
        name = match.group(0)
        first = name not in seen
        seen.add(name)
        return render(name, first)

    return re.sub(pattern, replace, code)


def vscode(snippets):
    result = {}
    for s in snippets:
        code = s.code.replace("\\", "\\\\").replace("$", "\\$")
        index = {v: i for i, v in enumerate(s.variables, 1)}
        code = placeholders(s, code, lambda v, first: f"${{{index[v]}:{v}}}" if first else f"${index[v]}")
        result[s.name] = {"scope": "csharp", "prefix": s.name, "description": s.desc, "body": code.split("\n")}
    return json.dumps(result, ensure_ascii=False, indent=2) + "\n"


def rider(snippets):
    lines = ['<wpf:ResourceDictionary xml:space="preserve" '
             'xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" '
             'xmlns:s="clr-namespace:System;assembly=mscorlib" '
             'xmlns:ss="urn:shemas-jetbrains-com:settings-storage-xaml" '
             'xmlns:wpf="http://schemas.microsoft.com/winfx/2006/xaml/presentation">']

    def add(kind, key, value):
        lines.append(f'\t<s:{kind} x:Key="{key}">{escape(value)}</s:{kind}>')

    for s in snippets:
        guid = hashlib.md5(s.name.encode()).hexdigest().upper()
        base = f"/Default/PatternsAndTemplates/LiveTemplates/Template/={guid}"
        scope = f"{base}/Scope/=C3001E7C0DA78E4487072B7E050D86C5"
        code = placeholders(s, s.code.replace("$", "$$"), lambda v, _: f"${v}$")
        add("Boolean", f"{base}/@KeyIndexDefined", "True")
        add("String", f"{base}/Shortcut/@EntryValue", s.name)
        add("String", f"{base}/Description/@EntryValue", s.desc)
        add("String", f"{base}/Text/@EntryValue", code)
        add("Boolean", f"{base}/Reformat/@EntryValue", "True")
        add("Boolean", f"{base}/ShortenQualifiedReferences/@EntryValue", "True")
        add("Boolean", f"{base}/Applicability/=Live/@EntryIndexedValue", "True")
        add("Boolean", f"{scope}/@KeyIndexDefined", "True")
        add("String", f"{scope}/Type/@EntryValue", "InCSharpFile")
        add("String", f"{scope}/CustomProperties/=minimumLanguageVersion/@EntryIndexedValue", "2.0")
        for order, variable in enumerate(s.variables):
            add("Int64", f"{base}/Field/={variable}/Order/@EntryValue", str(order))
            add("String", f"{base}/Field/={variable}/Expression/@EntryValue", f'constant("{variable}")')
    lines.append("</wpf:ResourceDictionary>")
    return "\n".join(lines) + "\n"


def readme(snippets):
    out = [(ROOT / "wstep.md").read_text(encoding="utf-8").rstrip(), "", "## Indeks", ""]
    for category, title in CATEGORIES.items():
        out += [f"### {title}", "", "| Skrót | Opis | Słowa kluczowe |", "|---|---|---|"]
        out += [f"| [`{s.name}`](#{s.name}) | {escape(s.desc)} | {s.tags} |"
                for s in snippets if s.category == category]
        out.append("")
    out += ["## Snippety", ""]
    for s in snippets:
        out += [f"### {s.name}", "", escape(s.desc), ""]
        if s.requires:
            out += ["Wymaga: " + ", ".join(f"[`{r}`](#{r})" for r in s.requires), ""]
        if s.variables:
            out += ["Do podmiany: " + ", ".join(f"`{v}`" for v in s.variables), ""]
        out += ["```csharp"]
        if s.usings:
            out += [f"using {u};" for u in s.usings if f"using {u};" not in s.code] + [""]
        out += [s.code, "```", "", "[↑ indeks](#indeks)", ""]
    return "\n".join(out)


def main():
    snippets = load()
    names = {s.name for s in snippets}
    for s in snippets:
        assert set(s.requires) <= names, f"{s.name}: nieznane @req"
    (ROOT / "README.md").write_text(readme(snippets), encoding="utf-8")
    (ROOT / "vscode" / "reflection.code-snippets").write_text(vscode(snippets), encoding="utf-8")
    (ROOT / "rider" / "reflection.sln.DotSettings").write_text(rider(snippets), encoding="utf-8")
    print(f"{len(snippets)} snippetów")


main()
