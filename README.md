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

## Installation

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
find /chemin -type d -name "dossier"

# Rechercher des fichiers modifiés récemment (dernières 24h)
find /chemin -mtime -1

# Rechercher par taille
find /chemin -size +10M  # Fichiers > 10 Mo
```

## Informations Système

### whoami - Nom de l'Utilisateur Actuel

```bash
whoami
```

### hostname - Nom de la Machine

```bash
hostname
```

### uname - Informations Système

```bash
# Informations basiques
uname

# Toutes les informations
uname -a

# Nom du noyau
uname -s

# Version du noyau
uname -r
```

### df - Espace Disque

```bash
# Afficher l'espace disque
df

# Format lisible
df -h
```

### du - Utilisation du Disque

```bash
# Taille d'un répertoire
du -sh /chemin/dossier

# Taille de tous les sous-dossiers
du -h /chemin/dossier
```

### top / htop - Moniteur de Processus

```bash
# Afficher les processus en temps réel
top

# Version améliorée (si installé)
htop
```

### ps - Lister les Processus

```bash
# Processus de l'utilisateur courant
ps

# Tous les processus
ps aux

# Processus avec arborescence
ps auxf
```

## Gestion de Fichiers Texte

### echo - Afficher du Texte

```bash
# Afficher un message
echo "Hello World"

# Créer un fichier avec du contenu
echo "Contenu" > fichier.txt

# Ajouter du contenu à un fichier
echo "Ligne supplémentaire" >> fichier.txt
```

### nano - Éditeur de Texte Simple

```bash
# Ouvrir/créer un fichier
nano fichier.txt

# Raccourcis nano:
# - Ctrl+O: Sauvegarder
# - Ctrl+X: Quitter
# - Ctrl+K: Couper une ligne
# - Ctrl+U: Coller
```

### vim - Éditeur de Texte Avancé

```bash
# Ouvrir un fichier
vim fichier.txt

# Commandes de base vim:
# - i: Mode insertion
# - Esc: Mode commande
# - :w: Sauvegarder
# - :q: Quitter
# - :wq: Sauvegarder et quitter
# - :q!: Quitter sans sauvegarder
```

## Gestion des Permissions

### chmod - Modifier les Permissions

```bash
# Rendre un fichier exécutable
chmod +x script.sh

# Permissions en notation numérique (rwxr-xr-x)
chmod 755 fichier

# Permissions complètes pour tous
chmod 777 fichier  # (Déconseillé pour la sécurité)

# Retirer les permissions d'écriture
chmod -w fichier
```

### chown - Changer le Propriétaire

```bash
# Changer le propriétaire d'un fichier
sudo chown utilisateur fichier.txt

# Changer propriétaire et groupe
sudo chown utilisateur:groupe fichier.txt

# Récursif pour un dossier
sudo chown -R utilisateur:groupe dossier/
```

## Commandes Réseau

### ping - Tester la Connectivité

```bash
# Tester la connexion à un serveur
ping google.com

# Limiter le nombre de paquets
ping -c 4 google.com
```

### wget - Télécharger des Fichiers

```bash
# Télécharger un fichier
wget https://example.com/fichier.zip

# Télécharger avec un nom personnalisé
wget -O nom_personnalise.zip https://example.com/fichier.zip
```

### curl - Transférer des Données

```bash
# Afficher le contenu d'une URL
curl https://example.com

# Télécharger un fichier
curl -O https://example.com/fichier.zip

# Sauvegarder avec un nom personnalisé
curl -o nom.zip https://example.com/fichier.zip
```

## Utilitaires Divers

### clear - Effacer l'Écran

```bash
clear
```

### history - Historique des Commandes

```bash
# Afficher l'historique
history

# Exécuter une commande de l'historique
!123  # Exécuter la commande numéro 123

# Exécuter la dernière commande
!!

# Rechercher dans l'historique
# Ctrl+R puis taper le début de la commande
```

### man - Manuel des Commandes

```bash
# Afficher le manuel d'une commande
man ls
man grep
man bash
```

### which - Localiser une Commande

```bash
# Trouver le chemin d'une commande
which bash
which python
```

### date - Date et Heure

```bash
# Afficher la date et l'heure
date

# Format personnalisé
date +"%Y-%m-%d %H:%M:%S"
```

## Redirection et Pipes

### Redirection de Sortie

```bash
# Rediriger vers un fichier (écrase)
commande > fichier.txt

# Rediriger en ajoutant au fichier
commande >> fichier.txt

# Rediriger les erreurs
commande 2> erreurs.txt

# Rediriger sortie et erreurs
commande > sortie.txt 2>&1
```

### Pipes (Enchaînement de Commandes)

```bash
# Passer la sortie d'une commande à une autre
ls -l | grep ".txt"

# Compter les lignes d'un fichier
cat fichier.txt | wc -l

