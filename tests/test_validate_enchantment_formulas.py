#!/usr/bin/env python3
"""Regression test of `validate_enchantment_formulas.py` (run from anywhere).

Copies the validator and the shipped `ModConfig` files into a temporary folder, then
checks that the shipped files pass, that every injected fault is rejected with a
message explaining it, and that the forms the game accepts are not rejected.

    python tests/test_validate_enchantment_formulas.py
"""
import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
VALIDATOR = ROOT / "validate_enchantment_formulas.py"
SHIPPED = ROOT / "ModConfig"
ENCHANTMENTS = "CustomEnchants_Enchantments.json"
BLUEPRINTS = "CustomEnchants_Blueprints.json"
COMPONENTS = "CustomEnchants_Components.json"

# Injected faults: (model, where, value, phrase expected in the message).
# The two loop entries share one error.
FAULTS = [
    ("109", "PointCostFormula", "DiceCount * Foo", "unknown variable 'Foo'"),
    ("109", "GoldOverrideFormula", "Value ^ 2", "character '^'"),
    ("002", "GoldOverrideFormula", "= 2000 * Bonus * Bonus", "must not start with '='"),
    ("002", "PointCostFormula", "max(Bonus, 1)", "case-sensitive"),
    ("013", "PointCostFormula", "MAX((SpellLevel), 1)", "arguments of MAX"),
    ("013", "GoldOverrideFormula", "MAX(ABS(SpellLevel), 1) * Charges", "cannot contain a call to ABS"),
    ("003", "PointCostFormula", "Value / 0", "division by zero"),
    ("003", "GoldOverrideFormula", "(1000 * Value * Value", "never closed"),
    ("004", "PointCostFormula", "PriceTable.Stat * Value", "after the point cost"),
    ("004", "GoldOverrideFormula", "PriceTable.Nope * Value * Value", "no such price"),
    ("005", "PointCostFormula", "SpellMinCasterLevel", "only in Min, Max and DefaultValue"),
    ("005", "GoldOverrideFormula", "HasMetamagic * Value", "unknown variable 'HasMetamagic'"),
    ("010", "Value.Max", "= Luck", "unknown variable 'Luck'"),
    ("010", "Value.Min", "= Фор", "is not supported by the formula evaluator"),
    ("110", "School.Min", "= Value + 1", "in a loop"),
    ("110", "Value.Min", "= School + 1", "in a loop"),
    ("110", "School.None", "Value * Bar", "unknown variable 'Bar'"),
    ("012", "Value.Min", "= SpellLevel", "no parameter of type 'Spell'"),
    ("004", "Source", "owlcat+", "does not recognise"),
    ("013", "Source", None, "has no 'Source'"),
]
EXPECTED_ERRORS = len(FAULTS) - 1

# Forms the game accepts: the validator must let them through.
TOLERATED = [
    {
        "EnchantId": "T1", "BaseName": {"enGB": "Tolerated"}, "Type": "Other", "Source": "TTRPG",
        "DynamicParams": [
            {"Name": "Max", "Type": "Slider", "Min": 1, "Max": 10},
            {"Name": "Value", "Type": "Slider", "Min": "1 + 1", "Max": "10", "DefaultValue": "5."},
            {"Name": "Mode", "EnumTypeName": "Fake.Enum", "Min": "1", "DefaultValue": "Alpha"},
            {"Name": "Metamagic", "EnumTypeName": "Fake.Metamagic"},
        ],
        "PriceTables": {"T": {"a": 1}},
        "PointCostFormula": "ROUND(MAX(Max, 2), 0) - ABS(-3) * FLOOR(1.5) + CEIL(0.5)",
        "GoldOverrideFormula": "MIN(1, MAX(2, Value)) + MAX(1, MAX(2, Value)) + HasMetamagic "
                               "+ MetamagicCount + PriceTable.T.Value",
    },
    {
        "EnchantId": "T2", "Type": "Other", "Source": "TTRPG",
        "DynamicParams": [{"Name": "Value", "Type": "Slider"}, {"Name": "Spell", "Type": "Spell"}],
        "PointCostFormula": " ", "GoldOverrideFormula": "",
    },
]


