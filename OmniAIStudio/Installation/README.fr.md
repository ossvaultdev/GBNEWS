# Installer OmniAI Studio

*Langues : [English](README.md) · **Français***

Un seul fichier installe OmniAI Studio. Il ne faut ni .NET, ni droits d'administrateur. Prenez l'installateur de votre système, puis cliquez sur **Download raw file** dans sa page :

| Système | Installateur |
| --- | --- |
| Windows 10 ou 11, 64 bits | [WINDOWS/OmniAIStudioSetup.exe](WINDOWS/OmniAIStudioSetup.exe) |
| Linux avec un bureau graphique, 64 bits (x64) | [LINUX/OmniAIStudioSetup](LINUX/OmniAIStudioSetup) |
| macOS, puce Apple (M1 ou plus récente) | [MACOS/OmniAIStudioSetup-AppleSilicon](MACOS/OmniAIStudioSetup-AppleSilicon) |
| macOS, processeur Intel | [MACOS/OmniAIStudioSetup-Intel](MACOS/OmniAIStudioSetup-Intel) |

Pour vérifier le fichier, comparez son SHA-256 avec celui de [SHA256SUMS](SHA256SUMS).

## 1. Démarrer l'installateur

Les installateurs ne sont pas signés : Windows et macOS vous avertissent.

**Windows.** Double-cliquez sur `OmniAIStudioSetup.exe`. Si un avertissement bleu apparaît, cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.

**Linux.** Dans un terminal, dans le dossier du téléchargement :

```
chmod +x OmniAIStudioSetup
./OmniAIStudioSetup
```

Si la fenêtre ne s'ouvre pas sous Debian ou Ubuntu : `sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev`

**macOS.** Dans un terminal, dans le dossier du téléchargement. Sur un Mac Intel, remplacez `AppleSilicon` par `Intel` :

```
chmod +x OmniAIStudioSetup-AppleSilicon
xattr -d com.apple.quarantine OmniAIStudioSetup-AppleSilicon
./OmniAIStudioSetup-AppleSilicon
```

## 2. Suivre les étapes

1. Choisissez votre langue en haut à droite : onze langues sont proposées.
2. Cliquez sur **Installer**, lisez l'avis et acceptez-le, puis cliquez sur **Suivant**.
3. Cliquez sur **Installer** en bas, puis sur **Fermer**.

OmniAI Studio se trouve alors sur votre bureau, dans le menu des applications de Linux, ou dans le dossier `Applications` de votre dossier personnel sur un Mac. Le programme lui-même est en français et en anglais.

Le chat demande aussi [Ollama](https://ollama.com/download), et les images demandent ComfyUI : ce sont des programmes séparés. La transcription demande un processeur avec AVX2.

Si un modèle ou une transcription ne démarre pas sous Windows, installez le [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), puis relancez le programme.

## 3. Mettre à jour, réparer ou supprimer

Fermez OmniAI Studio et relancez l'installateur. **Réparer** le met à jour ou réécrit ses fichiers ; **Désinstaller** le supprime.

Vos projets sont hors du dossier du programme, et l'installateur ne les supprime jamais : `%LOCALAPPDATA%\OmniAI Studio` sous Windows, `~/.local/share/OmniAI Studio` sous Linux, `~/Library/Application Support/OmniAI Studio` sous macOS.

## Conditions d'utilisation

OmniAI Studio est © Antonio Scrima, tous droits réservés. Vous pouvez installer et utiliser OmniAI Studio pour un usage personnel ou pour l'évaluer. Un usage professionnel demande l'autorisation écrite préalable de son auteur : voir [LICENSE](../../LICENSE).