# Trier et afficher les lignes uniques
cat fichier.txt | sort | uniq
```

\newpage

# Commandes de Démonstration

Voici des commandes permettant de tester les différentes fonctionnalités de TerminalX.

## Démonstration des Couleurs

### Test des Couleurs de Base

```bash
# Afficher toutes les couleurs ANSI de base
for i in {30..37}; do echo -e "\e[${i}mCouleur $i\e[0m"; done

# Couleurs d'arrière-plan
for i in {40..47}; do echo -e "\e[${i}m Fond $i \e[0m"; done

# Couleurs brillantes
for i in {90..97}; do echo -e "\e[${i}mCouleur brillante $i\e[0m"; done
```

### Test Palette 256 Couleurs

```bash
# Affichage de toutes les couleurs 256
for i in {0..255}; do 
    echo -ne "\e[38;5;${i}m${i}\t"
    if [ $((($i + 1) % 16)) -eq 0 ]; then echo; fi
done
echo -e "\e[0m"
```

### Test RGB True Color

```bash
# Dégradé de rouge
for i in {0..255..5}; do
    echo -ne "\e[38;2;${i};0;0m█"
done
echo -e "\e[0m"

# Arc-en-ciel RGB
echo -e "\e[38;2;255;0;0mR\e[38;2;255;127;0mO\e[38;2;255;255;0mU\e[38;2;0;255;0mG\e[38;2;0;0;255mE\e[0m"
```

## Démonstration des Styles

### Texte Formaté

```bash
# Gras
echo -e "\e[1mTexte en gras\e[0m"

# Italique
echo -e "\e[3mTexte en italique\e[0m"

# Souligné
echo -e "\e[4mTexte souligné\e[0m"

# Combinaisons
echo -e "\e[1;3;4mGras + Italique + Souligné\e[0m"
```

## Démonstration du Curseur

### Déplacement du Curseur

```bash
# Dessiner une croix
echo -e "\e[2J\e[10;40H─\e[11;40H│\e[12;39H┼─\e[13;40H│"

# Animation simple
for i in {1..20}; do
    echo -ne "\e[${i};${i}H●"
    sleep 0.1
done
echo -e "\e[0m"
```

### Effacement Progressif

```bash
# Écrire puis effacer
echo "Texte qui va disparaître"
sleep 1
echo -e "\e[2K\rTexte remplacé"
```

## Démonstration des Programmes Interactifs

### Éditeur de Texte

```bash
# Lancer nano (éditeur en mode texte)
nano demo.txt
```

**Fonctionnalités testées** :
- Navigation avec les flèches
- Saisie de texte
- Ctrl+O pour sauvegarder
- Ctrl+X pour quitter

### Gestionnaire de Fichiers

```bash
# Lancer Midnight Commander (si installé)
mc

# Ou utiliser ranger
ranger
```

### Moniteur Système

```bash
# htop : Moniteur de processus
htop

# Utiliser les flèches et les touches de fonction
```

## Démonstration du Défilement

### Génération de Contenu

```bash
# Afficher un long fichier
cat /var/log/syslog

# Ou générer du contenu
seq 1 1000

# Liste récursive
ls -lR /usr
```

### Test avec less/more

```bash
# Pagination manuelle
man bash

# Navigation :
# - Espace : Page suivante
# - b : Page précédente
# - q : Quitter
```

## Script de Test Complet

Créez un fichier `test_terminal.sh` avec le contenu suivant :

```bash
#!/bin/bash

echo "=== TEST TERMINALX ==="
echo ""

echo "1. Test des couleurs de base"
for i in {30..37}; do 
    echo -e "\e[${i}m■ Couleur $i\e[0m"
done

echo ""
echo "2. Test des styles"
echo -e "\e[1mGras\e[0m | \e[3mItalique\e[0m | \e[4mSouligné\e[0m | \e[1;3;4mTous\e[0m"

echo ""
echo "3. Test du curseur"
echo -e "\e[5;10HPositionné\e[0m"

echo ""
echo "4. Test d'effacement"
echo -e "Cette ligne sera partiellement effacée\e[30DEffacé\e[K"

echo ""
echo "5. Test de défilement"
for i in {1..30}; do
    echo "Ligne $i de défilement"
done

echo ""
echo -e "\e[32m✓ Tests terminés\e[0m"
```

Exécutez-le avec :

```bash
chmod +x test_terminal.sh
./test_terminal.sh
```

## Programmes Recommandés pour Tester

### Outils en Ligne de Commande

```bash
# Affichage système
neofetch      # Informations système colorées
lolcat        # Texte arc-en-ciel
cmatrix       # Animation Matrix
```

### Jeux et Divertissements

```bash
# Jeux ASCII
bastet        # Tetris en console
ninvaders     # Space Invaders
sl            # Train animé

