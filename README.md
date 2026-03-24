# AssignGen AI — .NET 7 + GenIA pour service client bancaire

Ce projet est un exemple d’API .NET 7 intégrant :
- un **service de génération de réponses** basé sur un LLM (mockable)
- des **garde‑fous de conformité bancaire**
- un **moteur de règles métier** configurable en YAML
- de la **sanitization** (pas de PII vers l’IA)
- de l’**audit logging** sans données sensibles
---

## 1. Architecture

### Composants principaux

- `Api/AiResponsesController`
Point d’entrée HTTP (`/api/AiResponses/generate`).

- `Application/IMessageSanitizer`
Interface de sanitization des messages clients.

- `Application/IGenAiService`
Interface du service de génération IA.

- `Application/IBusinessRulesEngine`
Interface du moteur de règles métier.

- `Application/IAuditLogger`
Interface de journalisation des appels IA.

- `Infrastructure/RegexMessageSanitizer`
Implémentation regex pour retirer IBAN, cartes, etc.

- `Infrastructure/GenAiService`
Construction du prompt + appel au client LLM (local).

- `Infrastructure/BusinessRulesEngine`
Application des règles métier à partir de `rules.yaml`.

- `Infrastructure/AuditLogger`
Logging structuré sans PII.

- `Infrastructure/LlmClientMock`
Mock de client LLM (remplaçable par Azure OpenAI par exemple.).

- `Rules/rules.yaml`
Règles métier bancaires (mentions légales, etc.).
