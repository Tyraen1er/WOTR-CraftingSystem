#!/usr/bin/env python3
"""Validate every formula of the custom enchantment models before compilation.

Each formula is checked the way the game evaluates it (``FormulaEvaluator.Evaluate``,
``EnchantmentScanner.ResolveDynamicEnchantment`` and ``CraftingUI.GetEvaluationVariables``
in ``src/``): a formula rejected here would fail in game, where the only symptom is a
value of -1. Every error names the file, the model and the field, quotes the formula,
states the problem and says how to fix it. A model whose ``Source`` is missing or unknown is
rejected too: the game hides it when the models are loaded.

Run from the repository root:

    python validate_enchantment_formulas.py

Exit code 0 when every formula is valid, 1 otherwise. The constants below mirror the
game code: change them together.
"""
import json
import os
import re
import sys

CONFIG_DIR = "ModConfig"
FILES_TO_CHECK = [
    "CustomEnchants.json",
    "CustomEnchants_Components.json",
    "CustomEnchants_Blueprints.json",
    "CustomEnchants_Enchantments.json",
]

# ---- What the game evaluator accepts (src/FormulaEvaluator.cs) ----
# Functions are applied one after another in this order, and never a second time.
FUNCTION_ORDER = ("MAX", "MIN", "ABS", "FLOOR", "CEIL", "ROUND")
BOUND_FIELDS = ("Min", "Max", "DefaultValue")
COST_FIELD = "PointCostFormula"
GOLD_FIELD = "GoldOverrideFormula"

# ---- Sources the game recognises (src/CustomEnchantmentsBuilder.cs, src/CraftingUI.cs) ----
# A model without one is hidden when the models are loaded, with an error in the log.
SOURCE_FIELD = "Source"
ALLOWED_SOURCES = ("TTRPG", "Owlcat", "Owlcat+", "Mod")
SOURCE_HINT = (f"set 'Source' to exactly one of {', '.join(ALLOWED_SOURCES)}: without a recognised "
               "one, the model is hidden when the models are loaded and reported in the log")

# ---- Variables the game provides (src/EnchantmentScanner.cs, src/CraftingUI.cs) ----
# Min, Max and DefaultValue also receive the spell context, for a model that has a spell parameter.
SPELL_PARAM_TYPE = "Spell"
BOUND_CONTEXT_VARS = ("SpellLevel", "SpellMinCasterLevel")
# The metamagic rod model builds its own variables before any formula runs.
ROD_MODEL_ID = "007"
ROD_VARS = ("Grade", "Charges", "MetamagicCount", "Metamagic", "Metamagic2", "Metamagic3",
            "RodPrice1", "RodPrice2", "RodPrice3")
# The gold formula alone runs once the price tables and the metamagic variables exist.
TABLE_PREFIX = "PriceTable."
HAS_PREFIX = "Has"
METAMAGIC_PARAM = "Metamagic"

TOKEN_RE = re.compile(r"(?P<number>[0-9.]+)|(?P<name>[A-Za-z_][A-Za-z0-9_.]*)|(?P<op>[+\-*/(),])")
PLAIN_NUMBER_RE = re.compile(r"(?:[0-9]+\.?[0-9]*|\.[0-9]+)\Z")
PLAIN_INT_RE = re.compile(r"[+-]?[0-9]+\Z")
EVALUATOR_HINT = ("use only numbers, variable names, the operators + - * /, parentheses, "
                  "and commas between the arguments of a function")
KIND_LABEL = {"bound": "bound", "cost": "cost formula", "gold": "price formula"}


class Problem(Exception):
    """A formula the game cannot evaluate: `problem` states what is wrong, `fix` what to do."""

    def __init__(self, problem, fix):
        super().__init__(problem)
        self.problem = problem
        self.fix = fix


# ====================================================================
# Reading a formula the way FormulaEvaluator does
# ====================================================================

def tokenize(text):
    """Split a formula into (kind, value, position) tokens; reject everything else."""
    tokens = []
    pos = 0
    while pos < len(text):
        if text[pos] == " ":
            pos += 1
            continue
        match = TOKEN_RE.match(text, pos)
        if not match:
            raise Problem(f"character {text[pos]!r} at position {pos} is not supported "
                          f"by the formula evaluator", EVALUATOR_HINT)
        kind = match.lastgroup
        value = match.group(kind)
        if kind == "number" and not PLAIN_NUMBER_RE.match(value):
            raise Problem(f"{value!r} at position {pos} is not a number",
                          "write numbers with digits and at most one dot, for example 3 or 2.5")
        tokens.append((kind, value, pos))
        pos = match.end()
    return tokens