# Visualisations
cbonsai       # Arbre bonsaï animé
asciiquarium  # Aquarium ASCII
```

\newpage

# Séquences ANSI Supportées

## Séquences CSI (Control Sequence Introducer)

Format : `ESC [ paramètres commande`

### Gestion des Graphiques (SGR - m)

| Code | Description |
|------|-------------|
| 0 | Réinitialisation (styles et couleurs par défaut) |
| 1 | Gras activé |
| 3 | Italique activé |
| 4 | Souligné activé |
| 30-37 | Couleur de texte (noir à blanc) |
| 40-47 | Couleur de fond (noir à blanc) |
| 90-97 | Couleur de texte brillante |
| 100-107 | Couleur de fond brillante |
| 38;5;n | Couleur de texte 256 (n=0-255) |
| 48;5;n | Couleur de fond 256 (n=0-255) |
| 38;2;r;g;b | Couleur de texte RGB |
| 48;2;r;g;b | Couleur de fond RGB |

### Déplacement du Curseur

| Code | Description |
|------|-------------|
| A | Curseur vers le haut (n lignes) |
| B | Curseur vers le bas (n lignes) |
| C | Curseur vers la droite (n colonnes) |
| D | Curseur vers la gauche (n colonnes) |
| H, f | Position absolue du curseur (ligne;colonne) |

### Effacement

| Code | Description |
|------|-------------|
| J ou 0J | Effacer du curseur à la fin de l'écran |
| 2J | Effacer tout l'écran |
| K ou 0K | Effacer du curseur à la fin de la ligne |
| 2K | Effacer toute la ligne |

### Requêtes de Capacité

| Code | Description | Réponse |
|------|-------------|---------|
| c | Device Attributes 1 (DA1) | `ESC[?1;0c` |
| >c | Device Attributes 2 (DA2) | `ESC[>0;0;0c` |
| 6n | Cursor Position Report (CPR) | `ESC[ligne;colonneR` |

## Caractères de Contrôle

| Caractère | Hex | Description |
|-----------|-----|-------------|
| LF (Line Feed) | `\n` | Nouvelle ligne |
| CR (Carriage Return) | `\r` | Retour chariot |
| BS (Backspace) | `\b` | Retour arrière |
| HT (Horizontal Tab) | `\t` | Tabulation (8 espaces) |

\newpage

# Résolution des Problèmes

## Problèmes Courants

### Le Terminal ne Démarre Pas

**Symptômes** : L'application se ferme immédiatement ou affiche une erreur.

**Solutions** :

1. Vérifier que .NET 10.0 est installé :
   ```bash
   dotnet --version
   ```

2. Sur Linux, vérifier que `script` est disponible :
   ```bash
   which script
   ```

3. Vérifier les permissions :
   ```bash
   chmod +x ./bin/Debug/net10.0/TerminalX
   ```

### Les Couleurs ne s'Affichent Pas

**Symptômes** : Texte en noir et blanc uniquement.

**Solutions** :

1. Vérifier que la variable TERM est correctement définie :
   ```bash
   echo $TERM
   # Devrait afficher : xterm-256color
   ```

2. Tester avec une commande simple :
   ```bash
   echo -e "\e[31mRouge\e[0m"
   ```

### Le Texte est Décalé ou Mal Aligné

**Symptômes** : Les colonnes ne s'alignent pas correctement.

**Solutions** :

1. Utiliser une police à chasse fixe (monospace)
2. Redémarrer l'application
3. Vérifier le fichier de log en mode debug pour voir les dimensions

### L'Application est Lente

**Symptômes** : Rafraîchissement lent de l'affichage.

**Solutions** :

1. Désactiver le mode debug si activé
2. Limiter la taille de la fenêtre (colonnes × lignes)
3. Fermer les autres applications consommatrices de ressources

### Les Touches Spéciales ne Fonctionnent Pas

**Symptômes** : Flèches, Home, End ne fonctionnent pas dans bash.

**Solutions** :

1. Vérifier le fichier `~/.inputrc`
2. Tester avec une autre application (nano, vim)
3. Consulter le log en mode debug

## Mode Débogage Avancé

Pour diagnostiquer des problèmes complexes :

1. **Activer le mode debug** :
   ```bash
   ./TerminalX --debug
   ```

2. **Examiner le fichier de log** :
   ```bash
   tail -f terminal_debug.txt
   ```

3. **Informations disponibles** :
   - Données brutes du PTY
   - Séquences ANSI détectées
   - Commandes CSI avec paramètres
   - Erreurs de buffer
   - Requêtes de capacité

4. **Rechercher des motifs** :
   ```bash
   grep "CSI Command" terminal_debug.txt
   grep "ERROR" terminal_debug.txt
   ```

## Limitations Connues

### Limitations Actuelles

1. **Séquences OSC** : Les séquences Operating System Command sont ignorées
   - Impact : Pas de changement de titre de terminal dynamique
   - Impact : Pas de notifications système

2. **Mode alternatif de buffer** : Non implémenté
   - Impact : Certains programmes (vim, less) peuvent mal s'afficher

3. **Souris** : Support de la souris non implémenté
   - Impact : Impossible de cliquer dans les applications TUI

4. **Largeur variable** : Pas de support pour les caractères Unicode larges
   - Impact : Certains émojis ou caractères asiatiques peuvent être mal alignés

### Contournements

Pour les applications nécessitant des fonctionnalités non supportées :

**Utiliser un terminal standard** : xterm, gnome-terminal