# Installer LM Market Pulse

*Langues : [English](README.md) · **Français***

Un seul fichier installe LM Market Pulse. Il ne faut ni .NET, ni droits d'administrateur. Prenez l'installateur de votre système, puis cliquez sur **Download raw file** dans sa page :

| Système | Installateur |
| --- | --- |
| Windows 10 ou 11, 64 bits | [WINDOWS/LMMarketPulseSetup.exe](WINDOWS/LMMarketPulseSetup.exe) |
| Linux avec un bureau graphique, 64 bits (x64) | [LINUX/LMMarketPulseSetup](LINUX/LMMarketPulseSetup) |
| macOS, puce Apple (M1 ou plus récente) | [MACOS/LMMarketPulseSetup-AppleSilicon](MACOS/LMMarketPulseSetup-AppleSilicon) |
| macOS, processeur Intel | [MACOS/LMMarketPulseSetup-Intel](MACOS/LMMarketPulseSetup-Intel) |

Pour vérifier le fichier, comparez son SHA-256 avec celui de [SHA256SUMS](SHA256SUMS).

## 1. Démarrer l'installateur

Les installateurs ne sont pas signés : Windows et macOS vous avertissent.

**Windows.** Double-cliquez sur `LMMarketPulseSetup.exe`. Si un avertissement bleu apparaît, cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.

**Linux.** Dans un terminal, dans le dossier du téléchargement :

```
chmod +x LMMarketPulseSetup
./LMMarketPulseSetup
```

Si la fenêtre ne s'ouvre pas sous Debian ou Ubuntu : `sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev`

**macOS.** Dans un terminal, dans le dossier du téléchargement. Sur un Mac Intel, remplacez `AppleSilicon` par `Intel` :

```
chmod +x LMMarketPulseSetup-AppleSilicon
xattr -d com.apple.quarantine LMMarketPulseSetup-AppleSilicon
./LMMarketPulseSetup-AppleSilicon
```

## 2. Suivre les étapes

1. Choisissez votre langue en haut à droite : onze langues sont proposées.
2. Cliquez sur **Installer**, lisez l'avis et acceptez-le, puis cliquez sur **Suivant**.
3. Cliquez sur **Installer** en bas, puis sur **Fermer**.

LM Market Pulse se trouve alors sur votre bureau, dans le menu des applications de Linux, ou dans le dossier `Applications` de votre dossier personnel sur un Mac. Le programme lui-même est en français et en anglais.

Une connexion internet est nécessaire pour les cours, les actualités et le premier téléchargement du modèle Chronos.

Si une prévision Chronos ne démarre pas sous Windows, installez le [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), puis relancez le programme.

## 3. Mettre à jour, réparer ou supprimer

Fermez LM Market Pulse et relancez l'installateur. **Réparer** le met à jour ou réécrit ses fichiers ; **Désinstaller** le supprime.

Vos données sont hors du dossier du programme, et l'installateur ne les supprime jamais : `%LOCALAPPDATA%\LMMarketPulse` sous Windows, `~/.local/share/LMMarketPulse` sous Linux, `~/Library/Application Support/LMMarketPulse` sous macOS.

## Conditions d'utilisation

LM Market Pulse est © Antonio Scrima, tous droits réservés. Vous pouvez installer et utiliser LM Market Pulse pour un usage personnel ou pour l'évaluer. Un usage professionnel demande l'autorisation écrite préalable de son auteur : voir [LICENSE](../../LICENSE).