class Formula:
    """A parsed formula. `variables` lists, in order, every name used as a variable."""

    def __init__(self, text, known_variables):
        self.text = text
        self.tokens = tokenize(text)
        self.known_variables = known_variables
        self.index = 0
        self.variables = []
        self.calls = []  # functions whose arguments are being read: (name, rank)
        self.expression()
        if self.index < len(self.tokens):
            kind, value, pos = self.tokens[self.index]
            if value == ")":
                raise Problem(f"closing parenthesis at position {pos} has no matching opening one",
                              "balance the parentheses")
            raise Problem(f"{value!r} at position {pos} is not expected here",
                          "check the operators and the parentheses")

    def peek_operator(self, operators):
        if self.index < len(self.tokens):
            kind, value, pos = self.tokens[self.index]
            return kind == "op" and value in operators
        return False

    def expect_close(self, open_pos):
        if self.index < len(self.tokens):
            kind, value, pos = self.tokens[self.index]
            if value == ")":
                self.index += 1
                return
            if kind != "op":
                raise Problem(f"{value!r} at position {pos} is not expected here",
                              "check the operators and the parentheses")
        raise Problem(f"the parenthesis opened at position {open_pos} is never closed",
                      "add the missing ')'")

    # expression := term (('+' | '-') term)*
    def expression(self):
        self.term()
        while self.peek_operator("+-"):
            self.index += 1
            self.term()

    # term := factor (('*' | '/') factor)*
    def term(self):
        self.factor()
        while self.peek_operator("*/"):
            operator = self.tokens[self.index][1]
            self.index += 1
            if operator == "/" and self.index < len(self.tokens):
                kind, value, pos = self.tokens[self.index]
                if kind == "number" and float(value) == 0:
                    raise Problem(f"division by zero at position {pos}",
                                  "a division by zero gives -1 in game; divide by another value")
            self.factor()

    # factor := ('+' | '-')* (number | variable | function | '(' expression ')')
    def factor(self):
        while self.peek_operator("+-"):
            self.index += 1
        if self.index >= len(self.tokens):
            if self.tokens:
                kind, value, pos = self.tokens[-1]
                tail = f"after {value!r} at position {pos}"
            else:
                tail = "in an empty formula"
            raise Problem(f"a value or a parenthesis is missing {tail}",
                          "complete the formula, for example 'Value * 2'")
        kind, value, pos = self.tokens[self.index]
        if kind == "number":
            self.index += 1
            return
        if kind == "name":
            self.name()
            return
        if value == "(":
            self.index += 1
            if self.calls:
                raise Problem(f"parentheses at position {pos} group a part of the arguments "
                              f"of {self.calls[-1][0]}",
                              "the game reads the content of a function as is: remove these "
                              "parentheses, or compute the grouped part in a separate parameter")
            self.expression()
            self.expect_close(pos)
            return
        raise Problem(f"{value!r} at position {pos} is not expected here",
                      "check the operators and the parentheses")

    def name(self):
        kind, value, pos = self.tokens[self.index]
        upper = value.upper()
        if upper in FUNCTION_ORDER and value not in self.known_variables:
            if value != upper:
                raise Problem(f"function names are case-sensitive in game: {value!r} is not recognised",
                              f"write {upper!r} in uppercase")
            self.index += 1
            self.call(upper, pos)
            return
        self.index += 1
        self.variables.append(value)

    def call(self, name, open_pos):
        if self.index >= len(self.tokens) or self.tokens[self.index][1] != "(":
            raise Problem(f"the function {name} is not followed by parentheses",
                          f"write {name}(value), or {name}(value, value)")
        rank = FUNCTION_ORDER.index(name)
        for outer, outer_rank in self.calls:
            if outer != name and outer_rank <= rank:
                raise Problem(
                    f"in game, functions are applied in the order {', '.join(FUNCTION_ORDER)} "
                    f"and never a second time: a call to {outer} cannot contain a call to {name}",
                    f"compute {name}(...) in a separate parameter, or rewrite the formula "
                    f"so that {name} is not inside {outer}")
        self.index += 1
        self.calls.append((name, rank))
        try:
            while True:
                if self.index < len(self.tokens) and self.tokens[self.index][1] in (")", ","):
                    raise Problem(f"{name} has an empty argument at position {self.tokens[self.index][2]}",
                                  f"give every argument a value, for example {name}(Value, 1)")
                self.expression()
                if self.index < len(self.tokens) and self.tokens[self.index][1] == ",":
                    self.index += 1
                    continue
                break
            self.expect_close(open_pos)
        finally:
            self.calls.pop()


