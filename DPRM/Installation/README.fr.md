# Installer DPRM

*Langues : [English](README.md) · **Français***

Un seul fichier installe DPRM. Il ne faut ni .NET, ni droits d'administrateur. Prenez l'installateur de votre système, puis cliquez sur **Download raw file** dans sa page :

| Système | Installateur |
| --- | --- |
| Windows 10 ou 11, 64 bits | [WINDOWS/DPRMSetup.exe](WINDOWS/DPRMSetup.exe) |
| Linux avec un bureau graphique, 64 bits (x64) | [LINUX/DPRMSetup](LINUX/DPRMSetup) |
| macOS, puce Apple (M1 ou plus récente) | [MACOS/DPRMSetup-AppleSilicon](MACOS/DPRMSetup-AppleSilicon) |
| macOS, processeur Intel | [MACOS/DPRMSetup-Intel](MACOS/DPRMSetup-Intel) |

Pour vérifier le fichier, comparez son SHA-256 avec celui de [SHA256SUMS](SHA256SUMS).

## 1. Démarrer l'installateur

Les installateurs ne sont pas signés : Windows et macOS vous avertissent.

**Windows.** Double-cliquez sur `DPRMSetup.exe`. Si un avertissement bleu apparaît, cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.

**Linux.** Dans un terminal, dans le dossier du téléchargement :

```
chmod +x DPRMSetup
./DPRMSetup
```

Si la fenêtre ne s'ouvre pas sous Debian ou Ubuntu : `sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev`

**macOS.** Dans un terminal, dans le dossier du téléchargement. Sur un Mac Intel, remplacez `AppleSilicon` par `Intel` :

```
chmod +x DPRMSetup-AppleSilicon
xattr -d com.apple.quarantine DPRMSetup-AppleSilicon
./DPRMSetup-AppleSilicon
```

## 2. Suivre les étapes

1. Choisissez votre langue en haut à droite : onze langues sont proposées.
2. Cliquez sur **Installer**, lisez l'avis et acceptez-le, puis cliquez sur **Suivant**.
3. Cliquez sur **Installer** en bas, puis sur **Fermer**.

DPRM se trouve alors sur votre bureau, dans le menu des applications de Linux, ou dans le dossier `Applications` de votre dossier personnel sur un Mac. Le programme lui-même est en français et en anglais.

DPRM est un site web qui tourne sur votre ordinateur. Son raccourci le démarre et ouvre votre navigateur à l'adresse `http://localhost:5167`. Sous Windows, fermez le message *Le programme fonctionne* pour l'arrêter ; sous Linux et macOS, fermez son terminal.

## 3. Mettre à jour, réparer ou supprimer

Fermez DPRM et relancez l'installateur. **Réparer** le met à jour ou réécrit ses fichiers ; **Désinstaller** le supprime.

Vos comptes et vos espaces de travail sont dans `App_Data/gbnews.db`, dans le dossier du programme, et vos modèles d'IA dans `App_Data/ai`. L'installateur ne les supprime jamais : pour effacer vos données, supprimez vous-même le dossier `App_Data` après la désinstallation.

## Conditions d'utilisation

DPRM est © Antonio Scrima, tous droits réservés. Vous pouvez installer et utiliser DPRM pour un usage personnel ou pour l'évaluer. Un usage professionnel demande l'autorisation écrite préalable de son auteur : voir [LICENSE](../../LICENSE).
