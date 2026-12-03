#!/usr/bin/env python3
"""Validação estática do projeto KAIRO. Não substitui a compilação do Unity."""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path

import yaml
import tree_sitter_c_sharp
from tree_sitter import Language, Parser

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / "KairoUnity"
UNITY_VERSION = "6000.3.29f1"


def fail(message: str) -> None:
    print(f"::error::{message}")
    raise SystemExit(1)


def validate_json_files() -> int:
    files = [
        PROJECT / "Packages" / "manifest.json",
        *PROJECT.glob("Assets/**/*.asmdef"),
    ]
    if not files:
        fail("Nenhum arquivo de manifesto/assembly foi encontrado.")

    for path in files:
        try:
            with path.open("r", encoding="utf-8") as stream:
                json.load(stream)
        except (OSError, json.JSONDecodeError) as exc:
            fail(f"JSON inválido em {path.relative_to(ROOT)}: {exc}")
    print(f"OK: {len(files)} arquivos JSON/asmdef válidos.")
    return len(files)


def validate_yaml_files() -> int:
    files = sorted((ROOT / ".github" / "workflows").glob("*.yml"))
    if not files:
        fail("Nenhum workflow YAML foi encontrado.")

    for path in files:
        try:
            with path.open("r", encoding="utf-8") as stream:
                list(yaml.compose_all(stream))
        except yaml.YAMLError as exc:
            fail(f"YAML inválido em {path.relative_to(ROOT)}: {exc}")
    print(f"OK: {len(files)} workflows YAML analisados.")
    return len(files)


def validate_project_layout() -> None:
    version_file = PROJECT / "ProjectSettings" / "ProjectVersion.txt"
    manifest = PROJECT / "Packages" / "manifest.json"
    builder = PROJECT / "Assets/_Project/Scripts/Editor/KairoCIBuilder.cs"
    generator = PROJECT / "Assets/_Project/Scripts/Editor/KairoWorldGenerator.cs"
    runtime_asmdef = PROJECT / "Assets/_Project/Scripts/Kairo.Runtime.asmdef"
    editor_asmdef = PROJECT / "Assets/_Project/Scripts/Editor/Kairo.Editor.asmdef"

    for path in (version_file, manifest, builder, generator, runtime_asmdef, editor_asmdef):
        if not path.is_file():
            fail(f"Arquivo obrigatório ausente: {path.relative_to(ROOT)}")

    version_text = version_file.read_text(encoding="utf-8").strip()
    expected_version_line = f"m_EditorVersion: {UNITY_VERSION}"
    if version_text != expected_version_line:
        fail(
            f"Versão Unity inesperada. Esperada a linha "
            f"{expected_version_line!r}; encontrada {version_text!r}."
        )

    dependencies = json.loads(manifest.read_text(encoding="utf-8"))["dependencies"]
    for package in (
        "com.unity.inputsystem",
        "com.unity.render-pipelines.universal",
        "com.unity.ugui",
    ):
        if package not in dependencies:
            fail(f"Pacote obrigatório ausente do manifest.json: {package}")

    build_source = builder.read_text(encoding="utf-8")
    if "BuildAndroid" not in build_source or "BuildPipeline.BuildPlayer" not in build_source:
        fail("O método de build Android não contém chamada BuildPipeline.BuildPlayer.")

    world_source = generator.read_text(encoding="utf-8")
    if "Hoshimura_Blockout.unity" not in world_source or "GenerateHoshimura" not in world_source:
        fail("O gerador da cena Hoshimura não contém o caminho/nome esperado.")

    print(f"OK: layout Unity {UNITY_VERSION}, pacotes e pontos de entrada presentes.")


def validate_csharp_syntax() -> int:
    parser = Parser(Language(tree_sitter_c_sharp.language()))
    files = sorted((PROJECT / "Assets").rglob("*.cs"))
    if not files:
        fail("Nenhum arquivo C# foi encontrado em Assets.")

    errors: list[str] = []
    for path in files:
        source = path.read_bytes()
        tree = parser.parse(source)
        if not tree.root_node.has_error:
            continue

        stack = [tree.root_node]
        while stack:
            node = stack.pop()
            if node.type == "ERROR" or node.is_missing:
                line = node.start_point.row + 1
                column = node.start_point.column + 1
                excerpt = source[node.start_byte:node.end_byte][:120].decode("utf-8", "replace")
                errors.append(
                    f"{path.relative_to(ROOT)}:{line}:{column}: "
                    f"{node.type} perto de {excerpt!r}"
                )
            stack.extend(reversed(node.children))

    if errors:
        for error in errors:
            print(f"::error::{error}")
        fail(f"Tree-sitter encontrou {len(errors)} erro(s) de sintaxe C#.")

    print(f"OK: sintaxe C# analisada em {len(files)} arquivos.")
    return len(files)


def main() -> None:
    validate_json_files()
    validate_yaml_files()
    validate_project_layout()
    count = validate_csharp_syntax()
    print(
        f"VALIDAÇÃO ESTÁTICA CONCLUÍDA: {count} arquivos C# sem erros de sintaxe. "
        "Isto não equivale a uma compilação Unity."
    )


if __name__ == "__main__":
    main()