# ====================================================================
# Variables the game provides to each kind of formula
# ====================================================================

def param_type(param):
    """The type the game uses when 'Type' is missing (DynamicParam.Type)."""
    kind = param.get("Type")
    if kind:
        return kind
    return "Enum" if param.get("EnumTypeName") else "Slider"


def bound_formula_text(param, field, value):
    """The formula held by a bound, if any: the game evaluates every string of a bound,
    except the name of an enumeration value and a plain integer."""
    if not isinstance(value, str) or not value.strip():
        return None
    if value.startswith("="):
        return value[1:]
    if field == "DefaultValue" and (param_type(param) == "Enum" or PLAIN_INT_RE.match(value.strip())):
        return None
    return value


def table_value_exists(name, model, param_names):
    """True for the PriceTable values ResolveDynamicEnchantment adds to a gold formula."""
    tables = model.get("PriceTables")
    if not isinstance(tables, dict):
        return False
    rest = name[len(TABLE_PREFIX):]
    parts = rest.split(".")
    if len(parts) == 2:
        return parts[0] in tables and parts[1] in param_names
    if len(parts) == 1:
        return rest in tables and rest in param_names
    return False


def unknown_variable_problem(name, kind, model, param_names, has_spell_param):
    names = sorted(n for n in param_names if n)
    shown = ", ".join(names) if names else "none"
    if kind == "bound":
        if name in BOUND_CONTEXT_VARS and not has_spell_param:
            return Problem(
                f"unknown variable {name!r}: the model has no parameter of type {SPELL_PARAM_TYPE!r}",
                f"the spell context exists only for a model with a spell parameter; otherwise Min, Max "
                f"and DefaultValue may use the parameters of the model ({shown})")
        return Problem(
            f"unknown variable {name!r}",
            f"Min, Max and DefaultValue may use the other parameters of the model ({shown}) and the "
            f"spell context ({', '.join(BOUND_CONTEXT_VARS)}); check the spelling or add the parameter")
    is_rod = str(model.get("EnchantId", "")).strip() == ROD_MODEL_ID
    rod = f" and the variables of model {ROD_MODEL_ID} ({', '.join(ROD_VARS)})" if is_rod else ""
    if name in BOUND_CONTEXT_VARS:
        return Problem(
            f"unknown variable {name!r}: the spell context exists only in Min, Max and DefaultValue",
            f"a {KIND_LABEL[kind]} may use the parameters of the model ({shown}){rod}; "
            f"add a parameter that carries this value")
    if name.startswith(TABLE_PREFIX):
        if kind == "cost":
            return Problem(
                f"unknown variable {name!r}: price tables are computed after the point cost",
                f"PointCostFormula may use only the parameters of the model ({shown}){rod}; "
                f"a {TABLE_PREFIX} value exists only in {GOLD_FIELD}")
        tables = model.get("PriceTables") if isinstance(model.get("PriceTables"), dict) else {}
        return Problem(
            f"unknown variable {name!r}: the game computes no such price",
            f"the game provides {TABLE_PREFIX}<table>.<parameter> for every parameter of a table, "
            f"and {TABLE_PREFIX}<table> only for a table named after a parameter; tables of this "
            f"model: {', '.join(tables) if tables else 'none'}")
    if name == "MetamagicCount" or name.startswith(HAS_PREFIX):
        if kind == "cost":
            return Problem(
                f"unknown variable {name!r}: the metamagic variables are computed after the point cost",
                f"PointCostFormula may use only the parameters of the model ({shown}){rod}; "
                f"MetamagicCount and Has<metamagic parameter> exist only in {GOLD_FIELD}")
        return Problem(
            f"unknown variable {name!r}",
            f"a {KIND_LABEL[kind]} may use the parameters of the model ({shown}){rod}, MetamagicCount "
            f"and {HAS_PREFIX}<parameter> for a parameter whose name starts with {METAMAGIC_PARAM!r}; "
            f"check the spelling or add the parameter")
    return Problem(
        f"unknown variable {name!r}",
        f"a {KIND_LABEL[kind]} may use the parameters of the model ({shown}){rod}; "
        f"check the spelling or add the parameter")


