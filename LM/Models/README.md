# Modèles ONNX

Déposez ici chaque modèle ONNX et son fichier d'étiquettes portant le même nom :

```text
model.onnx
model.label
```

Le modèle doit accepter une image RGB `float32` de taille `32 × 32`, normalisée
dans `[0, 1]`, en format NHWC (`[1, 32, 32, 3]`) ou NCHW (`[1, 3, 32, 32]`).
Il doit retourner autant de probabilités `float32` qu'il y a d'étiquettes non
vides dans le fichier `.label`, dans le même ordre.

Aucun poids ONNX n'est inclus dans le dépôt.
