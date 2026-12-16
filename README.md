# GBNEWS

## LM

Application de bureau multiplateforme en C# avec Avalonia (.NET 10), adaptée de
l'interface CIFAR-10 du dossier [`lm`](https://github.com/ossvaultdev/DPRM/tree/main/lm).

Pour la lancer depuis la racine du dépôt :

```powershell
dotnet run --project LM\LM.csproj
```

Les modèles d'inférence ONNX et leurs fichiers d'étiquettes `.label` doivent
être placés dans [LM/Models](./LM/Models). Le format attendu est décrit dans
[LM/Models/README.md](./LM/Models/README.md). Aucun modèle entraîné n'est inclus.