def find_cycle(graph):
    """The first dependency loop of `graph`, as a closed list of names, or None."""
    state = {}
    stack = []

    def visit(node):
        state[node] = 1
        stack.append(node)
        for neighbour in graph.get(node, ()):
            if state.get(neighbour) == 1:
                return stack[stack.index(neighbour):] + [neighbour]
            if neighbour not in state:
                loop = visit(neighbour)
                if loop:
                    return loop
        stack.pop()
        state[node] = 2
        return None

    for node in graph:
        if node not in state:
            loop = visit(node)
            if loop:
                return loop
    return None


# ====================================================================
# Checking a model
# ====================================================================

class Report:
    def __init__(self):
        self.errors = []
        self.checked = 0

    def add(self, location, where, formula, problem, fix):
        self.errors.append((location, where, formula, problem, fix))

    def dump(self):
        for number, (location, where, formula, problem, fix) in enumerate(self.errors, 1):
            print(f"  [ERROR {number}] {location}{', ' + where if where else ''}")
            if formula:
                print(f"      formula: {formula.strip()}")
            print(f"      problem: {problem}")
            print(f"      fix: {fix}")


def check_formula(text, where, kind, allowed, model, param_names, has_spell_param, report, location):
    """Check one formula; return the parsed formula, or None if it was rejected."""
    report.checked += 1
    if kind != "bound" and text.strip().startswith("="):
        report.add(location, where, text,
                   f"a {KIND_LABEL[kind]} must not start with '='",
                   f"only Min, Max and DefaultValue use the '=' prefix; write the formula without it")
        return None
    try:
        formula = Formula(text, allowed)
    except Problem as problem:
        report.add(location, where, text, problem.problem, problem.fix)
        return None
    for name in formula.variables:
        known = name in allowed
        if not known and kind == "gold" and name.startswith(TABLE_PREFIX):
            known = table_value_exists(name, model, param_names)
        if not known:
            problem = unknown_variable_problem(name, kind, model, param_names, has_spell_param)
            report.add(location, where, text, problem.problem, problem.fix)
    return formula


def check_source(source, where, report, location, required):
    """The game hides a model whose Source is missing or unknown: say it before compilation."""
    if source is None and not required:
        return
    missing = source is None or (isinstance(source, str) and not source.strip())
    if missing and required:
        problem = "the model has no 'Source'"
    elif missing:
        problem = "'Source' is empty"
    elif not isinstance(source, str) or source not in ALLOWED_SOURCES:
        problem = f"'Source' is {source!r}, which the game does not recognise"
    else:
        return
    report.add(location, where, "", problem, SOURCE_HINT)