def run(folder):
    result = subprocess.run([sys.executable, VALIDATOR.name], cwd=folder, capture_output=True)
    return result.returncode, (result.stdout + result.stderr).decode("utf-8", "replace")


def read(path):
    with open(path, encoding="utf-8-sig") as handle:
        return json.load(handle)


def write(path, data):
    with open(path, "w", encoding="utf-8") as handle:
        json.dump(data, handle, indent=2, ensure_ascii=False)


def model(data, model_id):
    return next(m for m in data if m.get("EnchantId") == model_id)


def param(item, name):
    return next(p for p in item["DynamicParams"] if p.get("Name") == name)


def set_fault(data, model_id, where, value):
    """`where` is a field of the model ('GoldOverrideFormula'), of a parameter ('Value.Max')
    or the cost formula behind an enumeration value ('School.None')."""
    item = model(data, model_id)
    if "." not in where:
        item[where] = value
        return
    owner, key = where.split(".")
    if key == "None":
        param(item, owner)["EnumOverrides"]["None"]["PointCostFormula"] = value
    else:
        param(item, owner)[key] = value


def check(condition, message):
    if not condition:
        raise AssertionError(message)


def main():
    with tempfile.TemporaryDirectory(prefix="formulas_") as name:
        folder = Path(name)
        config = folder / "ModConfig"
        config.mkdir()
        shutil.copy(VALIDATOR, folder)
        for filename in (ENCHANTMENTS, BLUEPRINTS, COMPONENTS):
            shutil.copy(SHIPPED / filename, config / filename)

        # 1. The shipped files pass
        code, output = run(folder)
        check(code == 0 and "PASSED" in output, "the shipped files should pass:\n" + output)
        shipped_summary = output.strip().splitlines()[-1]

        # 2. Every injected fault is rejected, with its explanation
        original = read(config / ENCHANTMENTS)
        faulty = json.loads(json.dumps(original))
        for model_id, where, value, phrase in FAULTS:
            set_fault(faulty, model_id, where, value)
        write(config / ENCHANTMENTS, faulty)
        code, output = run(folder)
        check(code == 1, "the faults should fail the validation:\n" + output)
        check("Traceback" not in output, "the validator crashed:\n" + output)
        check(f"{ENCHANTMENTS}, model '109' (Additional Elemental Damage), PointCostFormula" in output,
              "each error should name its file, model and field:\n" + output)
        for model_id, where, value, phrase in FAULTS:
            check(phrase in output, f"missing explanation for {model_id} {where}: {phrase!r}\n{output}")
        check(f"FAILED: {EXPECTED_ERRORS} error(s)" in output,
              f"expected {EXPECTED_ERRORS} errors:\n{output}")
        check(all(f"[ERROR {number}]" in output for number in range(1, EXPECTED_ERRORS + 1)),
              "errors should be numbered:\n" + output)

        # 3. A formula hidden in the components file is seen
        components = read(config / COMPONENTS)
        components["Comp_AddStatBonus"]["PointCostFormula"] = "Foo"
        write(config / COMPONENTS, components)
        code, output = run(folder)
        check(code == 1 and "Comp_AddStatBonus" in output and "unknown variable 'Foo'" in output,
              "a formula in the components file should be checked:\n" + output)
        shutil.copy(SHIPPED / COMPONENTS, config / COMPONENTS)

        # 4. The forms the game accepts are not rejected
        write(config / ENCHANTMENTS, TOLERATED)
        code, output = run(folder)
        check(code == 0 and "PASSED" in output, "the tolerated forms should pass:\n" + output)

        # 5. A file that is not JSON fails with an explanation
        (config / BLUEPRINTS).write_text("{not json", encoding="utf-8")
        code, output = run(folder)
        check(code == 1 and "cannot be read as JSON" in output,
              "a broken file should be reported:\n" + output)

        # 6. The shipped models pass again
        shutil.copy(SHIPPED / BLUEPRINTS, config / BLUEPRINTS)
        write(config / ENCHANTMENTS, original)
        code, output = run(folder)
        check(code == 0, "the shipped models should pass again:\n" + output)

    print(shipped_summary)
    print(f"OK: {len(FAULTS)} injected faults rejected with their explanation "
          f"({EXPECTED_ERRORS} errors), tolerated forms accepted, broken file reported.")


if __name__ == "__main__":
    main()
