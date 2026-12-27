# MCPSoftMaker : guide d'installation

[English](../Installation.md) | **Français** | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> L'interface et les documents anglais font référence : les traductions ont été écrites par Claude et n'ont pas été vérifiées par des personnes de langue maternelle.

MCPSoftMaker est un programme avec une fenêtre et un serveur MCP pour Claude. Une fois installé, Claude Code peut créer et modifier vos designs avec ses outils. Un seul programme installe tout : ni .NET ni droits d'administrateur ne sont nécessaires.

**Version de démonstration.** Ces installateurs contiennent la version de démonstration de MCPSoftMaker : toutes les fonctions, pendant 10 minutes. Il faut ensuite attendre 10 minutes avant de la relancer. Les 10 minutes continuent quand la fenêtre est fermée, et le serveur MCP les partage. Vos projets sont enregistrés, et les programmes que vous créez n'ont aucune limite de temps.

## 1. Télécharger l'installateur

| Système | Installateur |
| --- | --- |
| Windows 10 ou 11, 64 bits | [WINDOWS/MCPSoftMakerDemoSetup.exe](../../Installation/WINDOWS/MCPSoftMakerDemoSetup.exe) |
| Linux avec un bureau graphique, 64 bits (x64) | [LINUX/MCPSoftMakerDemoSetup](../../Installation/LINUX/MCPSoftMakerDemoSetup) |
| macOS, puce Apple (M1 ou plus récente) | [MACOS/MCPSoftMakerDemoSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerDemoSetup-AppleSilicon) |
| macOS, processeur Intel | [MACOS/MCPSoftMakerDemoSetup-Intel](../../Installation/MACOS/MCPSoftMakerDemoSetup-Intel) |

Sur la page du fichier, cliquez sur **Download raw file**.

Pour contrôler le fichier, comparez son SHA-256 avec celui de [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Démarrer l'installateur

### Windows

Double-cliquez sur `MCPSoftMakerDemoSetup.exe`. L'installateur n'est pas signé : si Windows affiche un avertissement bleu, cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.

### Linux

Dans un terminal, dans le dossier du téléchargement :

```
chmod +x MCPSoftMakerDemoSetup
./MCPSoftMakerDemoSetup
```

Si la fenêtre ne s'ouvre pas sous Debian ou Ubuntu, installez ses bibliothèques :

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

Dans un terminal, dans le dossier du téléchargement. La deuxième commande est nécessaire car Apple n'a pas contrôlé l'installateur. Sur un Mac Intel, remplacez `AppleSilicon` par `Intel`.

```
chmod +x MCPSoftMakerDemoSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerDemoSetup-AppleSilicon
./MCPSoftMakerDemoSetup-AppleSilicon
```

## 3. Suivre les étapes

1. Choisissez votre langue en haut à droite.
2. Cliquez sur **Installer**.
3. Lisez les mentions légales, acceptez-les, puis cliquez sur **Suivant**.
4. Laissez **Claude Code** coché pour ajouter le serveur MCP. Vous pouvez aussi ajouter **Claude Desktop**, **Visual Studio Code** et **Visual Studio**.
5. Décochez les programmes que vous n'avez pas : sans Claude Code, par exemple, l'installateur signale une erreur à la fin, mais MCPSoftMaker est installé.
6. Cliquez sur **Installer** en bas, puis sur **Fermer**.

## 4. L'utiliser depuis Claude

1. Redémarrez Claude Code, ou l'autre programme choisi.
2. Dans un terminal, `claude mcp list` doit afficher `softmaker`.
3. Demandez à Claude : « ouvre MCPSoftMaker ».

Pour ajouter plus tard le serveur MCP à Claude Code, sans l'installateur :

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Mettre à jour, réparer ou désinstaller

Pour mettre à jour, fermez MCPSoftMaker et les sessions de Claude Code qui l'utilisent, téléchargez le nouvel installateur et cliquez sur **Réparer**. Le même bouton répare une installation abîmée.

Pour retirer MCPSoftMaker, démarrez l'installateur et cliquez sur **Désinstaller**. Il retire aussi le serveur MCP de Claude et des éditeurs.

Vos projets et leur liste sont conservés dans tous les cas.

L'installateur Windows a été ouvert et son contenu contrôlé. Les installateurs Linux et macOS n'ont pas encore été essayés sur un vrai ordinateur.
