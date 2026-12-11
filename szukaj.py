#!/usr/bin/env python3
"""Użycie: ./szukaj.py słowo [słowo...]   (wszystkie słowa muszą pasować; bez słów: lista)"""
import sys

from snippets import load


def main(words):
    snippets = load()
    found = []
    for s in snippets:
        head = f"{s.name} {s.desc} {s.tags}".lower()
        if all(w in head or w in s.code.lower() for w in words):
            found.append((-sum(w in head for w in words), s.name != " ".join(words), s.name, s))
    found = [item[-1] for item in sorted(found, key=lambda item: item[:3])]

    exact = [s for s in found if words == [s.name]]
    if exact or len(found) == 1:
        s = (exact or found)[0]
        print(f"// {s.name}: {s.desc}")
        if s.requires:
            print(f"// wymaga: {', '.join(s.requires)}")
        print("".join(f"using {u};\n" for u in s.usings) + "\n" + s.code)
        return
    if not found:
        sys.exit("Brak wyników.")
    for s in found:
        print(f"{s.name:12} {s.desc}")
    if words:
        print("\nKod: ./szukaj.py <nazwa>")


main([w.lower() for w in sys.argv[1:]])
