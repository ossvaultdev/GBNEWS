# Modèles CIFAR-10

Déposez ici chaque modèle ONNX et son fichier d'étiquettes portant le même nom :

```text
cifar10_model.onnx
cifar10_model.label
```

Le modèle doit accepter une image RGB `float32` de taille `32 × 32`, normalisée
dans `[0, 1]`, en format NHWC (`[1, 32, 32, 3]`) ou NCHW (`[1, 3, 32, 32]`).
Il doit retourner les 10 probabilités CIFAR-10, dans le même ordre que les
étiquettes. Les fichiers `.label` existants reprennent l'ordre des classes de
l'application Python.

Aucun poids ONNX n'est inclus dans le dépôt. Les scripts Python d'entraînement
de DPRM ne font pas partie de cette application C#.