def check_model(location, model, report):
    # 0. The source decides whether the game shows the model at all
    check_source(model.get(SOURCE_FIELD), "", report, location, required=True)

    params = [p for p in (model.get("DynamicParams") or []) if isinstance(p, dict)]
    param_names = {p.get("Name") for p in params}
    is_rod = str(model.get("EnchantId", "")).strip() == ROD_MODEL_ID
    has_spell_param = any(p.get("Type") == SPELL_PARAM_TYPE for p in params)

    common = set(param_names) | (set(ROD_VARS) if is_rod else set())
    bound_allowed = common | (set(BOUND_CONTEXT_VARS) if has_spell_param else set())
    cost_allowed = set(common)
    gold_allowed = (common | {"MetamagicCount"}
                    | {HAS_PREFIX + n for n in param_names if isinstance(n, str) and n.startswith(METAMAGIC_PARAM)})

    # 1. Bounds: unknown variables, then dependency loops
    graph = {}
    for param in params:
        param_name = param.get("Name") or "?"
        for field in BOUND_FIELDS:
            text = bound_formula_text(param, field, param.get(field))
            if text is None:
                continue
            formula = check_formula(text, f"parameter {param_name!r}, {field}", "bound", bound_allowed,
                                    model, param_names, has_spell_param, report, location)
            if formula:
                graph.setdefault(param_name, [])
                for reference in formula.variables:
                    if reference in param_names and reference != param_name:
                        graph[param_name].append(reference)
    loop = find_cycle(graph)
    if loop:
        report.add(location, "parameters " + ", ".join(repr(n) for n in loop[:-1]),
                   " -> ".join(loop),
                   "Min, Max and DefaultValue depend on each other in a loop: the game cannot decide "
                   "in which order to compute them",
                   "give at least one bound of the loop a fixed value")

    # 2. Cost and price formulas of the model
    for field, kind, allowed in ((COST_FIELD, "cost", cost_allowed), (GOLD_FIELD, "gold", gold_allowed)):
        text = model.get(field)
        if isinstance(text, str) and text.strip():
            check_formula(text, field, kind, allowed, model, param_names, has_spell_param, report, location)

    # 3. Enumeration overrides of a parameter: their source, then their cost formula
    for param in params:
        overrides = param.get("EnumOverrides")
        if not isinstance(overrides, dict):
            continue
        for key, override in overrides.items():
            if not isinstance(override, dict):
                continue
            if SOURCE_FIELD in override:
                check_source(override[SOURCE_FIELD], f"parameter {param.get('Name')!r}, EnumOverrides[{key!r}]",
                             report, location, required=False)
            text = override.get(COST_FIELD)
            if isinstance(text, str) and text.strip():
                where = f"parameter {param.get('Name')!r}, EnumOverrides[{key!r}], {COST_FIELD}"
                check_formula(text, where, "cost", cost_allowed, model, param_names, has_spell_param,
                              report, location)


# ====================================================================
# Reading the files
# ====================================================================

def collect_models(node, path, found):
    """Collect every object that is a model, wherever the file nests it."""
    if isinstance(node, dict):
        if "DynamicParams" in node or COST_FIELD in node or GOLD_FIELD in node or "EnumOverrides" in node:
            found.append((path, node))
            return
        for key, value in node.items():
            collect_models(value, path + [str(key)], found)
    elif isinstance(node, list):
        for position, value in enumerate(node):
            collect_models(value, path + [f"[{position}]"], found)


def describe(path, model):
    model_id = model.get("EnchantId")
    if model_id is not None:
        base_name = model.get("BaseName")
        if isinstance(base_name, dict):
            base_name = base_name.get("enGB") or next((v for v in base_name.values() if isinstance(v, str)), "")
        if isinstance(base_name, str) and base_name.strip():
            return f"model {model_id!r} ({base_name.strip()})"
        return f"model {model_id!r}"
    return "object at /" + "/".join(path)


def validate_file(filepath, report):
    print(f"Validating formulas in {filepath}...")
    try:
        with open(filepath, "r", encoding="utf-8-sig") as handle:
            data = json.load(handle)
    except Exception as error:
        report.add(filepath, "", "", f"the file cannot be read as JSON: {error}",
                   "fix the JSON syntax, or remove the file")
        return 0
    models = []
    collect_models(data, [], models)
    for path, model in models:
        check_model(f"{filepath}, {describe(path, model)}", model, report)
    return len(models)


def main():
    # A formula may hold any character: the console must not turn one of them into a crash.
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(errors="backslashreplace")
    report = Report()
    file_count = 0
    model_count = 0
    for filename in FILES_TO_CHECK:
        filepath = os.path.join(CONFIG_DIR, filename)
        if not os.path.exists(filepath):
            print(f"Warning: File {filepath} not found, skipping.")
            continue
        file_count += 1
        model_count += validate_file(filepath, report)

    if report.errors:
        print()
        report.dump()
        print()
        print(f"Formula validation FAILED: {len(report.errors)} error(s), each listed above with its fix.")
        print("The build stops here: in game, a formula that fails only shows as a value of -1.")
        sys.exit(1)
    print(f"Formula validation PASSED: {file_count} file(s), {model_count} model(s), "
          f"{report.checked} formula(s) checked, no error.")
    sys.exit(0)


if __name__ == "__main__":
    main()
