"""Client de l'API vision locale utilisée par le nid Test de Kotor2."""

import base64
import http.client
import json
import re


class Blocked(RuntimeError):
    """Un prérequis, une action ou une preuve manque pour conclure."""


class Basalt:
    def __init__(self, port=8080, timeout=300):
        self.port = port
        self.timeout = timeout
        self.model = None

    def request(self, route, payload=None):
        connection = http.client.HTTPConnection(
            "127.0.0.1", self.port, timeout=5 if payload is None else self.timeout
        )
        try:
            data = None if payload is None else json.dumps(payload).encode("utf-8")
            connection.request(
                "GET" if data is None else "POST", route, data,
                {"Content-Type": "application/json"},
            )
            response = connection.getresponse()
            body = response.read(2_000_001)
            if response.status != 200:
                details = body[:360].decode("utf-8", errors="replace")
                raise Blocked(f"Basalt {route} HTTP {response.status} : {details}")
            if len(body) > 2_000_000:
                raise Blocked("Réponse Basalt trop longue.")
            result = json.loads(body)
            if not isinstance(result, dict):
                raise Blocked("Réponse Basalt inattendue.")
            return result
        except (OSError, http.client.HTTPException, ValueError) as error:
            raise Blocked(f"Basalt {route} sur 127.0.0.1:{self.port} : {error}") from error
        finally:
            connection.close()

    def connect(self, expected_model=None):
        health = self.request("/health")
        if health.get("loaded") is not True or health.get("images") is not True:
            raise Blocked("Le modèle doit être chargé avec la vision active (/health).")
        models = self.request("/v1/models").get("data")
        if not isinstance(models, list):
            raise Blocked("Liste de modèles Basalt illisible.")
        candidates = [
            item["id"] for item in models
            if isinstance(item, dict) and isinstance(item.get("id"), str)
            and "mistral5nano" in re.sub(r"[^a-z0-9]", "", item["id"].lower())
        ]
        if expected_model is not None:
            candidates = [model for model in candidates if model == expected_model]
        elif health.get("model") in candidates:
            candidates = [health["model"]]
        if len(candidates) != 1:
            raise Blocked("Sélectionne un ID Mistral 5 Nano unique parmi les modèles chargés : "
                          + repr(candidates))
        self.model = candidates[0]
        return self.model

    def vision(self, system, prompt, png):
        if self.model is None:
            raise Blocked("Connexion Basalt à valider avant la requête vision.")
        encoded = base64.b64encode(png).decode("ascii")
        payload = {
            "model": self.model,
            "temperature": 0.1,
            "reasoning_effort": "low",
            "max_tokens": 420,
            "stream": False,
            "messages": [
                {"role": "system", "content": system},
                {"role": "user", "content": [
                    {"type": "text", "text": prompt},
                    {"type": "image_url", "image_url": {"url": "data:image/png;base64," + encoded}},
                ]},
            ],
        }
        data = self.request("/v1/chat/completions", payload)
        try:
            choice = data["choices"][0]
            text = choice["message"]["content"]
            if choice.get("finish_reason") == "length" or not isinstance(text, str) or not text.strip():
                raise ValueError("contenu vide ou tronqué")
            return text
        except (KeyError, IndexError, TypeError, ValueError) as error:
            raise Blocked("Basalt n'a pas renvoyé un message texte complet.") from error
