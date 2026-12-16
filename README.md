# GBNEWS

## LM

Application de bureau multiplateforme en C# avec Avalonia (.NET 10) pour
l'inférence de modèles ONNX.

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project LM\LM.csproj
```

Les modèles d'inférence ONNX et leurs fichiers d'étiquettes `.label` doivent
être placés dans [LM/Models](./LM/Models). Le format attendu est décrit dans
[LM/Models/README.md](./LM/Models/README.md). Aucun modèle entraîné n'est inclus.