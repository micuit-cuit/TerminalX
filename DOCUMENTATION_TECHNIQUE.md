---
title: "TerminalX - Documentation"
author: "Émulateur de Terminal"
date: "20 janvier 2026"
geometry: margin=2cm
---

# TerminalX - Émulateur de Terminal

**Version :** 1.0 | **Framework :** Avalonia UI 11.3.9 | **Plateforme :** .NET 10.0

## Introduction

TerminalX est un émulateur de terminal moderne développé en C# avec Avalonia UI. Il offre une interface graphique pour interagir avec un shell système (bash) avec support complet des séquences ANSI.

**Fonctionnalités principales :**
- Émulation PTY native
- Support ANSI complet (256 couleurs, RGB, styles de texte)
- Redimensionnement dynamique
- Mode débogage intégré

## Installation et Lancement

**Prérequis :**
- Linux avec .NET SDK 10.0+
- Utilitaire `script` (package util-linux)

**Lancement :**
```bash
# Mode normal
dotnet run
./bin/Debug/net10.0/TerminalX

# Mode debug (avec log terminal_debug.txt)
./bin/Debug/net10.0/TerminalX --debug
```

## Fonctionnalités

### Touches Spéciales

| Touche | Fonction |
|--------|----------|
| Entrée | Nouvelle ligne |
| Retour arrière | Suppression |
| Flèches | Navigation/Historique |
| Home/End | Début/Fin de ligne |
| Ctrl+C | Interruption |
| Ctrl+D | Déconnexion |
| Ctrl+L | Effacer l'écran |

### Affichage
- Couleurs ANSI (16 couleurs de base + 8 brillantes)
- Palette 256 couleurs
- RGB True Color (24 bits)
- Styles : gras, italique, souligné

## Commandes Shell Essentielles

### Navigation
```bash
cd /chemin           # Changer de répertoire
cd ~                 # Aller au répertoire personnel
cd ..                # Remonter d'un niveau
pwd                  # Afficher le répertoire actuel
ls                   # Lister les fichiers
ls -la               # Liste détaillée avec fichiers cachés
ls -lh               # Avec tailles lisibles
```

### Fichiers
```bash
cp fichier dest      # Copier
cp -r dossier/ dest/ # Copier un répertoire
mv source dest       # Déplacer/Renommer
rm fichier           # Supprimer fichier
rm -r dossier/       # Supprimer répertoire
mkdir dossier        # Créer répertoire
mkdir -p a/b/c       # Créer hiérarchie
```

### Visualisation
```bash
cat fichier.txt      # Afficher contenu
less fichier.txt     # Pagination (q pour quitter)
head -n 20 fichier   # 20 premières lignes
tail -n 20 fichier   # 20 dernières lignes
tail -f /var/log/... # Suivre en temps réel
```

### Recherche
```bash
grep "texte" fichier     # Rechercher dans fichier
grep -r "texte" /chemin  # Recherche récursive
find /chemin -name "*.txt"  # Trouver fichiers
```

### Système
```bash
whoami               # Nom utilisateur
hostname             # Nom de la machine
uname -a             # Infos système
df -h                # Espace disque
du -sh /chemin       # Taille d'un dossier
ps aux               # Lister processus
top                  # Moniteur processus
```

### Éditeurs
```bash
nano fichier.txt     # Éditeur simple
# Ctrl+O: Sauvegarder, Ctrl+X: Quitter

vim fichier.txt      # Éditeur avancé
# i: insertion, Esc: commande, :wq: sauver et quitter
```

### Permissions
```bash
chmod +x script.sh   # Rendre exécutable
chmod 755 fichier    # rwxr-xr-x
sudo chown user:group fichier  # Changer propriétaire
```

### Réseau
```bash
ping google.com      # Test connectivité
wget https://...     # Télécharger fichier
curl https://...     # Afficher contenu URL
```

### Utilitaires
```bash
clear                # Effacer écran
history              # Historique commandes
man commande         # Manuel
which bash           # Localiser commande
date                 # Date et heure
```

### Redirection
```bash
cmd > fichier        # Rediriger sortie
cmd >> fichier       # Ajouter à fichier
cmd1 | cmd2          # Pipe
ls -l | grep ".txt"  # Filtrer résultat
```

## Tests de TerminalX

### Test Couleurs
```bash
# Couleurs de base
for i in {30..37}; do echo -e "\e[${i}mCouleur $i\e[0m"; done

# Palette 256
for i in {0..255}; do 
    echo -ne "\e[38;5;${i}m${i}\t"
    [ $((($i + 1) % 16)) -eq 0 ] && echo
done
echo -e "\e[0m"

# RGB
for i in {0..255..5}; do echo -ne "\e[38;2;${i};0;0m█"; done
echo -e "\e[0m"
```

### Test Styles
```bash
echo -e "\e[1mGras\e[0m"
echo -e "\e[3mItalique\e[0m"
echo -e "\e[4mSouligné\e[0m"
echo -e "\e[1;3;4mTous\e[0m"
```

### Test Défilement
```bash
seq 1 1000           # Générer nombres
cat /var/log/syslog  # Fichier long
ls -lR /usr          # Liste récursive
```

## Séquences ANSI Supportées

### Graphiques (SGR - m)
| Code | Description |
|------|-------------|
| 0 | Réinitialisation |
| 1 | Gras |
| 3 | Italique |
| 4 | Souligné |
| 30-37 | Couleur texte (noir à blanc) |
| 40-47 | Couleur fond |
| 90-97 | Couleur brillante |
| 38;5;n | Couleur 256 |
| 38;2;r;g;b | RGB |

### Curseur
| Code | Description |
|------|-------------|
| A/B/C/D | Haut/Bas/Droite/Gauche |
| H | Position absolue (ligne;col) |

### Effacement
| Code | Description |
|------|-------------|
| J | Effacer écran |
| K | Effacer ligne |

---

**Documentation TerminalX v1.0** - Émulateur de terminal Avalonia/.NET 10.0
